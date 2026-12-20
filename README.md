# DevPath API

API REST da plataforma **DevPath**, um sistema de trilhas de aprendizado em programação. O back-end concentra a autenticação de **usuários** e **suporte**, o roadmap de áreas, níveis e tecnologias, o progresso individual do aluno e os CRUDs administrativos usados pelo painel de suporte.

> Front-end da aplicação: [EduardoDevIdea/devpath-web](https://github.com/EduardoDevIdea/devpath-web)

---

## Sumário

1. [Descrição do projeto](#1-descrição-do-projeto)
2. [Funcionalidades principais](#2-funcionalidades-principais)
3. [Tecnologias utilizadas](#3-tecnologias-utilizadas)
4. [Arquitetura](#4-arquitetura)
5. [Estrutura do repositório](#5-estrutura-do-repositório)
6. [Pré-requisitos](#6-pré-requisitos)
7. [Configuração](#7-configuração)
8. [Banco de dados e migrations](#8-banco-de-dados-e-migrations)
9. [Instruções de execução](#9-instruções-de-execução)
10. [Front-end e integração GuiaTech](#10-front-end-e-integração-guiatech)
11. [Credenciais de teste](#11-credenciais-de-teste)
12. [Endpoints da API](#12-endpoints-da-api)
13. [Formato de resposta e tratamento de erros](#13-formato-de-resposta-e-tratamento-de-erros)
14. [Segurança](#14-segurança)
15. [Coleção Postman e testes com Newman](#15-coleção-postman-e-testes-com-newman)
16. [Fluxo de demonstração ponta a ponta](#16-fluxo-de-demonstração-ponta-a-ponta)
17. [Solução de problemas](#17-solução-de-problemas)

---

## 1. Descrição do projeto

O **DevPath** ajuda pessoas que estão começando na programação a descobrir o que estudar e em qual ordem. A plataforma organiza o aprendizado em **áreas** (Front-end, Back-end, Banco de Dados etc.), **níveis** dentro de cada área e **tecnologias** vinculadas a cada nível.

O aluno seleciona as tecnologias que já concluiu, salva seu progresso e acompanha sua evolução. O perfil de **suporte** mantém o conteúdo da plataforma por meio de um painel administrativo, gerenciando suportes, áreas, níveis, tecnologias e vínculos.

Este repositório contém a API responsável por toda a regra de negócio, persistência e autenticação do sistema. O front-end Angular consome esta API e também a **GuiaTech API**, um serviço externo que retorna resumo, documentação oficial e links de estudo para cada tecnologia.

### Contexto de uso

- **Aluno/usuário:** consulta o roadmap, marca tecnologias concluídas e salva o progresso na conta.
- **Suporte/admin:** autentica-se em uma área restrita e mantém o roadmap e os usuários administrativos.
- **Visitante:** pode visualizar o roadmap; o progresso fica apenas como rascunho local no navegador.
- **GuiaTech:** enriquece o modal “Sobre” da tecnologia com conteúdo de estudo, sem que a API DevPath precise armazenar esses dados.

---

## 2. Funcionalidades principais

- Autenticação JWT para **suporte** e **usuário**, com autorização por perfil (`role`).
- Cadastro de usuários e login com senha protegida por **PBKDF2**.
- CRUD completo de suportes, áreas, níveis, tecnologias e vínculos tecnologia–área.
- Roadmap público consolidado em áreas → níveis → tecnologias.
- Persistência e sincronização do progresso individual do aluno.
- Validações de unicidade e integridade (e-mail, nome, número do nível, vínculo duplicado, exclusão bloqueada).
- Envelope padronizado de resposta e middleware global de exceções.
- Documentação interativa com Swagger/OpenAPI e botão **Authorize** para JWT.
- CORS configurado para o front-end Angular local.
- Seeds iniciais para demonstração: usuários, suporte, áreas, níveis, tecnologias, vínculos e progressos.
- Coleção Postman com 94 requisições e 285 asserções para validação ponta a ponta.

---

## 3. Tecnologias utilizadas

| Camada | Tecnologia |
| --- | --- |
| Linguagem | C# |
| Framework | ASP.NET Core / .NET 10 |
| API | Controllers REST + Swagger/OpenAPI (`Swashbuckle.AspNetCore`) |
| ORM | Entity Framework Core 10 |
| Banco de dados | MySQL 8.0.46 (`devpath_db`) |
| Provider MySQL | `Microting.EntityFrameworkCore.MySql` (base Pomelo) |
| Segurança | JWT Bearer + hash de senha PBKDF2 |
| Validação | Data Annotations + validação padronizada de `ModelState` |
| Testes de API | Postman / Newman |
| Front-end | Angular 22, Tailwind CSS e Lucide (repositório separado) |
| Serviço externo | GuiaTech API (`https://apiguiatech.ai.studio/api/tecnologia`) |

---

## 4. Arquitetura

O projeto segue uma arquitetura em camadas, com responsabilidades separadas:

```text
Requisição HTTP
      │
      ▼
Controllers  ──►  Services  ──►  Repositories  ──►  DevPathDbContext  ──►  MySQL
      │                │
      │                └── regras de negócio, validações e autorização
      └── DTOs de entrada/saída e envelope ApiResponse<T>
```

- **Controllers:** expõem os endpoints, recebem DTOs e aplicam `[Authorize]` por perfil.
- **Services:** concentram regras de negócio, validações e mensagens de erro.
- **Repositories:** isolam o acesso ao banco via Entity Framework Core.
- **DTOs:** contratos de request/response e o envelope `ApiResponse<T>`.
- **Middleware:** `ExceptionHandlingMiddleware` captura exceções e devolve JSON padronizado.
- **Security:** geração/validação de JWT e hash de senhas.
- **Data:** `DevPathDbContext`, configurações de entidades e seeds via migrations.

### Modelo de dados

| Entidade | Papel |
| --- | --- |
| `Suporte` | Usuário administrativo com acesso ao painel de suporte |
| `Usuario` | Aluno da plataforma |
| `Area` | Área de conhecimento (ex.: Front-end) |
| `NivelArea` | Nível dentro de uma área, ordenado por `Numero` |
| `Tecnologia` | Tecnologia estudada (ex.: React, C#, MySQL) |
| `TecnologiaArea` | Vínculo entre tecnologia, área e nível |
| `UsuarioTecnologia` | Progresso: tecnologias concluídas por usuário |

---

## 5. Estrutura do repositório

```text
DevPath.Api/
├── DevPath.Api.slnx
├── DevPath.Api/
│   ├── Controllers/        # Auth, Usuarios, Suportes, Areas, NiveisArea,
│   │                       # Tecnologias, TecnologiaArea, Roadmap, Progresso
│   ├── Data/               # DevPathDbContext, seeds e hashes
│   ├── DTOs/               # Requests, Responses e ApiResponse<T>
│   ├── Middleware/         # ExceptionHandlingMiddleware
│   ├── Migrations/         # 6 migrations com Data Seeding
│   ├── Models/             # Entidades do domínio
│   ├── Repositories/       # Acesso a dados
│   ├── Security/           # JwtTokenService e PasswordHasherService
│   ├── Services/           # Regras de negócio
│   ├── Properties/         # launchSettings.json (perfis http/https)
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── DevPath.Api.csproj
│   └── postman/DevPath.Api.postman_collection.json
└── README.md
```

---

## 6. Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- MySQL Server 8.0 em execução em `localhost:3306`
- Ferramenta EF Core CLI (para aplicar migrations):

```bash
dotnet tool install --global dotnet-ef
```

- Node.js 22+ e npm (somente para executar o front-end `devpath-web`)
- Postman ou Newman (opcional, para a coleção de testes)

---

## 7. Configuração

As configurações principais ficam em `DevPath.Api/appsettings.json`:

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

Ajuste a connection string conforme o seu MySQL local. Em produção, troque `Jwt:Key` e as credenciais do banco; prefira variáveis de ambiente ou um gerenciador de segredos em vez de manter valores sensíveis no arquivo.

Exemplos de variáveis de ambiente equivalentes:

```bash
ConnectionStrings__DefaultConnection="Server=localhost;Port=3306;Database=devpath_db;User=root;Password=root;"
Jwt__Key="uma-chave-forte-e-unica"
Jwt__Issuer="DevPath.Api"
Jwt__Audience="DevPath.Client"
Jwt__ExpirationMinutes="120"
```

---

## 8. Banco de dados e migrations

Crie o banco caso ainda não exista:

```bash
mysql -uroot -proot -e "CREATE DATABASE IF NOT EXISTS devpath_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;"
```

Aplique as migrations e os seeds:

```bash
dotnet ef database update --project DevPath.Api
```

Migrations incluídas, em ordem:

1. `AddSuporteUsuarioSeed` — suporte admin, usuário Lucas e usuários X/Y.
2. `AddAreaSeed` — 11 áreas.
3. `AddNivelAreaSeed` — 35 níveis com `Dica` e `Numero`.
4. `AddTecnologiaSeed` — 46 tecnologias.
5. `AddTecnologiaAreaSeed` — 73 vínculos tecnologia → área/nível.
6. `AddUsuarioTecnologiaSeed` — progressos iniciais distintos por usuário.

Para recriar o banco do zero em desenvolvimento, remova o banco e execute `dotnet ef database update` novamente.

---

## 9. Instruções de execução

### 9.1 Restaurar e compilar

```bash
git clone https://github.com/EduardoDevIdea/devpath-api.git
cd devpath-api
dotnet build DevPath.Api.slnx
```

### 9.2 Executar com perfil HTTP (recomendado para desenvolvimento)

```bash
dotnet run --project DevPath.Api --launch-profile http
```

- API: `http://localhost:5096`
- Swagger UI: `http://localhost:5096/swagger`

Esse perfil não força redirecionamento HTTPS, evitando problemas com o certificado self-signed durante o desenvolvimento com o front-end.

### 9.3 Executar com perfil HTTPS

```bash
dotnet run --project DevPath.Api --launch-profile https
```

- API: `https://localhost:7010` (e `http://localhost:5096`)
- Swagger UI: `https://localhost:7010/swagger`

Se o navegador bloquear o certificado local, aceite o certificado de desenvolvimento ou utilize o perfil HTTP.

### 9.4 Testar rapidamente

```bash
curl http://localhost:5096/api/roadmap
```

A resposta deve ser um JSON no envelope `ApiResponse`, com as áreas, níveis e tecnologias do roadmap.

---

## 10. Front-end e integração GuiaTech

O front-end está no repositório [devpath-web](https://github.com/EduardoDevIdea/devpath-web):

```bash
git clone https://github.com/EduardoDevIdea/devpath-web.git
cd devpath-web
npm install
npm start
```

Acesse `http://localhost:4200`. A URL da API DevPath fica em `src/environments/environment.ts`:

```ts
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5096/api',
  guiaTechApiUrl: 'https://apiguiatech.ai.studio/api/tecnologia',
};
```

- Com o perfil HTTP do back-end, mantenha `apiUrl` em `http://localhost:5096/api`.
- Com o perfil HTTPS, use `https://localhost:7010/api`.
- O CORS do back-end libera a origem `http://localhost:4200`. Se o front-end rodar em outra porta, ajuste a política `FrontendAngular` em `Program.cs`.

### GuiaTech API

No modal **Sobre** de uma tecnologia, o botão **+ Informações e links para estudo** consulta:

```http
GET https://apiguiatech.ai.studio/api/tecnologia?nome={tecnologia}
```

O retorno contém resumo para iniciantes, documentação oficial e até cinco cursos/recursos. A API externa é chamada diretamente pelo navegador, sem o JWT da DevPath; o interceptor do front-end só anexa o token em requisições para `apiUrl`. Em caso de falha, o front-end exibe mensagem amigável com opções de tentar novamente ou pesquisar na web.

---

## 11. Credenciais de teste

| Perfil | E-mail | Senha | Observação |
| --- | --- | --- | --- |
| Suporte | `suporte@email.com` | `123` | Admin DevPath — acesso ao painel `/suporte` |
| Usuário | `usuario@email.com` | `123` | Lucas Almeida — progresso seed `[1, 3, 4]` |
| Usuário | `usuariox@email.com` | `123` | Usuario X — progresso seed `[1, 3, 4, 5]` |
| Usuário | `usuarioy@email.com` | `123` | Usuario Y — progresso seed `[1, 2, 7]` |

> Essas credenciais são apenas para desenvolvimento e demonstração. Não reutilize essas senhas em produção.

---

## 12. Endpoints da API

Todas as rotas usam o prefixo `/api`. Os endpoints autenticados esperam o header:

```http
Authorization: Bearer {token}
```

### 12.1 Autenticação — `/api/auth`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| POST | `/api/auth/login-suporte` | Público | Login de suporte; retorna JWT com `role=suporte` |
| POST | `/api/auth/login-usuario` | Público | Login de usuário; retorna JWT com `role=usuario` |
| POST | `/api/auth/register-usuario` | Público | Cadastro de novo usuário (`201`) |

Exemplo de login:

```http
POST /api/auth/login-usuario
Content-Type: application/json

{
  "email": "usuario@email.com",
  "senha": "123"
}
```

### 12.2 Usuários — `/api/usuarios`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/usuarios/me` | Autenticado | Perfil do usuário/suporte logado |
| PUT | `/api/usuarios/me` | Autenticado | Atualiza nome, sobrenome, e-mail e senha opcional |

### 12.3 Suportes — `/api/suportes`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/suportes` | `suporte` | Lista suportes |
| GET | `/api/suportes/{id}` | `suporte` | Obtém suporte |
| POST | `/api/suportes` | `suporte` | Cadastra suporte (e-mail único) |
| PUT | `/api/suportes/{id}` | `suporte` | Atualiza suporte (`senha` opcional) |
| DELETE | `/api/suportes/{id}` | `suporte` | Exclui suporte (bloqueia o último) |

### 12.4 Áreas — `/api/areas`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/areas` | Público | Lista áreas |
| GET | `/api/areas/{id}` | Público | Obtém área |
| POST | `/api/areas` | `suporte` | Cadastra área (nome único) |
| PUT | `/api/areas/{id}` | `suporte` | Atualiza área |
| DELETE | `/api/areas/{id}` | `suporte` | Exclui área (bloqueia se houver níveis/vínculos) |

### 12.5 Níveis da área — `/api/areas/{areaId}/niveis`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/areas/{areaId}/niveis` | Público | Lista níveis ordenados por `numero` |
| POST | `/api/areas/{areaId}/niveis` | `suporte` | Cadastra nível (`numero`, `nome`, `dica`) |
| PUT | `/api/areas/{areaId}/niveis/{id}` | `suporte` | Atualiza nível |
| DELETE | `/api/areas/{areaId}/niveis/{id}` | `suporte` | Remove nível (bloqueia se houver tecnologias) |

Unicidade por área: `(AreaId, Nome)` e `(AreaId, Numero)`.

### 12.6 Tecnologias — `/api/tecnologias`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/tecnologias` | Público | Lista tecnologias |
| GET | `/api/tecnologias/{id}` | Público | Obtém tecnologia |
| POST | `/api/tecnologias` | `suporte` | Cadastra tecnologia (nome único) |
| PUT | `/api/tecnologias/{id}` | `suporte` | Atualiza tecnologia |
| DELETE | `/api/tecnologias/{id}` | `suporte` | Exclui tecnologia (bloqueia se vinculada) |

### 12.7 Vínculos TecnologiaArea

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/areas/{areaId}/tecnologias` | Público | Lista tecnologias vinculadas à área |
| POST | `/api/areas/{areaId}/tecnologias` | `suporte` | Vincula tecnologia a um nível da área |
| PUT | `/api/tecnologia-area/{id}` | `suporte` | Atualiza vínculo (tecnologia/nível) |
| DELETE | `/api/tecnologia-area/{id}` | `suporte` | Remove vínculo |

Regras: o nível precisa pertencer à área (`400`) e a mesma tecnologia não pode ser vinculada duas vezes à mesma área (`409`).

### 12.8 Roadmap — `/api/roadmap`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/roadmap` | Público | Retorna áreas → níveis ordenados por `numero` (com `dica`) → tecnologias (com `descricao`) |

### 12.9 Progresso — `/api/progresso`

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| GET | `/api/progresso/me` | `usuario` | Lista os `tecnologiaId` concluídos pelo usuário logado |
| PUT | `/api/progresso/me` | `usuario` | Sincroniza o progresso com `{ "tecnologiaIds": [...] }` |

Exemplo de atualização:

```http
PUT /api/progresso/me
Authorization: Bearer {token}
Content-Type: application/json

{
  "tecnologiaIds": [1, 3, 4]
}
```

O `PUT` deduplica e ordena os IDs, valida a existência das tecnologias (`400`) e nunca afeta o progresso de outros usuários.

---

## 13. Formato de resposta e tratamento de erros

### Sucesso

```json
{
  "success": true,
  "message": "Operação realizada com sucesso.",
  "data": {},
  "errors": null
}
```

### Erro

```json
{
  "success": false,
  "message": "Dados de entrada inválidos.",
  "data": null,
  "errors": [
    "O campo Nome é obrigatório."
  ]
}
```

| Status | Situação |
| --- | --- |
| `400` | Validação de dados, payload inválido, nível de outra área, tecnologia inexistente no progresso |
| `401` | Sem token, token inválido/expirado ou credenciais incorretas |
| `403` | Perfil sem permissão (usuário em rota de suporte ou suporte em rota de usuário) |
| `404` | Recurso não encontrado |
| `409` | Duplicidade (e-mail, nome, número, vínculo) ou bloqueio de exclusão por integridade/último suporte |
| `500` | Erro inesperado (mensagem genérica, sem stack trace) |

O `ExceptionHandlingMiddleware` converte exceções em respostas JSON. Os eventos `OnChallenge` e `OnForbidden` do JWT também devolvem `401`/`403` no mesmo envelope.

---

## 14. Segurança

- Senhas armazenadas com **PBKDF2** (salt + hash), nunca em texto puro.
- JWT assinado com chave simétrica, com validação de issuer, audience, expiração e assinatura.
- Claims `role` e `name` usadas para autorização e identificação.
- Rotas administrativas protegidas com `[Authorize(Roles = "suporte")]`.
- Rotas de progresso restritas ao perfil `usuario`.
- CORS restrito à origem do front-end local (`http://localhost:4200`).
- Mensagens de erro de `500` não expõem stack trace.
- Em produção, use HTTPS, uma chave JWT forte e credenciais de banco fora do repositório.

---

## 15. Coleção Postman e testes com Newman

Arquivo: `DevPath.Api/postman/DevPath.Api.postman_collection.json` (Collection v2.1).

A coleção cobre **8 pastas**, **94 requisições** e **285 asserções**:

1. **Auth** — logins de suporte/usuário/X/Y, registro, `400`/`401`/`403`.
2. **Usuários e Progresso** — perfil, isolamento entre usuários, deduplicação/ordenação e erros.
3. **Suportes (CRUD)** — CRUD completo + `400`/`404`/`409`.
4. **Áreas (CRUD)** — CRUD + `400`/`401`/`403`/`404`/`409`.
5. **Níveis da Área (CRUD)** — CRUD, unicidade e bloqueio de remoção.
6. **Tecnologias (CRUD global)** — CRUD + proteção de vínculos.
7. **Vínculos TecnologiaArea e Roadmap** — vínculo, edição, remoção, roadmap e erros.
8. **Limpeza e Restauração** — restaura o progresso original, remove registros temporários e valida o bloqueio do último suporte.

Como executar:

1. Suba a API em `http://localhost:5096`.
2. Importe o arquivo no Postman e execute a coleção pelo **Collection Runner**, respeitando a ordem das pastas.
3. Ou via linha de comando:

```bash
npx newman run DevPath.Api/postman/DevPath.Api.postman_collection.json
```

Observações:

- A coleção salva os tokens automaticamente nas variáveis de coleção após os logins.
- Para HTTPS, altere a variável `baseUrl` para `https://localhost:7010`.
- Os registros temporários e o progresso do usuário são restaurados ao final. O request de registro cria um usuário de demonstração (`usuario.postman.<timestamp>@email.com`), que permanece no banco por não existir endpoint de exclusão de usuário.

---

## 16. Fluxo de demonstração ponta a ponta

1. Aplique as migrations:

   ```bash
   dotnet ef database update --project DevPath.Api
   ```

2. Suba a API:

   ```bash
   dotnet run --project DevPath.Api --launch-profile http
   ```

3. Em outro terminal, suba o front-end:

   ```bash
   cd devpath-web
   npm start
   ```

4. Acesse `http://localhost:4200/suporte/login` e entre com `suporte@email.com` / `123`.
5. No painel, gerencie áreas, níveis e tecnologias; crie um nível e vincule uma tecnologia (ou use a coleção Postman).
6. Saia do suporte e faça login como `usuario@email.com` / `123` em `http://localhost:4200/login`.
7. Em `/home`, marque tecnologias no Passo 2 e clique em **Salvar progresso**.
8. Recarregue a página e confirme que as marcações persistiram e que as alterações feitas no painel aparecem na trilha do aluno.
9. Abra o modal **Sobre** de uma tecnologia e clique em **+ Informações e links para estudo** para consultar a GuiaTech API.

---

## 17. Solução de problemas

| Sintoma | Causa provável | Solução |
| --- | --- | --- |
| `Unable to connect to any of the specified MySQL hosts` | MySQL não está em execução ou a connection string está incorreta | Inicie o MySQL e revise `DefaultConnection` |
| `Table 'devpath_db.areas' doesn't exist` | Migrations não aplicadas | Execute `dotnet ef database update --project DevPath.Api` |
| `401` em rotas autenticadas | Token ausente, expirado ou inválido | Faça login novamente e envie `Authorization: Bearer {token}` |
| `403` em rotas de suporte | Token de usuário acessando rota administrativa | Use uma conta de suporte |
| Erro de CORS no navegador | Front-end em porta diferente de `4200` | Ajuste a política `FrontendAngular` em `Program.cs` |
| Aviso de certificado HTTPS | Certificado self-signed do ASP.NET Core | Use o perfil `http` ou confie no certificado de desenvolvimento |
| GuiaTech indisponível | API externa fora do ar, URL alterada ou bloqueio de rede | Verifique `guiaTechApiUrl` no front-end e o status do serviço |
| Swagger não aparece | Ambiente não está em `Development` | Execute com `ASPNETCORE_ENVIRONMENT=Development` |

---

## Licença

Projeto desenvolvido para fins educacionais e de demonstração. Consulte os responsáveis pelo repositório antes de reutilizar o código em produção.
