using System;

namespace Models
{
    public class Inscription
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Montant { get; set; }
        public int EtudiantId { get; set; }
        public int ClasseId { get; set; }
        
        public virtual Etudiant Etudiant { get; set; }
        public virtual Classe Classe { get; set; }
    }
}