namespace EquipmentRentalApp.Data.Models.DTOs
{
    public class CreateRentalRequestDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Comment { get; set; }
        public List<RentalRequestDto> Items { get; set; } = new List<RentalRequestDto>();
    }
}
