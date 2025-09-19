using System.ComponentModel.DataAnnotations;

namespace VotingSystem.Models
{
    public class Admin
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public required string Username { get; set; }
        
        [Required]
        public required string PasswordHash { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }
    }
}