using VHBurguer.Domains;

namespace VHBurguer.Interfaces
{
    public interface IUsuarioRepository
    {
        List<Usuario> Listar();

        //pode ser que não venha nenhum usuario na busca, entao colocamos a interrogacao
        Usuario? ObterPorId(int id);

        Usuario? ObterPorEmail (string email);

        //vai retornar verdadeiro ou falso 
        bool EmailExiste(string email);

        //void nao retorna 
        void Adicionar(Usuario usuario);

        void Atualizar(Usuario usuario);

        void Remover(int id);
    }
}
