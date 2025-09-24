using System.ComponentModel.DataAnnotations;

namespace GreedIslandCards.Models
{
    public class Card
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Card Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Rarity { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Character Image URL")]
        public string? CharacterImageUrl { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Display(Name = "Card Number")]
        public int? CardNumber { get; set; }

        [StringLength(50)]
        [Display(Name = "Card Type")]
        public string? CardType { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; } 

        // Foreign key for user
        public string? UserId { get; set; }
    }
}