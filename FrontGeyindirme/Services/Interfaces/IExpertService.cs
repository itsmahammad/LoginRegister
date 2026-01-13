using FrontGeyindirme.Models;
using FrontGeyindirme.ViewModels.Expert;

namespace FrontGeyindirme.Services.Interfaces
{
    public interface IExpertService
    {
        Task<List<ExpertVM>> GetAllAsync();
    }
}
