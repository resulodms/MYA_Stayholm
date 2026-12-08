using Microsoft.AspNetCore.Mvc;
using MYA_Stayholm.Services.Abstract;
using System.Threading.Tasks;

namespace MYA_Stayholm.ViewComponents.ReviewViewComponents
{
    public class _ReviewListComponentPartial:ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _ReviewListComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value = await _reviewService.GetAllReviewAsync();
            return View(value);
        }

    }
}
