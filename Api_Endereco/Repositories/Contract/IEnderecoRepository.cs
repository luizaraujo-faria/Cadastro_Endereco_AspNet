using Api_Endereco.Models;

/*
    A INTERFACE FUNCIONA COMO UM CONTRATO, OU SEJA, TODA A ESTRUTURA QUE EU CRIO NA INTERFACE
    EU PRECISO IMPLEMENTAR NA REPOSITORIO

    ISTO É, SE EU DEFINO O METODO CADASTRAR COMO NO EXEMPLO ABAIXO,
    QUANDO EU IMPLEMENTAR NA MINHA REPOSITORIO SEREI OBRIGADO A CRIAR DENTRO DELA UM METODO CADASTRAR
    ISSO COM O MESMO PARAMETRO E MESMO TIPO DE RETORNO
*/
namespace Api_Endereco.Repositories
{
    public interface IEnderecoRepository {
        
        void Cadastrar(Endereco endereco);
        void Atualizar(Endereco endereco);
        void Excluir(int Id);
        Endereco ObterEndereco(int Id);
        IEnumerable<Endereco> ObterTodosEnderecos();
    }
}