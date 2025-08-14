using InsuranceBroker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InsuranceBroker.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Policy> Policies { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
