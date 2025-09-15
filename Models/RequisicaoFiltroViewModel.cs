using System.ComponentModel.DataAnnotations;

namespace P1504_MVCBiblio3_PROG21.Models
{
    public class RequisicaoFiltroViewModel
    {
        [DataType(DataType.Date)]
        public DateTime? DataInicio { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DataFim { get; set; }

        public string? TipoConsulta { get; set; }


    }//fim da classe RequisicaoFiltroViewModel.
}//fim do namespace P1504_MVCBiblio3_PROG21.Models.
