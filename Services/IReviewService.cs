using SportShop.Models;
using SportShop.Models.DTO;
using System.Collections.Generic;

namespace SportShop.Services
{
    public interface IReviewService
    {
        void AddReview(ReviewDto reviewDto);
        List<Review> GetReviewsForProduct(int productId);
        void DeleteReview(int id);
    }
}