using Microsoft.Data.SqlClient;

namespace BibliotecaPIM.Data
{
    public static class Conexao
    {
        // Ajuste o servidor conforme o seu SQL Server.
        private static readonly string connectionString =
            "Server=localhost;Database=BibliotecaPIM;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObterConexao()
        {
            return new SqlConnection(connectionString);
        }
    }
}
