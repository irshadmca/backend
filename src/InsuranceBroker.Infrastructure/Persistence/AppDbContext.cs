using InsuranceBroker.Application.Abstractions;
using InsuranceBroker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InsuranceBroker.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Policy> Policies => Set<Policy>();
}
