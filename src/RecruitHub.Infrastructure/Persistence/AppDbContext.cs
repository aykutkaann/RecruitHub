using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecruitHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;
using NpgsqlTypes;

namespace RecruitHub.Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
    {

        public DbSet<Job> Jobs { get; set; }
        public DbSet<Company> Companies { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Job>(e =>
            {
                
                e.HasKey(u => u.Id);
                e.Property(u => u.Id);
                e.Property(u => u.Title).IsRequired().HasMaxLength(200);
                e.Property(u => u.Description).IsRequired().HasMaxLength(2000);
                e.Property(u => u.Requirements).IsRequired().HasMaxLength(500);
                e.Property(u => u.CreatedAt);
                e.Property(u => u.UpdatedAt);



                e.Property(u => u.Metadata).HasColumnType("jsonb");

                e.HasIndex(u => u.Metadata).HasMethod("gin");

                // Full-text search: stored generated column from Title + Description
                e.Property(u => u.SearchVector)
                  .HasComputedColumnSql("to_tsvector('english', coalesce(title, '') || ' ' || coalesce(description, ''))", stored: true);

                // GIN index for fast search
                e.HasIndex(u => u.SearchVector).HasMethod("gin");

                e.HasOne(u => u.Company).WithMany(u => u.Jobs).HasForeignKey(u => u.CompanyId).OnDelete(DeleteBehavior.Cascade);


            });



            modelBuilder.Entity<Company>(e =>
            {
                e.HasKey(u => u.Id);

                e.Property(u => u.Id);
                e.Property(u => u.CompanyName).IsRequired().HasMaxLength(100);
                e.Property(u => u.Field).IsRequired().HasMaxLength(100);
                e.Property(u => u.Address).IsRequired().HasMaxLength(200);


            });

            



            

        }


    }
}
