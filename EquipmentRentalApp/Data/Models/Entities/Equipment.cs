using System.ComponentModel.DataAnnotations;

namespace EquipmentRentalApp.Data.Models.Entities
{
    public class Equipment
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageURL { get; set; }
        public int AvailableQuantity { get; set; }
        public string Condition { get; set; }

        public ICollection<RentalRequestItem> RentalRequestItems { get; set; }
    }
}
