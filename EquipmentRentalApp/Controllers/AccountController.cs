using EquipmentRentalApp.Data.Models.DTOs;
using EquipmentRentalApp.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRentalApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService userService;

        public AccountController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(CreateUserDto userDto)
        {
            this.userService.Create(userDto);

            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Login(LoginUserDto user)
        {
            this.userService.Login(user);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]

        public IActionResult Logout()
        {
            this.userService.Logout();
            return RedirectToAction("Index", "Home");
        }

    }
}
