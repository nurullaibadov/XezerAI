namespace XezerAI.ViewModels
{
    public class ChatViewModel
    {
        public List<XezerAI.Models.ChatSession> Sessions { get; set; } = new();
        public XezerAI.Models.ChatSession? CurrentSession { get; set; }
        public List<XezerAI.Models.ChatMessage> Messages { get; set; } = new();
        public List<XezerAI.Models.AiModel> AvailableModels { get; set; } = new();
        public string SelectedModel { get; set; } = "gpt-4o";
    }
}
