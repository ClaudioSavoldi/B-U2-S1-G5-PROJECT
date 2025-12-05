using B_U2_S1_G5_PROJECT.Models.Entities;
using B_U2_S1_G5_PROJECT.Models.Entities.Dto;
using B_U2_S1_G5_PROJECT.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;



namespace B_U2_S1_G5_PROJECT.Controllers
{
    public class VerbaleController : Controller
    {

        private readonly VerbaleService _verbaleService;
        private readonly AnagraficaService _anagraficaService;
        private readonly TipoViolazioneService _tipoViolazioneService;

        public VerbaleController(VerbaleService verbaleService, AnagraficaService anagraficaService, TipoViolazioneService tipoViolazioneService)
        {
            _verbaleService = verbaleService;
            _anagraficaService = anagraficaService;
            _tipoViolazioneService = tipoViolazioneService;
            
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ListaVerbale()
        {
            List<Verbale> verbali = await _verbaleService.GetVerbaliAsync();

            List<VerbaleViewModel> verbaleViewModels = verbali.Select(v =>
                    new VerbaleViewModel()
                    {
                        Id = v.Id,
                        DataViolazione= v.DataViolazione,
                        DataTrascrizione = v.DataTrascrizione,
                        IndirizzoViolazione = v.IndirizzoViolazione,
                        NominativoAgente = v.NominativoAgente,
                        Importo = v.Importo,
                        DecurtamentoPunti = v.DecurtamentoPunti,
                        AnagraficaId = v.AnagraficaId,
                        TipoViolazioneId=v.TipoViolazioneId,
                        NomeCompleto= $"{v.Anagrafica.Cognome}, {v.Anagrafica.Nome}",
                        DescrizioneViolazione=v.TipoViolazione.Descrizione
                        
                        
                    }
                ).ToList();

            return View(verbaleViewModels);
        }


        public async Task<IActionResult> CreateVerbale()        
        {
            var anagra = await _anagraficaService.GetAnagraficaAsync();

            var anagraList = anagra.Select(a => new
            {
                Id = a.Id,
                FullName = $"{a.Cognome}, {a.Nome}"
            }).ToList();

            SelectList anagrafiche = new SelectList(anagraList, "Id", "FullName");

            SelectList tipoViolazioni = new SelectList(
                await _tipoViolazioneService.GetViolazioneAsync(),
                "Id",
                "Descrizione"
            );

            ViewBag.Anagrafiche = anagrafiche;      
    ViewBag.TipoViolazioni = tipoViolazioni; 

    return View();
        
        }

        [HttpPost]
        public async Task<IActionResult> CreateSave(VerbaleCreateViewModel verbaleCreateViewModel)
        {
         

           

            Verbale verbale = new Verbale()
            {
                Id = Guid.NewGuid(),
            
                DataViolazione = verbaleCreateViewModel.DataViolazione,
                DataTrascrizione = verbaleCreateViewModel.DataTrascrizione,
                IndirizzoViolazione = verbaleCreateViewModel.IndirizzoViolazione,
                NominativoAgente = verbaleCreateViewModel.NominativoAgente,
                Importo = verbaleCreateViewModel.Importo,
                DecurtamentoPunti = verbaleCreateViewModel.DecurtamentoPunti,
                AnagraficaId = verbaleCreateViewModel.AnagraficaId,
                TipoViolazioneId = verbaleCreateViewModel.TipoViolazioneId,
            };

            bool isVerbaleCreated = await _verbaleService.CreateVerbaleAsync(verbale);
         

            return RedirectToAction("ListaVerbale");
        }
    }
}
