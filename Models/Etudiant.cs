using System.Collections.Generic;

namespace Models
{
    public class Etudiant
    {
        public int Id { get; set; }
        public string Matricule { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        
        public virtual ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}