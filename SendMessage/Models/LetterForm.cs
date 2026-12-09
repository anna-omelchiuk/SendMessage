using System.ComponentModel.DataAnnotations;

namespace SendMessage.Models
{
    public class LetterForm
    {
        [Required(ErrorMessage = "Напишіть текст листа")]
        public string Text { get; set; } = "Вітаю,\n\n";

        [Required(ErrorMessage = "Введіть email")]
        [EmailAddress(ErrorMessage = "Некоректний email")]
        public string Email { get; set; }

        public string DeliverIn { get; set; } = "6";
    }
}
