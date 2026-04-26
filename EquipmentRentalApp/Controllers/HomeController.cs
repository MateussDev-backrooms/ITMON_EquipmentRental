using EquipmentRentalApp.Data.Models;
using EquipmentRentalApp.Services.UserServices;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EquipmentRentalApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly LoggedUserService _loggedUser;

        public HomeController(LoggedUserService loggedUser)
        {
            _loggedUser = loggedUser;
        }

        public IActionResult Index()
        {
            if (!_loggedUser.IsLogged)
                return RedirectToAction("Login", "Account");

            if (_loggedUser.IsAdmin)
                return RedirectToAction("Index", "Admin");
            else
                return RedirectToAction("Index", "Equipment");
        }
    }
}
