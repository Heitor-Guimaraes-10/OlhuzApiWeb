using System.ComponentModel.DataAnnotations;

namespace OlhuzApiWeb.Model
{
  
    
        public class Usuario
        {
            [Key]
            public int Id { get; set; }

            [Required(ErrorMessage = "Nome é Obrigatório")]
            [StringLength(100, ErrorMessage = "O nome pode conter até 100 caracteres")]
            public string Nome { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email é um campo obrigatorio")]
            [EmailAddress(ErrorMessage = "Email invalido.")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Senha é um campo obrigatorio")]
            public string Senha { get; set; } = string.Empty;

            public int Hash { get; set; }

            [Required(ErrorMessage = "Telefone é um campo obrigatorio")]
            public string Telefone { get; set; } = string.Empty;



            [Required(ErrorMessage = "CPF é obrigatorio")]
            [StringLength(14, ErrorMessage = "O CPF deve conter 14 caracteres no formato xxx.xxx.xxx-xx")]
            //[RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage ="Documento deve estar no formato xxx.xxx.xxx-xx")]
            public string CPF { get; set; } = string.Empty;

            public DateTime DataCadastro { get; set; }

            public bool Ativo { get; set; }


         
            public Usuario()
            {
                DataCadastro = DateTime.UtcNow;
                Ativo = true;
            }

            
        }
       

    }



