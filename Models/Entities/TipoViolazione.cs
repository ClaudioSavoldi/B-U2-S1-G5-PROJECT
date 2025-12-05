using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace B_U2_S1_G5_PROJECT.Models.Entities
{
    public class TipoViolazione
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Descrizione { get; set; }

        [InverseProperty(nameof(Verbale.TipoViolazione))]
        public List<Verbale> Verbali { get; set; }
    }
}
