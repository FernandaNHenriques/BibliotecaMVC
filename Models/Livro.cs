using System.ComponentModel.DataAnnotations;

namespace P1504_MVCBiblio3_PROG21.Models
{
    public class Livro
    {
        [Key]
        public int IDLivro { get; set; }

        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres.")]
        public string? Titulo { get; set; }

        [Required(ErrorMessage = "O autor é obrigatório.")]
        [StringLength(60, ErrorMessage = "O nome do autor deve ter no máximo 60 caracteres.")]
        public string? Autor { get; set; }

        [Required(ErrorMessage = "A cota é obrigatória.")]
        [StringLength(20, ErrorMessage = "A cota deve ter no máximo 20 caracteres.")]
        public string? Cota { get; set; }

        public virtual ICollection<Requisicao>? Requisicao { get; set; }
    } // Fim da classe.
}  //fim do namespace
