namespace EquipmentRentalApp.Data.Models.DTOs
{
    public class CreateEquipmentDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int AvailableQuantity { get; set; }
        public string ImageUrl { get; set; }
        public string Condition { get; set; }
    }
}
