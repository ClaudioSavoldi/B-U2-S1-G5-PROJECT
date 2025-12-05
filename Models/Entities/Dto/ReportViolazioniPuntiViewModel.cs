namespace B_U2_S1_G5_PROJECT.Models.Entities.Dto
{
    public class ReportViolazioniPuntiViewModel
      {     
        public string Cognome { get; set; }
    public string Nome { get; set; }
    public DateTime DataViolazione { get; set; }
    public decimal Importo { get; set; }
    public int DecurtamentoPunti { get; set; }
    
    }
}
