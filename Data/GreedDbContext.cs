using Microsoft.EntityFrameworkCore;
using GreedIslandCards.Models;

namespace GreedIslandCards.Data
{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options) : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Card>().HasData(
                new Card
                {
                    Id = 1,
                    Name = "Accompany",
                    Rarity = "D-30",
                    Description = "Move to target player's location",
                    CardNumber = 1,
                    CardType = "Spell",
                    CharacterImageUrl = "https://example.com/accompany.jpg"
                },
                new Card
                {
                    Id = 2,
                    Name = "Magnetic Force",
                    Rarity = "C-20",
                    Description = "Attracts metallic objects",
                    CardNumber = 2,
                    CardType = "Spell",
                    CharacterImageUrl = "https://example.com/magnetic.jpg"
                }
            );
        }
    }
}