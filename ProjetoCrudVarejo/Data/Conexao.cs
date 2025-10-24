using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoCrudVarejo
{
    /// <summary>
    /// Conexão MySQL usando MySql.Data (NuGet).
    /// Lê a connectionString "conexao" do App.config e expõe
    /// helpers para comandos (INSERT/UPDATE/DELETE) e consultas (SELECT).
    /// </summary>
    public class Conexao
    {
        private readonly string _connectionString;

        public Conexao()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["conexao"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException(
                    "A string de conexão não foi definida no App.config (chave 'conexao').");
        }

        /// <summary>
        /// Executa INSERT/UPDATE/DELETE com parâmetros opcionais.
        /// Uso atual dos seus forms continua válido: ExecutarComandos(sql);
        /// </summary>
        public void ExecutarComandos(string sql, params MySqlParameter[] parametros)
        {
            using (var conexao = new MySqlConnection(_connectionString))
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                if (parametros != null && parametros.Length > 0)
                    cmd.Parameters.AddRange(parametros);

                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Executa SELECT e retorna um DataTable.
        /// Uso atual dos seus forms continua válido: ExecutarConsulta(sql);
        /// </summary>
        public DataTable ExecutarConsulta(string sql, params MySqlParameter[] parametros)
        {
            var tabela = new DataTable();

            using (var conexao = new MySqlConnection(_connectionString))
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                if (parametros != null && parametros.Length > 0)
                    cmd.Parameters.AddRange(parametros);

                using (var adp = new MySqlDataAdapter(cmd))
                {
                    adp.Fill(tabela);
                }
            }

            return tabela;
        }

        /// <summary>
        /// Apenas testa a conexão abrindo e fechando.
        /// </summary>
        public void TestarConexao()
        {
            using (var conexao = new MySqlConnection(_connectionString))
            {
                conexao.Open();
            }
        }
    }
}
