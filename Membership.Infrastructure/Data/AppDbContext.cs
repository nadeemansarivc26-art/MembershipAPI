using Membership.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Membership.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<MemberCategoryMaster> MemberCategoryMaster => Set<MemberCategoryMaster>();
        public DbSet<OccupationMaster> OccupationMaster => Set<OccupationMaster>();
        public DbSet<Countries> Countries => Set<Countries>();
        public DbSet<States> States => Set<States>();
        public DbSet<Districts> Districts => Set<Districts>();

    }
}
