using B_U2_S1_G5_PROJECT.Models.Entities;
using B_U2_S1_G5_PROJECT.Models.Entities.Dto;
using B_U2_S1_G5_PROJECT.Services;
using Microsoft.AspNetCore.Mvc;

namespace B_U2_S1_G5_PROJECT.Controllers
{
    public class TipoViolazioneController : Controller
    {
    private readonly TipoViolazioneService _tipoViolazioneService;
    public TipoViolazioneController(TipoViolazioneService tipoViolazioneService)
        {
            _tipoViolazioneService = tipoViolazioneService;
        }
        public IActionResult CreateTipoViolazione()
        {
            return View();
        }
        

        

   
        [HttpPost]
        public async Task<IActionResult> CreateSave(TipoViolazioneCreateViewModel tipoViolazioneCreateViewModel)
        {
            TipoViolazione tipoViolazione = new TipoViolazione()
            {
                Id = Guid.NewGuid(),
                Descrizione = tipoViolazioneCreateViewModel.Descrizione
            };

            await _tipoViolazioneService.CreateTipoViolazioneAsync(tipoViolazione);

            return RedirectToAction("ListaTipoViolazione");

        }


        public async Task<IActionResult> ListaTipoViolazione()
        {
            List<TipoViolazione> tipoViolazioni = await _tipoViolazioneService.GetViolazioneAsync();

            List<TipoViolazioneCreateViewModel> tipoViolazioneCreateViewModel = tipoViolazioni.Select(t =>
                    new TipoViolazioneCreateViewModel()
                    {
                        Descrizione = t.Descrizione
                    }
                ).ToList();

            return View(tipoViolazioneCreateViewModel);
        }








    }
}
