using Microsoft.AspNetCore.Mvc;
using SportShop.Models.DTO;
using SportShop.Services;

namespace SportShop.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddReview(ReviewDto reviewDto)
        {
            Console.WriteLine($"AddReview called. ProductId: {reviewDto?.ProductId}, Author: {reviewDto?.AuthorName}");

            if (reviewDto == null)
            {
                TempData["ErrorMessage"] = "Данные отзыва не получены";
                return RedirectToAction("Index", "Products");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _reviewService.AddReview(reviewDto);
                    TempData["SuccessMessage"] = "Спасибо за ваш отзыв!";
                    Console.WriteLine($"Review added successfully for ProductId: {reviewDto.ProductId}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error adding review: {ex.Message}");
                    TempData["ErrorMessage"] = "Ошибка при добавлении отзыва: " + ex.Message;
                }
            }
            else
            {
                Console.WriteLine("ModelState is invalid");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Validation error: {error.ErrorMessage}");
                }
                TempData["ErrorMessage"] = "Пожалуйста, заполните все поля правильно";
            }

            Console.WriteLine($"Redirecting to Product Details with id: {reviewDto.ProductId}");
            return RedirectToAction("Details", "Products", new { id = reviewDto.ProductId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteReview(int id, int productId)
        {
            try
            {
                _reviewService.DeleteReview(id);
                TempData["SuccessMessage"] = "Отзыв удален";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Ошибка при удалении отзыва: {ex.Message}";
            }
            
            return RedirectToAction("Details", "Products", new { id = productId });
        }
    }
}