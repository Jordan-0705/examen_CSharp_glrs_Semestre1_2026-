using Microsoft.EntityFrameworkCore;
using Data;
using Models;
using Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services.Impl
{
    public class InscriptionServiceImpl : IInscriptionService
    {
        private readonly GesEcoleDbContext _context;
        
        public InscriptionServiceImpl(GesEcoleDbContext context)
        {
            _context = context;
            
            // Initialiser les données si nécessaire
            if (!context.Etudiants.Any())
            {
                var etudiants = new List<Etudiant>
                {
                    new Etudiant { Matricule = "ET001", Nom = "Dupont", Prenom = "Jean" },
                    new Etudiant { Matricule = "ET002", Nom = "Martin", Prenom = "Marie" },
                    new Etudiant { Matricule = "ET003", Nom = "Bernard", Prenom = "Pierre" },
                    new Etudiant { Matricule = "ET004", Nom = "Dubois", Prenom = "Sophie" },
                    new Etudiant { Matricule = "ET005", Nom = "Leroy", Prenom = "Thomas" }
                };
                
                context.Etudiants.AddRange(etudiants);
                context.SaveChanges();
            }
            
            if (!context.Classes.Any())
            {
                var classes = new List<Classe>
                {
                    new Classe { Code = "CP1", Libelle = "Classe Préparatoire 1" },
                    new Classe { Code = "CP2", Libelle = "Classe Préparatoire 2" },
                    new Classe { Code = "GI1", Libelle = "Génie Informatique 1" },
                    new Classe { Code = "GI2", Libelle = "Génie Informatique 2" },
                    new Classe { Code = "GC1", Libelle = "Génie Civil 1" }
                };
                
                context.Classes.AddRange(classes);
                context.SaveChanges();
            }
        }
        
        public async Task<Inscription> CreateAsync(Inscription inscription)
        {
            _context.Inscriptions.Add(inscription);
            await _context.SaveChangesAsync();
            return inscription;
        }
        
        public async Task<List<Inscription>> GetAllAsync()
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .OrderByDescending(i => i.Date)
                .ToListAsync();
        }
        
        public async Task<Inscription> GetByIdAsync(int id)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .FirstOrDefaultAsync(i => i.Id == id);
        }
        
        public async Task<List<Inscription>> GetByClasseIdAsync(int classeId)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Where(i => i.ClasseId == classeId)
                .OrderByDescending(i => i.Date)
                .ToListAsync();
        }
        
        public async Task<List<Classe>> GetAllClassesAsync()
        {
            return await _context.Classes.ToListAsync();
        }
        
        public async Task<List<Etudiant>> GetAllEtudiantsAsync()
        {
            return await _context.Etudiants.ToListAsync();
        }
    }
}