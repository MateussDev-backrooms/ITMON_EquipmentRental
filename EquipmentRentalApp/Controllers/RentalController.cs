using EquipmentRentalApp.Data.Models.DTOs;
using EquipmentRentalApp.Services.EquipmentServices;
using EquipmentRentalApp.Services.RentalServices;
using EquipmentRentalApp.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRentalApp.Controllers
{
    public class RentalController : Controller
    {
        private readonly IRentalRequestService _requestService;
        private readonly IEquipmentService _equipmentService;
        private readonly LoggedUserService _loggedUser;

        public RentalController(IRentalRequestService requestService, IEquipmentService equipmentService, LoggedUserService loggedUser)
        {
            _requestService = requestService;
            _equipmentService = equipmentService;
            _loggedUser = loggedUser;
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!_loggedUser.IsLogged) return RedirectToAction("Login", "Account");
            ViewBag.EquipmentList = _equipmentService.GetAllEquipment();
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateRentalRequestDto dto)
        {
            if (!_loggedUser.IsLogged) return RedirectToAction("Login", "Account");

            try
            {
                // Filter out invalid items (EquipmentId = 0 or Quantity <= 0)
                if (dto.Items != null)
                {
                    dto.Items = dto.Items.Where(i => i.EquipmentId > 0 && i.Quantity > 0).ToList();
                }
                else
                {
                    dto.Items = new List<RentalRequestDto>();
                }

                if (!dto.Items.Any())
                {
                    ModelState.AddModelError("", "Please select at least one equipment item with a valid quantity.");
                    ViewBag.EquipmentList = _equipmentService.GetAllEquipment();
                    return View(dto);
                }

                _requestService.CreateRequest(_loggedUser.User.Id, dto);
                return RedirectToAction("MyRequests");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                Console.WriteLine(ex.ToString());
            }

            ViewBag.EquipmentList = _equipmentService.GetAllEquipment();
            return View(dto);
        }

        public IActionResult MyRequests()
        {
            if (!_loggedUser.IsLogged) return RedirectToAction("Login", "Account");
            var requests = _requestService.GetRequestsByUser(_loggedUser.User.Id);
            return View(requests);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!_loggedUser.IsLogged) return RedirectToAction("Login", "Account");
            try
            {
                _requestService.DeleteRequest(id, _loggedUser.User.Id, _loggedUser.IsAdmin);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("MyRequests");
        }
    }
}
