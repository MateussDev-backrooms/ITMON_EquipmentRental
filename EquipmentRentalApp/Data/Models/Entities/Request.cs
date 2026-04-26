using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRentalApp.Data.Models.Entities
{
    public class Request
    {
        [Key]
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Comment { get; set; }
        public string Status { get; set; } // Pending, Approved, Denied
        public int UserId { get; set; }

        // Navigation properties
        public User User { get; set; }
        public ICollection<RentalRequestItem> RentalRequestItems { get; set; }

    }
}
