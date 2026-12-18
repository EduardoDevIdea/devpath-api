# DevPath.Api

API REST da plataforma **DevPath** — trilhas de aprendizado em programação. O back-end fornece autenticação JWT para **suporte** e **usuário**, CRUDs administrativos, roadmap consolidado das áreas/níveis/tecnologias e persistência do progresso individual do aluno.

## Stack

- **ASP.NET Core 10** (.NET 10) com Controllers
- **Entity Framework Core 10** + MySQL (`Microting.EntityFrameworkCore.MySql`, provider Pomelo)
- **MySQL 8.0.46** — banco `devpath_db`
- **JWT Bearer** (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore`)
- **Arquitetura em camadas:** Controllers → Services → Repositories → `DevPathDbContext`
- **Data Seeding** via migrations (`HasData`) com hashes PBKDF2

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- MySQL Server 8.0 em execução em `localhost:3306` com usuário `root` / senha `root`
- Ferramenta EF Core CLI (apenas para aplicar/criar migrations):

```bash
dotnet tool install --global dotnet-ef
```

- Node.js 22+ e npm (para o front-end `devpath-web`)

## Configuração

`DevPath.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=devpath_db;User=root;Password=root;"
  },
  "Jwt": {
    "Key": "DevPath_Super_Secret_Jwt_Key_2026_Change_In_Production_1234567890",
    "Issuer": "DevPath.Api",
    "Audience": "DevPath.Client",
    "ExpirationMinutes": 120
  }
}
```

> Em produção, troque `Jwt:Key` e as credenciais do banco.

## Banco de dados e migrations

Crie o banco `devpath_db` (se ainda não existir):

```bash
mysql -uroot -proot -e "CREATE DATABASE IF NOT EXISTS devpath_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;"
```

Aplique as migrations e os seeds:

```bash
dotnet ef database update --project DevPath.Api
```

Migrations incluídas (em ordem):

1. `AddSuporteUsuarioSeed` — Suporte Admin, Usuário Lucas e usuários X/Y
2. `AddAreaSeed` — 11 áreas
3. `AddNivelAreaSeed` — 35 níveis (com `Dica` e `Numero`)
4. `AddTecnologiaSeed` — 46 tecnologias
5. `AddTecnologiaAreaSeed` — 73 vínculos tecnologia ↔ área/nível
6. `AddUsuarioTecnologiaSeed` — progressos iniciais distintos por usuário

## Executar a API

Compilar:

```bash
dotnet build DevPath.Api.slnx
```

Perfil **http** (recomendado para desenvolvimento com o front-end em `http://localhost:4200`):

```bash
dotnet run --project DevPath.Api --launch-profile http
```

- API: `http://localhost:5096`
- Swagger UI: `http://localhost:5096/swagger`

Perfil **https**:

```bash
dotnet run --project DevPath.Api --launch-profile https
```

- API: `https://localhost:7010` (e `http://localhost:5096`)
- Swagger UI: `https://localhost:7010/swagger`

> O CORS libera apenas a origem `http://localhost:4200`. No perfil `http` não há redirecionamento HTTPS forçado, evitando problemas com o certificado self-signed.

## Front-end `devpath-web`

Repositório: [EduardoDevIdea/devpath-web](https://github.com/EduardoDevIdea/devpath-web)

```bash
git clone https://github.com/EduardoDevIdea/devpath-web.git
cd devpath-web
npm install
npm start
```

Acesse `http://localhost:4200`. A URL da API fica em `src/environments/environment.ts`:

- Perfil http do back-end: `http://localhost:5096/api` (padrão)
- Perfil https: `https://localhost:7010/api`

## Credenciais de teste

| Perfil | E-mail | Senha | Observação |
| --- | --- | --- | --- |
| Suporte | `suporte@email.com` | `123` | Admin DevPath — acesso ao painel `/suporte` |
| Usuário | `usuario@email.com` | `123` | Lucas Almeida — progresso seed `[1, 3, 4]` |
| Usuário | `usuariox@email.com` | `123` | Usuario X — progresso seed `[1, 3, 4, 5]` |
| Usuário | `usuarioY@email.com` | `123` | Usuario Y — progresso seed `[1, 2, 7]` |

## Endpoints

Todos retornam o envelope padronizado:

```json
{
  "success": true,
  "message": "Operação realizada com sucesso.",
  "data": {},
  "errors": null
}
```

### Autenticação — `/api/auth`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| POST | `/api/auth/login-suporte` | Público | Login de suporte (retorna JWT `role=suporte`) |
| POST | `/api/auth/login-usuario` | Público | Login de usuário (retorna JWT `role=usuario`) |
| POST | `/api/auth/register-usuario` | Público | Cadastro de novo usuário (201) |

### Usuários — `/api/usuarios`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/usuarios/me` | Autenticado | Perfil do usuário/suporte logado |
| PUT | `/api/usuarios/me` | Autenticado | Atualiza nome, sobrenome, e-mail e senha opcional |

### Suportes — `/api/suportes`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/suportes` | `suporte` | Lista suportes |
| GET | `/api/suportes/{id}` | `suporte` | Obtém suporte |
| POST | `/api/suportes` | `suporte` | Cadastra suporte (e-mail único) |
| PUT | `/api/suportes/{id}` | `suporte` | Atualiza suporte (`senha` opcional) |
| DELETE | `/api/suportes/{id}` | `suporte` | Exclui suporte (bloqueia o último) |

### Áreas — `/api/areas`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/areas` | Público | Lista áreas |
| GET | `/api/areas/{id}` | Público | Obtém área |
| POST | `/api/areas` | `suporte` | Cadastra área (nome único) |
| PUT | `/api/areas/{id}` | `suporte` | Atualiza área |
| DELETE | `/api/areas/{id}` | `suporte` | Exclui área (bloqueia se houver níveis/vínculos) |

### Níveis da Área — `/api/areas/{areaId}/niveis`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/areas/{areaId}/niveis` | Público | Lista níveis ordenados por `numero` |
| POST | `/api/areas/{areaId}/niveis` | `suporte` | Cadastra nível (`numero`, `nome`, `dica`) |
| PUT | `/api/areas/{areaId}/niveis/{id}` | `suporte` | Atualiza nível |
| DELETE | `/api/areas/{areaId}/niveis/{id}` | `suporte` | Remove nível (bloqueia se houver tecnologias) |

Unicidade por área: `(AreaId, Nome)` e `(AreaId, Numero)`.

### Tecnologias — `/api/tecnologias`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/tecnologias` | Público | Lista tecnologias |
| GET | `/api/tecnologias/{id}` | Público | Obtém tecnologia |
| POST | `/api/tecnologias` | `suporte` | Cadastra tecnologia (nome único) |
| PUT | `/api/tecnologias/{id}` | `suporte` | Atualiza tecnologia |
| DELETE | `/api/tecnologias/{id}` | `suporte` | Exclui tecnologia (bloqueia se vinculada) |

### Vínculos TecnologiaArea — `/api/areas/{areaId}/tecnologias` e `/api/tecnologia-area`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/areas/{areaId}/tecnologias` | Público | Lista tecnologias vinculadas à área |
| POST | `/api/areas/{areaId}/tecnologias` | `suporte` | Vincula tecnologia a um nível da área |
| PUT | `/api/tecnologia-area/{id}` | `suporte` | Atualiza vínculo (tecnologia/nível) |
| DELETE | `/api/tecnologia-area/{id}` | `suporte` | Remove vínculo |

Regras: o nível precisa pertencer à área (400) e a mesma tecnologia não pode ser vinculada duas vezes à mesma área (409).

### Roadmap — `/api/roadmap`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/roadmap` | Público | Áreas → níveis ordenados por `numero` (com `dica`) → tecnologias (com `descricao`) |

### Progresso — `/api/progresso`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/progresso/me` | `usuario` | Lista `tecnologiaId` concluídas pelo usuário logado |
| PUT | `/api/progresso/me` | `usuario` | Sincroniza `UsuarioTecnologia` com `{ "tecnologiaIds": [...] }` |

O `PUT` deduplica e ordena os IDs, valida a existência das tecnologias (400) e nunca afeta o progresso de outros usuários.

## Tratamento de erros

| Status | Situação |
| --- | --- |
| 400 | Validação de dados, payload inválido, nível de outra área, tecnologia inexistente no progresso |
| 401 | Sem token, token inválido/expirado ou credenciais incorretas |
| 403 | Perfil sem permissão (usuário em rota de suporte ou suporte em rota de usuário) |
| 404 | Recurso não encontrado |
| 409 | Duplicidade (e-mail, nome, número, vínculo) ou bloqueio de exclusão por integridade/último suporte |
| 500 | Erro inesperado (mensagem genérica, sem stack trace) |

Respostas de erro seguem o envelope `ApiResponse` com `success: false`, `message` e `errors`. O middleware global `ExceptionHandlingMiddleware` converte as exceções; `OnChallenge`/`OnForbidden` do JWT devolvem 401/403 em JSON.

## Coleção Postman

Arquivo: `postman/DevPath.Api.postman_collection.json` (Collection v2.1).

A coleção cobre **8 pastas**, 94 requisições e 285 asserções:

1. **Auth** — logins de suporte/usuário/X/Y, registro, 400/401/403
2. **Usuários e Progresso** — perfil, isolamento entre usuários, deduplicação/ordenação e erros
3. **Suportes (CRUD)** — CRUD completo + 400/404/409 (401/403 cobertos na pasta Auth)
4. **Áreas (CRUD)** — CRUD + 400/401/403/404/409
5. **Níveis da Área (CRUD)** — CRUD, unicidade e bloqueio de remoção
6. **Tecnologias (CRUD global)** — CRUD + proteção de vínculos
7. **Vínculos TecnologiaArea e Roadmap** — vínculo, edição, remoção, roadmap e erros
8. **Limpeza e Restauração** — restaura o progresso original, remove registros temporários e valida o bloqueio do último suporte

Como usar:

1. Suba a API (`http://localhost:5096`, variável `baseUrl`).
2. Importe o arquivo no Postman e execute a coleção pelo **Collection Runner** (ordem das pastas).
3. Ou via linha de comando com Newman:

```bash
npx newman run DevPath.Api/postman/DevPath.Api.postman_collection.json
```

Observações:

- A coleção salva os tokens automaticamente nas variáveis de coleção após os logins.
- Para HTTPS, altere a variável `baseUrl` para `https://localhost:7010`.
- Os registros temporários (suporte, área, nível, tecnologia, vínculo) e o progresso do usuário são restaurados ao final. O request de registro cria um usuário de demonstração (`usuario.postman.<timestamp>@email.com`), que permanece no banco por não existir endpoint de exclusão de usuário.

## Estrutura do projeto

```text
DevPath.Api/
├── DevPath.Api.slnx
├── DevPath.Api/
│   ├── Controllers/        # Auth, Usuarios, Suportes, Areas, NiveisArea, Tecnologias, TecnologiaArea, Roadmap, Progresso
│   ├── Data/               # DevPathDbContext, seeds e hashes
│   ├── DTOs/               # Requests/Responses e ApiResponse<T>
│   ├── Middleware/         # ExceptionHandlingMiddleware
│   ├── Migrations/         # 6 migrations com Data Seeding
│   ├── Models/             # Suporte, Usuario, Area, NivelArea, Tecnologia, TecnologiaArea, UsuarioTecnologia
│   ├── Repositories/       # Acesso a dados
│   ├── Security/           # JwtTokenService e PasswordHasherService
│   ├── Services/           # Regras de negócio
│   ├── Properties/         # launchSettings.json (perfis http/https)
│   ├── appsettings.json
│   ├── Program.cs
│   └── postman/DevPath.Api.postman_collection.json
└── README.md
```

## Roteiro ponta a ponta (apresentação)

1. Suba o banco (`dotnet ef database update --project DevPath.Api`), a API (`dotnet run --project DevPath.Api --launch-profile http`) e o front-end (`npm start` em `devpath-web`).
2. Acesse `http://localhost:4200/suporte/login`, entre como `suporte@email.com` / `123`.
3. No painel, abra **Áreas → Níveis/Tecnologias**, crie um nível e vincule uma tecnologia (ou use a coleção Postman).
4. Saia do suporte e faça login como `usuario@email.com` / `123` em `http://localhost:4200/login`.
5. Em `/home`, marque tecnologias no Passo 2 e clique em **Salvar progresso**.
6. Recarregue a página e confirme que as marcações persistiram e que o reflexo das alterações do painel aparece na trilha do aluno.
