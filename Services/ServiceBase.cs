
using B_U2_S1_G5_PROJECT.Models.Entities;
namespace B_U2_S1_G5_PROJECT.Services
{
    public abstract class ServiceBase
    {
        protected readonly Polizia2DbContext _polizia2DbContext;

        protected ServiceBase(Polizia2DbContext polizia2DbContext)
        {
            _polizia2DbContext = polizia2DbContext;
        }

        protected async Task<bool> SaveAsync()
        {
            bool result = false;

            try
            {
                result = await _polizia2DbContext.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }
    }
}
