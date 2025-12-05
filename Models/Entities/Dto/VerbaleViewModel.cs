using System.ComponentModel.DataAnnotations;

namespace B_U2_S1_G5_PROJECT.Models.Entities.Dto
{
    public class VerbaleViewModel
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        public DateTime DataViolazione { get; set; }
        [Required]
        public string IndirizzoViolazione { get; set; }
        [Required]
        public string NominativoAgente { get; set; }
        [Required]
        public DateTime DataTrascrizione { get; set; }
        [Required]
        public decimal Importo { get; set; }
        [Required]
        public int DecurtamentoPunti { get; set; }
        [Required]
        public Guid AnagraficaId { get; set; }
        [Required]
        public Guid TipoViolazioneId { get; set; }
        [Required]
        public string NomeCompleto { get; set; }
        [Required]
        public string DescrizioneViolazione { get; set; }

    }
}
