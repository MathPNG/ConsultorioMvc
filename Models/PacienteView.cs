using System.ComponentModel.DataAnnotations;

namespace ConsultorioMvc.Models
{
    public class PacienteView
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Nome Obrigatório")] //Se chama DataNotation
        public string Nome { get; set; }
        [Required(ErrorMessage = "Email Obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "CPF Obrigatório")]
        public string Cpf { get; set; }
    }
}
