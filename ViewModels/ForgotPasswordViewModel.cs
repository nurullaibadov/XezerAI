using System.ComponentModel.DataAnnotations;

namespace XezerAI.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email tələb olunur")]
        [EmailAddress(ErrorMessage = "Düzgün email daxil edin")]
        public string Email { get; set; } = string.Empty;
    }
}
