using B_U2_S1_G5_PROJECT.Models.Entities;
using B_U2_S1_G5_PROJECT.Models.Entities.Dto;
using Microsoft.EntityFrameworkCore;

namespace B_U2_S1_G5_PROJECT.Services
{
    public class VerbaleService : ServiceBase
    {
        public VerbaleService(Polizia2DbContext polizia2DbContext) : base(polizia2DbContext)
        {
        }

        public async Task<List<Verbale>> GetVerbaliAsync()
        {
     
            List<Verbale> verbali = await _polizia2DbContext.Verbali.Include(v => v.Anagrafica).Include(v => v.TipoViolazione).AsNoTracking().ToListAsync();

            return verbali;
        }
        public async Task<bool> CreateVerbaleAsync(Verbale verbale)
        {
            _polizia2DbContext.Verbali.Add(verbale);

            return await SaveAsync();
        }



        // ===========================
        // METODI ESERCIZIO
        

        public async Task<List<ReportTrasgressoreViewModel>> GetTotaleVerbaliPerTrasgressoreAsync()
        {
            return await _polizia2DbContext.Verbali
                .Include(v => v.Anagrafica)
                .GroupBy(v => new { v.Anagrafica.Id, v.Anagrafica.Cognome, v.Anagrafica.Nome })
                .Select(g => new ReportTrasgressoreViewModel
                {
                    NomeCompleto = $"{g.Key.Cognome}, {g.Key.Nome}",
                    TotaleVerbali = g.Count()
                }).ToListAsync();
        }

        public async Task<List<ReportPuntiViewModel>> GetTotalePuntiPerTrasgressoreAsync()
        {
            return await _polizia2DbContext.Verbali
                .Include(v => v.Anagrafica)
                .GroupBy(v => new { v.Anagrafica.Id, v.Anagrafica.Cognome, v.Anagrafica.Nome })
                .Select(g => new ReportPuntiViewModel
                {
                    NomeCompleto = $"{g.Key.Cognome}, {g.Key.Nome}",
                    TotalePunti = g.Sum(v => v.DecurtamentoPunti)
                }).ToListAsync();
        }

        public async Task<List<ReportViolazioniPuntiViewModel>> GetViolazioniOltre10PuntiAsync()
        {
            return await _polizia2DbContext.Verbali
                .Include(v => v.Anagrafica)
                .Where(v => v.DecurtamentoPunti > 10)
                .Select(v => new ReportViolazioniPuntiViewModel
                {
                    Cognome = v.Anagrafica.Cognome,
                    Nome = v.Anagrafica.Nome,
                    DataViolazione = v.DataViolazione,
                    Importo = v.Importo,
                    DecurtamentoPunti = v.DecurtamentoPunti
                }).ToListAsync();
        }

        public async Task<List<ReportViolazioniImportoViewModel>> GetViolazioniImportoMaggiore400Async()
        {
            return await _polizia2DbContext.Verbali
                .Include(v => v.Anagrafica)
                .Where(v => v.Importo > 400)
                .Select(v => new ReportViolazioniImportoViewModel
                {
                    Cognome = v.Anagrafica.Cognome,
                    Nome = v.Anagrafica.Nome,
                    Importo = v.Importo,
                    DataViolazione = v.DataViolazione,
                    DecurtamentoPunti = v.DecurtamentoPunti
                }).ToListAsync();
        }

    }
}
