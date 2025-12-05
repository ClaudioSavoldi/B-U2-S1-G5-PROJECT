using System.ComponentModel.DataAnnotations;

namespace B_U2_S1_G5_PROJECT.Models.Entities.Dto
{
    public class TipoViolazioneCreateViewModel
    {
        [Required]
        public string Descrizione { get; set; }
    }
}
