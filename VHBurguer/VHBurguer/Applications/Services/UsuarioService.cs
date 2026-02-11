using System.Security.Cryptography;
using System.Text;
using VHBurguer.Domains;
using VHBurguer.DTOs;
using VHBurguer.Exceptions;
using VHBurguer.Interfaces;

namespace VHBurguer.Applications.Services
{
    //service concentra o "como fazer"
    public class UsuarioService
    {
        //repository e o canal para acessar os dados
        private readonly IUsuarioRepository _repository;

        //injecao de dependencias
        //implementamos o repositorio e o service so depende da interfae=ce
        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        //PQ private??
        //pq o metodo nao e regra de negocio e nao faz sentido existir fora do UsuarioService
        //LerUsuarioDto é como se fosse uma view
        //instanciar o objeto = clonar um molde, é como pegar um molde e transformar em real  
        private static LerUsuarioDto LerDto(Usuario usuario) //pega a entidade usuario e gere um dto
        {
            LerUsuarioDto lerUsuario = new LerUsuarioDto
            {
                UsuarioID = usuario.UsuarioID,
                Nome = usuario.Nome,
                Email = usuario.Email,
                StatusUsuario = usuario.StatusUsuario ?? true// se nao tiver status no banco, deixa como true 
            };

            return lerUsuario;
        }
        public List<LerUsuarioDto> Listar()
        {
            List<Usuario> usuarios = _repository.Listar();

            List<LerUsuarioDto> usuarioDto = usuarios
                .Select(usuarioBanco => LerDto(usuarioBanco)) ///Select que percorre cada Usuario e LerDto(usuario)
                .ToList(); //Devolve uma lista de dto 
           return usuarioDto; 
        }

        private static void ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                throw new DomainException("Email inválido. ");
            }
        }
        private static byte[] hashSenha(string senha)
        {
           if(string.IsNullOrWhiteSpace(senha))
            {
                throw new DomainException("Senha é obrigatória. ");
            }

            using var sha256 = SHA256.Create();
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));
        }

        public LerUsuarioDto ObterPorId(int Id)
        {
            Usuario? usuario = _repository.ObterPorId(Id);

            if (usuario == null)
            {
                throw new DomainException("Usuário não existe. ");
            }

            return LerDto (usuario);
        }

        public LerUsuarioDto ObterPorEmail(string email)
        {
            Usuario? usuario = _repository.ObterPorEmail(email);

            if (usuario == null)
            {
                throw new DomainException("Usuário não existe. ");
            }

            return LerDto(usuario);
        }

    }

    }

