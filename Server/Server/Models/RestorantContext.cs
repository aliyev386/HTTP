using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public partial class RestorantContext : DbContext
    {

        public RestorantContext() { }


        public RestorantContext(DbContextOptions<RestorantContext> options) 
            : base(options)
        {
        }

        public virtual DbSet<Foods> Foods { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-MA549F0\\SQLEXPRESS;Initial Catalog=Restorant;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Foods>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Food__3214EC07E0C52A7E");

                entity.ToTable("Food");

                entity.Property(e => e.Name)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Category)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(e => e.Price)
                      .HasColumnType("decimal(10,2)")
                      .IsRequired();

                entity.Property(e => e.Description)
                      .HasMaxLength(255)
                      .IsRequired(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    }
}
