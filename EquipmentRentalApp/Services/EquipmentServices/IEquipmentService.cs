using EquipmentRentalApp.Data.Models.DTOs;
using EquipmentRentalApp.Data.Models.Entities;

namespace EquipmentRentalApp.Services.EquipmentServices
{
    public interface IEquipmentService
    {
        List<Equipment> GetAllEquipment();
        Equipment GetEquipmentById(int id);
        void AddEquipment(CreateEquipmentDto dto);
        void UpdateEquipment(int id, EditEquipmentDto dto);
        void DeleteEquipment(int id);
        List<Equipment> SearchByName(string searchTerm);
    }
}
