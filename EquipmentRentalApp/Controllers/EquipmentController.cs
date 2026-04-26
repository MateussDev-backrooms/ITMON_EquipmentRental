using EquipmentRentalApp.Data.Models.DTOs;
using EquipmentRentalApp.Services.EquipmentServices;
using EquipmentRentalApp.Services.UserServices;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRentalApp.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly IEquipmentService _equipmentService;
        private readonly LoggedUserService _loggedUser;

        public EquipmentController(IEquipmentService equipmentService, LoggedUserService loggedUser)
        {
            _equipmentService = equipmentService;
            _loggedUser = loggedUser;
        }

        // GET: Equipment (user view with search)
        public IActionResult Index(string search)
        {
            if (!_loggedUser.IsLogged) return RedirectToAction("Login", "Account");
            var items = _equipmentService.SearchByName(search);
            ViewBag.SearchTerm = search;
            return View(items);
        }

        // Admin: Create
        [HttpGet]
        public IActionResult Create()
        {
            if (!_loggedUser.IsAdmin) return Forbid();
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateEquipmentDto dto)
        {
            if (!_loggedUser.IsAdmin) return Forbid();
            if (ModelState.IsValid)
            {
                _equipmentService.AddEquipment(dto);
                return RedirectToAction("Index");
            }
            return View(dto);
        }

        // Admin: Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!_loggedUser.IsAdmin) return Forbid();
            var item = _equipmentService.GetEquipmentById(id);
            if (item == null) return NotFound();
            var dto = new EditEquipmentDto
            {
                Name = item.Name,
                Description = item.Description,
                AvailableQuantity = item.AvailableQuantity,
                ImageUrl = item.ImageURL,
                Condition = item.Condition
            };
            return View(dto);
        }

        [HttpPost]
        public IActionResult Edit(int id, EditEquipmentDto dto)
        {
            if (!_loggedUser.IsAdmin) return Forbid();
            if (ModelState.IsValid)
            {
                _equipmentService.UpdateEquipment(id, dto);
                return RedirectToAction("Index");
            }
            return View(dto);
        }

        // Admin: Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!_loggedUser.IsAdmin) return Forbid();
            _equipmentService.DeleteEquipment(id);
            return RedirectToAction("Index");
        }
    }
}
