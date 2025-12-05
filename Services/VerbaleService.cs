using B_U2_S1_G5_PROJECT.Models.Entities;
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
    }
}
