using System.ComponentModel.DataAnnotations;

namespace VotingSystem.Models
{
    public class Candidate
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }
        
        [MaxLength(500)]
        public string? Bio { get; set; } // Changed to nullable
        
        public int Votes { get; set; } = 0;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}