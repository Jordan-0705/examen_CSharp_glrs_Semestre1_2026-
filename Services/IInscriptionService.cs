using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public interface IInscriptionService
    {
        Task<List<Inscription>> GetAllAsync();
        Task<Inscription> GetByIdAsync(int id);
        Task<Inscription> CreateAsync(Inscription inscription);
        Task<List<Inscription>> GetByClasseIdAsync(int classeId);
        Task<List<Classe>> GetAllClassesAsync();
        Task<List<Etudiant>> GetAllEtudiantsAsync();
    }
}