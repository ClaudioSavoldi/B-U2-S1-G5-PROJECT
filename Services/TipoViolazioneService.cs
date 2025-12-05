using B_U2_S1_G5_PROJECT.Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace B_U2_S1_G5_PROJECT.Services
{
    public class TipoViolazioneService:ServiceBase
    {
        public TipoViolazioneService(Polizia2DbContext polizia2DbContext) : base(polizia2DbContext)
        {
        }
        public async Task<List<TipoViolazione>> GetViolazioneAsync()
        {
            return await _polizia2DbContext.TipiViolazioni.AsNoTracking().ToListAsync();
        }
        public async Task<bool> CreateTipoViolazioneAsync(TipoViolazione tipoViolazione)
        {
            _polizia2DbContext.TipiViolazioni.Add(tipoViolazione);

            return await SaveAsync();
        }
    }
}
