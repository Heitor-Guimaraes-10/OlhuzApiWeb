using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using OlhuzApiWeb.Data;
using OlhuzApiWeb.Model;
using OlhuzApiWeb.Model.DTO;

namespace OlhuzApiWeb.Controllers
    {
        [ApiController]

        [Route("api/[controller]")]

        public class UsuariosController : ControllerBase
        {
            private readonly AppDbContext _usuarioDbContext;


            public UsuariosController(AppDbContext context)
            {
                _usuarioDbContext = context;
            }

            [HttpGet("GetAll")]
            public async Task<IActionResult> GetAllClientes()
            {
                List<Usuario> listaUsuario = await _usuarioDbContext.Usuario.ToListAsync();


                return Ok(listaUsuario);
            }

            [HttpGet("{tipo}/{id}")]

            public IActionResult GetByTipoAndId([FromRoute] string tipo, [FromRoute] int id)
            {
                var usuarios = new[]
    {
                new { Id = 1, Nome = "Felipe Aragão", Tipo = "locador", Email = "felipe1@email.com" },
                new { Id = 2, Nome = "Miguel Souza", Tipo = "locatario", Email = "miguel2@email.com" },
                new { Id = 3, Nome = "Rai Silva", Tipo = "locador", Email = "rai3@email.com" },
            
            };

                var usuario = usuarios.FirstOrDefault(usuario => usuario.Id == id && usuario.Tipo.ToLower() == tipo.ToLower());

                if (usuario == null)
                {
                    return BadRequest(
                        new
                        {
                            Erro = true,
                            Mensagem = $"O cliente com o id {id} não foi encontrado"
                        }
                        );
                }

                return Ok(usuario);
            }

            [HttpPost("CriarUsuario")]
            public async Task<ActionResult> CriarUsuario([FromBody] CriarUsuarioDTO dadosUsuario)
            {

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                Usuario? usuarioEncontrado = await _usuarioDbContext.Usuario.FirstOrDefaultAsync(usuario => usuario.CPF == dadosUsuario.CPF);

                Usuario usuario = new Usuario
                {
                    Nome = dadosUsuario.Nome,
                    Email = dadosUsuario.Email,       
                    Telefone = dadosUsuario.Telefone,
                 

                };

                _usuarioDbContext.Usuario.Add(usuario);

                int resultadoGravacao = await _usuarioDbContext.SaveChangesAsync();

                if (resultadoGravacao > 0)
                    return Created();

                return BadRequest("Erro ao criar usuario");
            }

        }
    }


