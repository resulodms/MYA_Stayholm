using Microsoft.AspNetCore.Mvc;

namespace MYA_Stayholm.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutNavbarComponentPartial :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
