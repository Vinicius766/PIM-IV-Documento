using System.Data.SqlClient;
//bem essa parte ja informa ocm o nome da pasta Data, ela é responsável por gerenciar a conexão com o banco de dados, fornecendo métodos para obter uma instância de SqlConnection configurada com a string de conexão apropriada. A classe ConexaoBanco encapsula a lógica de conexão, permitindo que outras partes do aplicativo acessem o banco de dados de forma consistente e segura.
namespace PIM_Nutricao.Data
{
    public class ConexaoBanco
    {
        string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=PIM_3;Trusted_Connection=True;Encrypt=False;";

        public SqlConnection ObterConexao()
        {
            return new SqlConnection(connectionString);
        }
    }
}