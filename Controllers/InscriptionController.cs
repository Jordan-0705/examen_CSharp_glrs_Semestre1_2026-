using Microsoft.AspNetCore.Mvc;
using Models;
using Services;
using System.Threading.Tasks;
using System;

namespace ExamS5.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly IInscriptionService _inscriptionService;
        
        public InscriptionController(IInscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }
        
        public async Task<IActionResult> Index(int? classeId)
        {
            ViewBag.Classes = await _inscriptionService.GetAllClassesAsync();
            
            if (classeId.HasValue && classeId > 0)
            {
                var inscriptions = await _inscriptionService.GetByClasseIdAsync(classeId.Value);
                ViewBag.SelectedClasseId = classeId.Value;
                return View(inscriptions);
            }
            
            var allInscriptions = await _inscriptionService.GetAllAsync();
            return View(allInscriptions);
        }
        
        public async Task<IActionResult> Create()
        {
            ViewBag.Etudiants = await _inscriptionService.GetAllEtudiantsAsync();
            ViewBag.Classes = await _inscriptionService.GetAllClassesAsync();
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> Create(int EtudiantId, int ClasseId, decimal Montant)
        {
            if (EtudiantId == 0 || ClasseId == 0 || Montant <= 0)
            {
                ViewBag.Etudiants = await _inscriptionService.GetAllEtudiantsAsync();
                ViewBag.Classes = await _inscriptionService.GetAllClassesAsync();
                ViewBag.Error = "Tous les champs sont obligatoires";
                return View();
            }
            
            try
            {
                var inscription = new Inscription
                {
                    EtudiantId = EtudiantId,
                    ClasseId = ClasseId,
                    Montant = Montant,
                    Date = DateTime.Now
                };
                
                await _inscriptionService.CreateAsync(inscription);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ViewBag.Etudiants = await _inscriptionService.GetAllEtudiantsAsync();
                ViewBag.Classes = await _inscriptionService.GetAllClassesAsync();
                ViewBag.Error = "Une erreur est survenue lors de l'enregistrement";
                return View();
            }
        }
    }
}