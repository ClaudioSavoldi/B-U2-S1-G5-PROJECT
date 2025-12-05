using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace B_U2_S1_G5_PROJECT.Models.Entities
{
    public class Verbale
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

        [ForeignKey(nameof(AnagraficaId))]
        [DeleteBehavior(DeleteBehavior.Cascade)]
        public Anagrafica Anagrafica { get; set; }

        [ForeignKey(nameof(TipoViolazioneId))]
        [DeleteBehavior(DeleteBehavior.Cascade)]
        public TipoViolazione TipoViolazione { get; set; }

    }
}
