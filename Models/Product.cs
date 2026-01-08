using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SportShop.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Display(Name = "Название")]
        [Required(ErrorMessage = "Поле 'Название' обязательно для заполнения")]
        [StringLength(100, ErrorMessage = "Название не должно превышать 100 символов")]
        public string Name { get; set; }

        [Display(Name = "Описание")]
        [Required(ErrorMessage = "Поле 'Описание' обязательно для заполнения")]
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string Description { get; set; }

        [Display(Name = "Цена")]
        [Required(ErrorMessage = "Поле 'Цена' обязательно для заполнения")]
        [Range(0.01, 1000000, ErrorMessage = "Цена должна быть больше 0")]
        public decimal Price { get; set; }

        [Display(Name = "Количество на складе")]
        [Required(ErrorMessage = "Поле 'Количество на складе' обязательно для заполнения")]
        [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
        public int StockQuantity { get; set; } = 0;

        [Display(Name = "Ссылка на изображение")]
        [Required(ErrorMessage = "Поле 'Изображение' обязательно для заполнения")]
        [Url(ErrorMessage = "Некорректный URL изображения")]
        public string ImageUrl { get; set; }
    }
}