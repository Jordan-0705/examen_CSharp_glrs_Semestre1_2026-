using System.Collections.Generic;

namespace Models
{
    public class Classe
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Libelle { get; set; }
        
        public virtual ICollection<Inscription> Inscriptions { get; set; }
    }
}