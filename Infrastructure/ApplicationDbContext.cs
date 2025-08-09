using Application.Common.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Infrastructure
{
    public sealed class ApplicationDbContext : IdentityDbContext<User>
    {

        private readonly ICurrentUserService _currentUserService;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ICurrentUserService currentUserService)
            : base(options)
        {
            _currentUserService = currentUserService;
        }
        
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<AuditableEntity<Guid>>();


            var currentUser = _currentUserService.UserName ?? "System";

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.CreatedBy = currentUser;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.EditedAt = DateTime.UtcNow;
                    entry.Entity.EditedBy = currentUser;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }


        public DbSet<Course> Cources { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Hr> Hrs { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }


        

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }
}


