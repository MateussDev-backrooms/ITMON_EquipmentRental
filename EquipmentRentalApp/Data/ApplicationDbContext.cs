using EquipmentRentalApp.Data.Models.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRentalApp.Data
{
    public class ApplicationDbContext : DbContext
    {

        public DbSet<User> Users { get; set; }
        public DbSet<Equipment> EquipmentItems { get; set; }
        public DbSet<Request> RentalRequests { get; set; }
        public DbSet<RentalRequestItem> RentalRequestItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL("Server=127.0.0.1;Database=EquipmentRental_db;User=root;Password=1234;Port=3306");
        }
    }
}
