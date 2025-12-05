using B_U2_S1_G5_PROJECT.Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace B_U2_S1_G5_PROJECT.Services
{
    public class AnagraficaService:ServiceBase
    {
        public AnagraficaService(Polizia2DbContext polizia2DbContext) : base(polizia2DbContext)
        {
        }
        public async Task<List<Anagrafica>> GetAnagraficaAsync()
        {
            return await _polizia2DbContext.Anagrafiche.AsNoTracking().ToListAsync();
        }
        public async Task<bool> CreateAnagraficaAsync(Anagrafica anagrafica)
        {
            _polizia2DbContext.Anagrafiche.Add(anagrafica);

            return await SaveAsync();
        }
    }
}
