using EquipmentRentalApp.Data.Models.Entities;
using EquipmentRentalApp.Services.EquipmentServices;
using EquipmentRentalApp.Services.RentalServices;
using EquipmentRentalApp.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRentalApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly LoggedUserService _loggedUser;
        private readonly IUserService _userService;
        private readonly IEquipmentService _equipmentService;
        private readonly IRentalRequestService _requestService;

        public AdminController(LoggedUserService loggedUser, IUserService userService, IEquipmentService equipmentService, IRentalRequestService requestService)
        {
            _loggedUser = loggedUser;
            _userService = userService;
            _equipmentService = equipmentService;
            _requestService = requestService;
        }

        private void EnsureAdmin()
        {
            if (!_loggedUser.IsAdmin)
                throw new UnauthorizedAccessException();
        }

        public IActionResult Index()
        {
            try { EnsureAdmin(); }
            catch { return Forbid(); }

            ViewBag.UserCount = _userService.GetAllUsers().Count;
            ViewBag.EquipmentCount = _equipmentService.GetAllEquipment().Count;
            ViewBag.RequestCount = _requestService.GetAllRequests().Count;
            ViewBag.PendingCount = _requestService.GetAllRequests().Count(r => r.Status == "Pending");
            return View();
        }

        public IActionResult Users()
        {
            try { EnsureAdmin(); } catch { return Forbid(); }
            var users = _userService.GetAllUsers();
            return View(users);
        }

        [HttpGet]
        public IActionResult EditUser(int id)
        {
            try { EnsureAdmin(); } catch { return Forbid(); }
            var user = _userService.GetUserById(id);
            if (user == null || user.Role == "administrator") return Forbid();
            return View(user);
        }

        [HttpPost]
        public IActionResult EditUser(User user)
        {
            try { EnsureAdmin(); } catch { return Forbid(); }
            _userService.UpdateUser(user);
            return RedirectToAction("Users");
        }

        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            try { EnsureAdmin(); } catch { return Forbid(); }
            _userService.DeleteUser(id);
            return RedirectToAction("Users");
        }

        public IActionResult AllRequests()
        {
            try { EnsureAdmin(); } catch { return Forbid(); }
            var requests = _requestService.GetAllRequests();
            return View(requests);
        }

        [HttpPost]
        public IActionResult ChangeStatus(int requestId, string status)
        {
            try { EnsureAdmin(); } catch { return Forbid(); }
            _requestService.ChangeRequestStatus(requestId, status);
            return RedirectToAction("AllRequests");
        }
    }
}
