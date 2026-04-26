using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentRentalApp.Data.Models.Entities
{
    public class RentalRequestItem
    {
        [Key]
        public int Id { get; set; }

        public int RentalRequestId { get; set; }
        [ForeignKey("RentalRequestId")]
        public Request RentalRequest { get; set; }

        public int EquipmentId { get; set; }
        [ForeignKey("EquipmentId")]
        public Equipment EquipmentItem { get; set; }

        public int Quantity { get; set; }


    }
}
