using InsuranceBroker.Application.Abstractions;
using InsuranceBroker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InsuranceBroker.Application.Policies;

public static class PolicyHandlers
{
    public static async Task<List<PolicyDto>> GetAllAsync(IAppDbContext db, CancellationToken ct)
        => await db.Policies
            .Select(p => new PolicyDto(p.Id, p.PolicyNumber, p.HolderName, p.Product, p.Premium, p.StartDate, p.EndDate))
            .ToListAsync(ct);

    public static async Task<PolicyDto?> GetByIdAsync(IAppDbContext db, Guid id, CancellationToken ct)
        => await db.Policies
            .Where(p => p.Id == id)
            .Select(p => new PolicyDto(p.Id, p.PolicyNumber, p.HolderName, p.Product, p.Premium, p.StartDate, p.EndDate))
            .FirstOrDefaultAsync(ct);

    public static async Task<PolicyDto> CreateAsync(IAppDbContext db, CreatePolicyRequest req, CancellationToken ct)
    {
        var entity = new Policy
        {
            PolicyNumber = req.PolicyNumber,
            HolderName = req.HolderName,
            Product = req.Product,
            Premium = req.Premium,
            StartDate = req.StartDate,
            EndDate = req.EndDate
        };
        await db.Policies.AddAsync(entity, ct);
        await db.SaveChangesAsync(ct);
        return new PolicyDto(entity.Id, entity.PolicyNumber, entity.HolderName, entity.Product, entity.Premium, entity.StartDate, entity.EndDate);
    }

    public static async Task<bool> UpdateAsync(IAppDbContext db, Guid id, UpdatePolicyRequest req, CancellationToken ct)
    {
        var entity = await db.Policies.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return false;
        entity.HolderName = req.HolderName;
        entity.Product = req.Product;
        entity.Premium = req.Premium;
        entity.StartDate = req.StartDate;
        entity.EndDate = req.EndDate;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public static async Task<bool> DeleteAsync(IAppDbContext db, Guid id, CancellationToken ct)
    {
        var entity = await db.Policies.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return false;
        db.Policies.Remove(entity);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
