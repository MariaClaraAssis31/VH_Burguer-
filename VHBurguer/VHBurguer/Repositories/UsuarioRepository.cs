using VHBurguer.Contexts;
using VHBurguer.Domains;
using VHBurguer.Interfaces;

//o repository serve para garantir as persistencia de dados aqui
//nosso repository vai buscar/salvar/adiconar as informacoes do banco

namespace VHBurguer.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly VH_BurguerContext _context;

        public UsuarioRepository(VH_BurguerContext context)
        {
            _context = context;
        }

        public List<Usuario> Listar()
        {
            return _context.Usuario.ToList();
        }

        //funcoes que puxam da interface
        public Usuario? ObterPorId(int id)
        {
            //find funciona bem com chaves primárias
            return _context.Usuario.Find(id);
        }

        public Usuario? ObterPorEmail(string email)
        {
            //pego o email que recebeu na requisicao e foi verificar se o email do banco de dados e igual a esse 
            return _context.Usuario.FirstOrDefault(usuario => usuario.Email == email);
        }

        //verificar se o meu email existe
        public bool EmailExiste(string email)
        {
            //Any -> retona um true ou false para validar se existe ALGUM usuario com esse e-mail
            return _context.Usuario.Any(usuario => usuario.Email == email);
        }

        //aqui estou adicionando nosso usuario
        public void Adicionar(Usuario usuario)
        {
            _context.Usuario.Add(usuario);
            _context.SaveChanges(); 
        }

        //Aqui estamos chamando o metodo atualizar,
        //
        public void Atualizar(Usuario usuario)
        {
            Usuario? usuarioBanco = _context.Usuario.FirstOrDefault(usuarioAux => usuarioAux.UsuarioID == usuario.UsuarioID);

            //verifica se o usuario e nulo, se for retorna
            if (usuarioBanco == null)
            {
                return;
            }

            usuarioBanco.Nome = usuario.Nome;
            usuarioBanco.Email = usuario.Email;
            usuarioBanco.Senha = usuario.Senha;

            _context.SaveChanges();
        }

        public void Remover(int id)
        {
            Usuario? usuario = _context.Usuario.FirstOrDefault(usuarioAux => usuarioAux.UsuarioID == id);

            if (usuario == null)
            {
                return;
            }

            _context.Usuario.Remove(usuario);
            _context.SaveChanges();
        }
    }
}
