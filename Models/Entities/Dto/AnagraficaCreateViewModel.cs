
using System.ComponentModel.DataAnnotations;

namespace B_U2_S1_G5_PROJECT.Models.Entities.Dto
{
    public class AnagraficaCreateViewModel
    {
        [Required]
        public string Cognome { get; set; }
        [Required]
        public string Nome { get; set; }
        [Required]
        public string Indirizzo { get; set; }
        [Required]
        public string Citta { get; set; }
        [Required]
        public string Cap { get; set; }
        [Required]
        public string CodFiscale { get; set; }
    }
}
