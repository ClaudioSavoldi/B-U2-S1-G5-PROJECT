using B_U2_S1_G5_PROJECT.Models;
using B_U2_S1_G5_PROJECT.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Runtime.ConstrainedExecution;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace B_U2_S1_G5_PROJECT.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
private readonly VerbaleService _verbaleService;
        public HomeController(ILogger<HomeController> logger, VerbaleService verbaleService)
        {
            _logger = logger;
            _verbaleService = verbaleService;
        }
        
        public IActionResult Index()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        //- Di visualizzare il totale dei verbali trascritti raggruppati per trasgressore,
        public async Task<IActionResult> TotaleVerbaliPerTrasgressore()
        {
            var result = await _verbaleService.GetTotaleVerbaliPerTrasgressoreAsync();
            return View(result);
        }
        //- Di visualizzare il totale dei punti decurtati raggruppati per trasgressore,
        public async Task<IActionResult> TotalePuntiPerTrasgressore()
        {
            var result = await _verbaleService.GetTotalePuntiPerTrasgressoreAsync();
            return View(result);
        }
         //- Di visualizzare importo, cognome, nome, data di violazione e decurtamento punti delle violazioni che superano i 10 punti,
        public async Task<IActionResult> ViolazioniOltre10Punti()
        {
            var result = await _verbaleService.GetViolazioniOltre10PuntiAsync();
            return View(result);
        }
        // - Le violazioni il cui importo è maggiore di 400 euro.

        public async Task<IActionResult> ViolazioniImportoMaggiore400()
        {
            var result = await _verbaleService.GetViolazioniImportoMaggiore400Async();
            return View(result);
        }
    }
}
