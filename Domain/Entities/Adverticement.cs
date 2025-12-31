using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Advertisement
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        public decimal Price { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ExpiresAt { get; set; } = DateTime.UtcNow.AddMinutes(30); 

        public bool IsActive { get; set; } = true;

        public string UserId { get; set; } = string.Empty;

        public int CategoryId { get; set; }
    }
}