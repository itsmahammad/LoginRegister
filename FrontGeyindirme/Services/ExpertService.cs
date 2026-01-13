using FrontGeyindirme.Data;
using FrontGeyindirme.Models;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Expert;
using Microsoft.EntityFrameworkCore;

namespace FrontGeyindirme.Services
{
    public class ExpertService : IExpertService
    {
        private readonly AppDbContext _context;

        public ExpertService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<ExpertVM>> GetAllAsync()
        {
            return await _context.Experts.Select(x => new ExpertVM
            {
                Id = x.Id,
                FullName = x.FullName,
                Profession = x.Profession,
                ImageUrl = x.ImageUrl,
            }).ToListAsync();
        }
    }
}
