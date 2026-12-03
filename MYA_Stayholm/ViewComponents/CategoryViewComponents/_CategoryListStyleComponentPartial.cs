using Microsoft.AspNetCore.Mvc;

namespace MYA_Stayholm.ViewComponents.CategoryViewComponents
{
    public class _CategoryListStyleComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
