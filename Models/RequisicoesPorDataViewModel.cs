using System.ComponentModel.DataAnnotations;

namespace P1504_MVCBiblio3_PROG21.Models
{
    public class RequisicoesPorDataViewModel : IValidatableObject
    {
        public RequisicaoFiltroViewModel Filtro { get; set; } = new();

        public List<LivroListagemVM> LivrosL { get; set; } = new();
        public List<LeitorListagemVM> LeitoresL { get; set; } = new();
        public List<RequisicaoListagemVM> RequisicoesL { get; set; } = new();

        public int TotalLivros => LivrosL?.Count ?? 0;
        public int TotalLeitores => LeitoresL?.Count ?? 0;
        public int TotalRequisicoes => RequisicoesL?.Count ?? 0;

        // Função "Validate()".
        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (Filtro.DataInicio.HasValue
                && Filtro.DataFim.HasValue
                && Filtro.DataFim.Value < Filtro.DataInicio.Value)
            {
                yield return new ValidationResult(
                    "A data de fim não pode ser anterior "
                    + "à data de início.",
                    new[] { "Filtro.DataFim" }
                );
            }
        } // Fim da função "Validate()".



    }//fim da classe.
}//fim do namespace.
