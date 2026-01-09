using Models;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public static class DataSeeder
    {
        public static void Seed(GesEcoleDbContext context)
        {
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
    }
}