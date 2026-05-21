/*Aqui implementamos o CRUD físico usando o EF Core:*/
using GestaoManutencao.Core.Entities;
using GestaoManutencao.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestaoManutencao.Infrastructure.Data.Repositories;

public class MaintenanceRequestRepository : IMaintenanceRequestRepository
{
    private readonly AppDbContext _context;

    public MaintenanceRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MaintenanceRequest>> GetAllAsync() => 
        await _context.MaintenanceRequests.ToListAsync();

    public async Task<MaintenanceRequest?> GetByIdAsync(int id) => 
        await _context.MaintenanceRequests.FindAsync(id);

    public async Task<MaintenanceRequest> AddAsync(MaintenanceRequest request)
    {
        _context.MaintenanceRequests.Add(request);
        await _context.SaveChangesAsync(); // Grava fisicamente no banco!
        return request;
    }

    public async Task UpdateAsync(MaintenanceRequest request)
    {
        _context.Entry(request).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var request = await _context.MaintenanceRequests.FindAsync(id);
        if (request != null)
        {
            _context.MaintenanceRequests.Remove(request);
            await _context.SaveChangesAsync();
        }
    }
}
