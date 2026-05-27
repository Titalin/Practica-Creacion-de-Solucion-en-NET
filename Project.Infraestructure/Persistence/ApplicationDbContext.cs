using Microsoft.EntityFrameworkCore;
using Project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Project.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext
    (
        DbContextOptions<ApplicationDbContext> options
    ) : base(options)
    {

    }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly
(
    typeof(ApplicationDbContext).Assembly
);

        base.OnModelCreating(modelBuilder);
    }
}
