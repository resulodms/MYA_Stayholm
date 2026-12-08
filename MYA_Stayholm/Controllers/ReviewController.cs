using Microsoft.AspNetCore.Mvc;
using MYA_Stayholm.Dtos.ReviewDtos;
using MYA_Stayholm.Services.Abstract;
using System.Threading.Tasks;

namespace MYA_Stayholm.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public IActionResult ReviewList()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateReview()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction("ReviewList");
        }
    }
}
