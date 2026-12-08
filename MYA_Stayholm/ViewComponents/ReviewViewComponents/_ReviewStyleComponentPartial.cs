using Microsoft.AspNetCore.Mvc;

namespace MYA_Stayholm.ViewComponents.ReviewViewComponents
{
    public class _ReviewStyleComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
