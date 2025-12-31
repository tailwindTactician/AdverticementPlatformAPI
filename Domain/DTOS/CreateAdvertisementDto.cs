namespace Application.DTOs
{
    public class CreateAdvertisementDto
    {
        public string Title { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        public decimal Price { get; set; }
        
        public int CategoryId { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}