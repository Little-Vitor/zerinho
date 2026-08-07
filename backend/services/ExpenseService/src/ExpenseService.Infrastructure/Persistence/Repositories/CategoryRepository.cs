using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpenseService.Infrastructure.Persistence.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ExpenseDbContext _context;

    public CategoryRepository(ExpenseDbContext context)
    {
        _context = context;
    }

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<List<Category>> ListAvailableForTripAsync(Guid tripId, CancellationToken ct = default) =>
        _context.Categories.Where(c => c.TripId == null || c.TripId == tripId).ToListAsync(ct);

    public Task AddAsync(Category category, CancellationToken ct = default) =>
        _context.Categories.AddAsync(category, ct).AsTask();

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
