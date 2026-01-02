using System.Linq;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using USR.Business.Models;

namespace USR.Business
{
    public class TestDataDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public TestDataDbContext(DbContextOptions<TestDataDbContext> options)
            : base(options)
        {
        }
        /* Registration*/
        public DbSet<USRHouseholdsTemplate> USRHouseholdsTemplate { get; set; }
        public DbSet<USRHouseholdMembersTemplate> USRHouseholdMembersTemplate { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            foreach (var relationship in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }
            base.OnModelCreating(builder);
           
            builder.Entity<USRHouseholdsTemplate>().ToTable("USRHouseholdsTemplate");
            builder.Entity<USRHouseholdMembersTemplate>().ToTable("USRHouseholdMembersTemplate");
        }
    }
}