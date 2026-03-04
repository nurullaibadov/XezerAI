using System.ComponentModel.DataAnnotations;

namespace XezerAI.ViewModels
{
    public class ResetPasswordViewModel
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifrə tələb olunur")]
        [MinLength(8, ErrorMessage = "Şifrə minimum 8 simvol olmalıdır")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifrəni təkrarlayın")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Şifrələr uyğun gəlmir")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
