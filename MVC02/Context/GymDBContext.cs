
using Microsoft.EntityFrameworkCore;
using MVC02.Entity;
using System.Reflection;

namespace MVC02.Context
{
    public class GymDBContext : DbContext
    {
        
        public GymDBContext(DbContextOptions<GymDBContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                Assembly.GetExecutingAssembly()
            );
        }

        #region DBsets

        public DbSet<Trainer> Trainers { get; set; } = default!;
        public DbSet<Member> Members { get; set; } = default!;
        public DbSet<Session> Sessions { get; set; } = default!;
        public DbSet<Plan> Plans { get; set; } = default!;
        public DbSet<Membership> Memberships { get; set; } = default!;

        #endregion
    }
}
