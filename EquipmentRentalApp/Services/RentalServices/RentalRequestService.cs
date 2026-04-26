using EquipmentRentalApp.Data;
using EquipmentRentalApp.Data.Models.DTOs;
using EquipmentRentalApp.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRentalApp.Services.RentalServices
{
    public class RentalRequestService : IRentalRequestService
    {
        private readonly ApplicationDbContext _dbContext;

        public RentalRequestService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void CreateRequest(int userId, CreateRentalRequestDto dto)
        {
            // Validate at least one item
            if (dto.Items == null || !dto.Items.Any(i => i.EquipmentId > 0 && i.Quantity > 0))
                throw new InvalidOperationException("Please select at least one equipment item with a valid quantity.");

            var request = new Request
            {
                UserId = userId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Comment = dto.Comment,
                Status = "Pending"
            };
            _dbContext.RentalRequests.Add(request);
            _dbContext.SaveChanges();

            foreach (var itemDto in dto.Items.Where(i => i.EquipmentId > 0 && i.Quantity > 0))
            {
                var eq = _dbContext.EquipmentItems.Find(itemDto.EquipmentId);
                if (eq == null)
                    throw new InvalidOperationException($"Equipment with ID {itemDto.EquipmentId} not found.");
                if (eq.AvailableQuantity < itemDto.Quantity)
                    throw new InvalidOperationException($"Insufficient quantity for {eq.Name}. Available: {eq.AvailableQuantity}");

                var requestItem = new RentalRequestItem
                {
                    RentalRequestId = request.Id,
                    EquipmentId = itemDto.EquipmentId,
                    Quantity = itemDto.Quantity
                };
                _dbContext.RentalRequestItems.Add(requestItem);
            }
            _dbContext.SaveChanges();
        }

        public List<Request> GetRequestsByUser(int userId)
        {
            return _dbContext.RentalRequests
                .Include(r => r.RentalRequestItems)
                .ThenInclude(i => i.EquipmentItem)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.Id)
                .ToList();
        }

        public List<Request> GetAllRequests()
        {
            return _dbContext.RentalRequests
                .Include(r => r.User)
                .Include(r => r.RentalRequestItems)
                .ThenInclude(i => i.EquipmentItem)
                .OrderByDescending(r => r.Id)
                .ToList();
        }

        public void ChangeRequestStatus(int requestId, string newStatus)
        {
            var request = _dbContext.RentalRequests.Find(requestId);
            if (request != null)
            {
                request.Status = newStatus;
                _dbContext.SaveChanges();
            }
        }

        public void DeleteRequest(int requestId, int currentUserId, bool isAdmin)
        {
            var request = _dbContext.RentalRequests
                .Include(r => r.RentalRequestItems)
                .FirstOrDefault(r => r.Id == requestId);
            if (request == null) return;
            if (!isAdmin && request.UserId != currentUserId)
                throw new UnauthorizedAccessException("Cannot delete another user's request.");
            if (!isAdmin && request.Status != "Pending")
                throw new InvalidOperationException("Cannot delete request that is not pending.");
            _dbContext.RentalRequestItems.RemoveRange(request.RentalRequestItems);
            _dbContext.RentalRequests.Remove(request);
            _dbContext.SaveChanges();
        }

        public Request GetRequestById(int id)
        {
            return _dbContext.RentalRequests
                .Include(r => r.RentalRequestItems)
                .ThenInclude(i => i.EquipmentItem)
                .FirstOrDefault(r => r.Id == id);
        }
    }
}
