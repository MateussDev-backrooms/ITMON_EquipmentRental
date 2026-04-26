using EquipmentRentalApp.Data.Models.DTOs;
using EquipmentRentalApp.Data.Models.Entities;

namespace EquipmentRentalApp.Services.UserServices
{
    public interface IUserService
    {
        void Create(CreateUserDto user);
        void Login(LoginUserDto user);
        void Logout();

        List<User> GetAllUsers();
        User GetUserById(int id);
        void UpdateUser(User user);
        void DeleteUser(int id);

    }
}
