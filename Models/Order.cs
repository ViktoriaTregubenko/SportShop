using System.ComponentModel.DataAnnotations;

namespace SportShop.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Display(Name = "Как  Вам обращаться?")]
        [Required(ErrorMessage = "Имя обязательно")]
        public string CustomerName { get; set; }

        [Display(Name = "Ваш email")]
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; }

        [Display(Name = "Номер телефона")]
        [Required(ErrorMessage = "Телефон обязателен")]
        [Phone(ErrorMessage = "Некорректный телефон")]
        public string Phone { get; set; }

[Display(Name = "Куда доставить заказ?")]
        [Required(ErrorMessage = "Адрес обязателен")]
        public string Address { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal Total { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new();
    }
}
