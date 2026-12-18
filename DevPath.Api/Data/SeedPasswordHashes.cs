namespace DevPath.Api.Data;

/// <summary>
/// Hashes PBKDF2 pré-computados para as contas semeadas (senha padrão: 123).
/// Os hashes são compatíveis com o PasswordHasher do ASP.NET Core.
/// </summary>
public static class SeedPasswordHashes
{
    public const string Suporte123 =
        "AQAAAAIAAYagAAAAEIyfmOYV6lGgE7D91BL8br0cuf7TbrtwOO8Fl1Ge4924nme1xPM73pxlIe0k5KERGQ==";

    public const string Usuario123 =
        "AQAAAAIAAYagAAAAENZ0qKOI4sw1spIBBVk6qT2v51Ni74QdqzzC38t8uN8TeLcOfXFfuSwahk7KH4lUsQ==";

    public const string UsuarioX123 =
        "AQAAAAIAAYagAAAAENGYptY6aAxzpnUons6PZcLnDA8Chpf7rT249fYxC9mpls032mTSxE9g9JME433kbw==";

    public const string UsuarioY123 =
        "AQAAAAIAAYagAAAAEDJMjNxVvn+KK8FiWEoljITGXhdxPRlQDN7TAoUEKvOmEexFxgmx3Oy5O76noEsayg==";
}
