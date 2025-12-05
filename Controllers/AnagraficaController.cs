using B_U2_S1_G5_PROJECT.Models.Entities;
using B_U2_S1_G5_PROJECT.Models.Entities.Dto;
using B_U2_S1_G5_PROJECT.Services;
using Microsoft.AspNetCore.Mvc;

namespace B_U2_S1_G5_PROJECT.Controllers
{
    public class AnagraficaController : Controller
    {

        private readonly AnagraficaService _anagraficaService;

        public AnagraficaController(AnagraficaService anagraficaService)
        {
            _anagraficaService = anagraficaService;
        }

        public IActionResult CreateAnagrafica()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateSave(AnagraficaCreateViewModel anagraficaCreateViewModel)
        {
            Anagrafica anagrafica = new Anagrafica()
            {
                Id = Guid.NewGuid(),
                Cognome = anagraficaCreateViewModel.Cognome,
                Nome = anagraficaCreateViewModel.Nome,
                Indirizzo=anagraficaCreateViewModel.Indirizzo,
                Citta=anagraficaCreateViewModel.Citta,
                Cap=anagraficaCreateViewModel.Cap,
                CodFiscale = anagraficaCreateViewModel.CodFiscale,
            };

            await _anagraficaService.CreateAnagraficaAsync(anagrafica);

            return RedirectToAction("ListaAnagrafica");

        }


        public async Task<IActionResult> ListaAnagrafica()
        {
            List<Anagrafica> anagrafiche = await _anagraficaService.GetAnagraficaAsync();

            List<AnagraficaCreateViewModel> anagraficaCreateViewModel = anagrafiche.Select(a =>
                    new AnagraficaCreateViewModel()
                    {
                        
                        Nome = a.Nome,
                        Cognome = a.Cognome,
                        Indirizzo = a.Indirizzo,
                        Citta = a.Citta,
                        Cap = a.Cap,
                        CodFiscale = a.CodFiscale,
                       
                    }
                ).ToList();

            return View(anagraficaCreateViewModel);
        }


    }
}
