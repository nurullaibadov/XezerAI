namespace XezerAI.Models
{
    public class AiModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ApiName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsDefault { get; set; } = false;
        public int MaxTokens { get; set; } = 4096;
        public decimal CostPerToken { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
