using Microsoft.AspNetCore.Mvc;
using MYA_Stayholm.Dtos.ReservationDtos;
using MYA_Stayholm.Services.Abstract;
using System.Threading.Tasks;

namespace MYA_Stayholm.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public async Task<IActionResult> ReservationList()
        {
            var values = await _reservationService.GetAllReservationAsync();
            return View(values);
        }

        public IActionResult CreateReservation()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            await _reservationService.CreateReservationAsync(createReservationDto);
            return RedirectToAction("ReservationList");
        }


    }
}
