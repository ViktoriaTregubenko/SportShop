using System.ComponentModel.DataAnnotations;

namespace SportShop.Models.DTO
{
    public class ReviewDto
    {
        [Required(ErrorMessage = "Укажите ваше имя")]
        [Display(Name = "Имя")]
        public string? AuthorName { get; set; }

        [Required(ErrorMessage = "Как вам этот товар?")]
        [Display(Name = "Отзыв")]
        [DataType(DataType.MultilineText)]
        public string? Text { get; set; }

        [Required(ErrorMessage = "Поставьте оценку от 1 до 5")]
        [Range(1, 5, ErrorMessage = "Оценка должна быть от 1 до 5")]
        [Display(Name = "Оценка")]
        public int Rating { get; set; }

        public int ProductId { get; set; }
    }
}