using Api_Endereco.Repositories;
using Api_Endereco.Models;
using MySql.Data.MySqlClient;
using System.Data;

// REPOSITORIO É A CAMADA RESPONSAVEL POR INTERMEDIAR A COMUNICAÇÃO DO BANCO DE DADOS COM A APLICAÇÃO
/*
    A REPOSITORIO RECEBERA A STRING DE CONEXÃO E UTILIZA-RA O PACOTE MYSQL.DATA PARA CRIAR METODOS REUTILIZÁVEIS DE
    INTERAÇÃO COM O BANCO DE DADOS.
*/
namespace Api_Endereco.Repository
{
    public class EnderecoRepository : IEnderecoRepository
    {
        private readonly string _conexao; // VARIÁVEL PARA ARMAZENAR A STRING DE CONEXÃO

        // MÉTODO CONSTRUTOR (EXECUTA SEMPRE QUE A CLASSE É INSTANCIADA)
        public EnderecoRepository(IConfiguration conf)
        {
            _conexao = conf.GetConnectionString("ConexaoMySql"); // VARIAVEL RECEBE A STRING DE CONEXÃO
        }

        public void Atualizar(Endereco endereco)
        {
            throw new NotImplementedException();
        }

        public void Cadastrar(Endereco endereco)
        {
            using (var conexao = new MySqlConnection(_conexao))
            {
                conexao.Open(); // ABRE A CONEXAO COM O BANCO
                
                // CRIA O SCRIPT PARA EXECUTAR NO BANCO
                MySqlCommand cmd = new MySqlCommand("insert into endereco(CEP, Estado, Cidade, Bairro, Logradouro, Complemento, Numero) values (@CEP, @Estado, @Cidade, @Bairro, @Logradouro, @Complemento, @Numero)", conexao);
                
                // ADICIONA OS PARAMETROS AO SCRIPT
                cmd.Parameters.Add("@CEP", MySqlDbType.VarChar).Value = endereco.CEP;
                cmd.Parameters.Add("@Estado", MySqlDbType.VarChar).Value = endereco.Estado;
                cmd.Parameters.Add("@Cidade", MySqlDbType.VarChar).Value = endereco.Cidade;
                cmd.Parameters.Add("@Bairro", MySqlDbType.VarChar).Value = endereco.Bairro;
                cmd.Parameters.Add("@Logradouro", MySqlDbType.VarChar).Value = endereco.Logradouro;
                cmd.Parameters.Add("@Complemento", MySqlDbType.VarChar).Value = endereco.Complemento;
                cmd.Parameters.Add("@Numero", MySqlDbType.VarChar).Value = endereco.Numero;
                
                // EXECUTA UM SCRIPT SEM RETORNO DE DADOS
                cmd.ExecuteNonQuery();

                // FECHA A CONEXÃO COM O BANCO
                conexao.Close();
            }
        }

        public void Excluir(int Id)
        {
            throw new NotImplementedException();
        }

        public Endereco ObterEndereco(int Id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Endereco> ObterTodosEnderecos()
        {
            List<Endereco> endList = new List<Endereco>(); // CRIA UMA LISTA COM ITENS DO TIPO ENDERECO
            using (var conexao = new MySqlConnection(_conexao))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("select * from endereco", conexao);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                conexao.Close();

                // EXECUTA EM CADA UM DOS ITENS ENCONTRADOS E ADICIONA A LISTA FINAL QUE SERÁ ENVIADA PARA A VIEW
                foreach(DataRow dr in dt.Rows)
                {
                    endList.Add(
                        new Endereco
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            CEP = Convert.ToString(dr["CEP"]),
                            Estado = Convert.ToString(dr["Estado"]),
                            Cidade = Convert.ToString(dr["Cidade"]),
                            Bairro = Convert.ToString(dr["Bairro"]),
                            Logradouro = Convert.ToString(dr["Logradouro"]),
                            Complemento = Convert.ToString(dr["Complemento"]),
                            Numero = Convert.ToString(dr["Numero"])
                        });
                }

                return endList; // RETORNA A LISTA FINAL
            }
        }
    }
}