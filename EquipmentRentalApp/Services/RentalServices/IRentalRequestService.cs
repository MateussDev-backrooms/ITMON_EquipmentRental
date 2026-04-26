using EquipmentRentalApp.Data.Models.DTOs;
using EquipmentRentalApp.Data.Models.Entities;

namespace EquipmentRentalApp.Services.RentalServices
{
    public interface IRentalRequestService
    {
        void CreateRequest(int userId, CreateRentalRequestDto dto);
        List<Request> GetRequestsByUser(int userId);
        List<Request> GetAllRequests();
        void ChangeRequestStatus(int requestId, string newStatus);
        void DeleteRequest(int requestId, int currentUserId, bool isAdmin);
        Request GetRequestById(int id);
    }
}
