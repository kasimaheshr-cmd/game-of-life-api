using System.Collections.Generic;
using System.Reflection.Emit;
using GameOfLife.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GameOfLife.API.Data
{
    public class GameOfLifeDbContext : DbContext
    {
        public GameOfLifeDbContext(DbContextOptions<GameOfLifeDbContext> options)
            : base(options)
        {
        }
        public DbSet<Board> Boards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Board>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CurrentState).IsRequired();
                entity.Property(e => e.Rows).IsRequired();
                entity.Property(e => e.Cols).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
            });
        }
    }
}