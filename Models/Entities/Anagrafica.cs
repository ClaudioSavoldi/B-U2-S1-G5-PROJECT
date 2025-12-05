using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace B_U2_S1_G5_PROJECT.Models.Entities
{
    public class Anagrafica
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Cognome { get; set; }
        [Required]
        public string Nome  { get; set; }
        [Required]
        public string Indirizzo  { get; set; }
        [Required]
        public string Citta  { get; set; }
        [Required]
        public string Cap  { get; set; }
        [Required]
        public string CodFiscale  { get; set; }

        [InverseProperty(nameof(Verbale.Anagrafica))]
        public List<Verbale> Verbali { get; set; }

    }
}
