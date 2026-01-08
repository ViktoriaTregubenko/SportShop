using Microsoft.EntityFrameworkCore;
using SportShop.Models;
using SportShop.Models.DTO;
using System.Collections.Generic;
using System.Linq;

namespace SportShop.Services
{
    public class ReviewService : IReviewService
    {
        private readonly SportShopDbContext _context;

        public ReviewService(SportShopDbContext context)
        {
            _context = context;
        }

        public void AddReview(ReviewDto reviewDto)
        {
            var review = new Review
            {
                AuthorName = reviewDto.AuthorName!,
                Text = reviewDto.Text!,
                Rating = reviewDto.Rating,
                ProductId = reviewDto.ProductId,
                CreatedAt = DateTime.Now
            };

            _context.Reviews.Add(review);
            _context.SaveChanges();
        }

        public List<Review> GetReviewsForProduct(int productId)
       {
        return _context.Reviews
        .Where(r => r.ProductId == productId)
        .OrderByDescending(r => r.CreatedAt)
        .ToList();
       }
       
        public void DeleteReview(int id)
        {
            var review = _context.Reviews.Find(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);
                _context.SaveChanges();
            }
        }
    }
}