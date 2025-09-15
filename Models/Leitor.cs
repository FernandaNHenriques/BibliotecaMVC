using System.ComponentModel.DataAnnotations;

namespace P1504_MVCBiblio3_PROG21.Models
{
    public class Leitor
    {
        [Key]
        public int IDLeitor { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(80, ErrorMessage = "O nome deve ter no máximo 80 caracteres.")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O telefone é obrigatório.")]
        [StringLength(15, ErrorMessage = "O telefone deve ter no máximo 15 dígitos.")]
        [Phone(ErrorMessage = "Formato de telefone inválido.")]
        public string? Tel { get; set; }

        [Required(ErrorMessage = "O email é obrigatório.")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Formato de email inválido.")]
        public string? Email { get; set; }

        public virtual ICollection<Requisicao>? Requisicao { get; set; }
    } // Fim da classe.

} // Fim do "namespace".
