using System.ComponentModel.DataAnnotations;

namespace StepUp.Models
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Your name is required")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Your email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Your address is required")]
        public string CustomerAddress { get; set; } = string.Empty;
    }
}