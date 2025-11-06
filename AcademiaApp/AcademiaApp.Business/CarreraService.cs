using AcademiaApp.Data;
using AcademiaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademiaApp.Business
{
    public class CarreraService
    {
        private readonly AppDbContext _context;
        public CarreraService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Carrera>> GetAllAsync()
        {
            return await _context.Carreras.ToListAsync();
        }

        public async Task AddAsync(Carrera carrera)
        {
            _context.Carreras.Add(carrera);
            await _context.SaveChangesAsync();
        }
    }
}
