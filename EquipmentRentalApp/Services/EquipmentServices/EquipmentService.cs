using EquipmentRentalApp.Data;
using EquipmentRentalApp.Data.Models.DTOs;
using EquipmentRentalApp.Data.Models.Entities;

namespace EquipmentRentalApp.Services.EquipmentServices
{
    public class EquipmentService : IEquipmentService
    {
        private readonly ApplicationDbContext _dbContext;

        public EquipmentService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Equipment> GetAllEquipment()
        {
            return _dbContext.EquipmentItems.ToList();
        }

        public Equipment GetEquipmentById(int id)
        {
            return _dbContext.EquipmentItems.Find(id);
        }

        public void AddEquipment(CreateEquipmentDto dto)
        {
            var item = new Equipment
            {
                Name = dto.Name,
                Description = dto.Description,
                AvailableQuantity = dto.AvailableQuantity,
                ImageURL = dto.ImageUrl,
                Condition = dto.Condition
            };
            _dbContext.EquipmentItems.Add(item);
            _dbContext.SaveChanges();
        }

        public void UpdateEquipment(int id, EditEquipmentDto dto)
        {
            var item = _dbContext.EquipmentItems.Find(id);
            if (item == null) throw new Exception("Equipment not found");
            item.Name = dto.Name;
            item.Description = dto.Description;
            item.AvailableQuantity = dto.AvailableQuantity;
            item.ImageURL = dto.ImageUrl;
            item.Condition = dto.Condition;
            _dbContext.SaveChanges();
        }

        public void DeleteEquipment(int id)
        {
            var item = _dbContext.EquipmentItems.Find(id);
            if (item != null)
            {
                _dbContext.EquipmentItems.Remove(item);
                _dbContext.SaveChanges();
            }
        }

        public List<Equipment> SearchByName(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllEquipment();
            return _dbContext.EquipmentItems
                .Where(e => e.Name.Contains(searchTerm))
                .ToList();
        }
    }
}
