using Microsoft.EntityFrameworkCore;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Entities;

namespace ProductsService.Infrastructure.Persistence;

public sealed class TagRepository(ProductsDbContext context) : ITagRepository
{
    public async Task<IEnumerable<Tag>> GetAllAsync(CancellationToken ct = default)
        => await context.Tags.OrderBy(t => t.Name).ToListAsync(ct);

    public async Task<IEnumerable<Tag>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var idList = ids.ToList();
        return await context.Tags.Where(t => idList.Contains(t.Id)).ToListAsync(ct);
    }

    public async Task<Tag?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.Tags.FindAsync([id], ct);

    public async Task<Tag?> GetByNameAsync(string name, CancellationToken ct = default)
        => await context.Tags.FirstOrDefaultAsync(t => t.Name == name, ct);

    public async Task<Tag> CreateAsync(Tag tag, CancellationToken ct = default)
    {
        context.Tags.Add(tag);
        await context.SaveChangesAsync(ct);
        return tag;
    }

    public async Task UpdateAsync(Tag tag, CancellationToken ct = default)
    {
        context.Tags.Update(tag);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Tag tag, CancellationToken ct = default)
    {
        context.Tags.Remove(tag);
        await context.SaveChangesAsync(ct);
    }
}
