using EquipmentRentalApp.Data;
using EquipmentRentalApp.Data.Models.DTOs;
using EquipmentRentalApp.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRentalApp.Services.UserServices
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly LoggedUserService loggedUserService;

        public UserService(ApplicationDbContext dbContext, LoggedUserService loggedUserService)
        {
            this.dbContext = dbContext;
            this.loggedUserService = loggedUserService;
        }

        public void Create(CreateUserDto user)
        {
            User newUser = ToUser(user);
            newUser.Password = user.Password;
            dbContext.Users.Add(newUser);
            dbContext.SaveChanges(); //Add user to DB
        }

        public void Login(LoginUserDto user)
        {
            User dbUser = dbContext.Users
                .FirstOrDefault(u => u.Username == user.Username); //Find user via username

            if (dbUser == null)
            {
                throw new ArgumentException("Invalid username or password!");
            }

            if (dbUser.Password != user.Password)
            {
                throw new ArgumentException("Invalid username or password!");
            }

            this.loggedUserService.User = dbUser; //If found, we save to LoggedUserService
        }

        public void Logout()
        {
            this.loggedUserService.User = null;
        }

        private User ToUser(CreateUserDto user)
        {
            User appUser = new User();
            appUser.Name = user.Name;
            appUser.Surname = user.Surname;
            appUser.Username = user.Username;
            appUser.Email = user.Email;
            return appUser;

        }

        // Admin methods
        public List<User> GetAllUsers()
        {
            return dbContext.Users.Where(u => u.Role == "user").ToList();
        }

        public User GetUserById(int id)
        {
            return dbContext.Users.Find(id);
        }

        public void UpdateUser(User user)
        {
            var existing = dbContext.Users.Find(user.Id);
            if (existing == null || existing.Role == "administrator")
                throw new InvalidOperationException("Cannot edit admin user.");
            existing.Name = user.Name;
            existing.Surname = user.Surname;
            existing.Email = user.Email;
            existing.Username = user.Username;
            if (!string.IsNullOrWhiteSpace(user.Password))
                existing.Password = user.Password;
            dbContext.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var user = dbContext.Users.Find(id);
            if (user == null || user.Role == "administrator")
                throw new InvalidOperationException("Cannot delete admin user.");
            dbContext.Users.Remove(user);
            dbContext.SaveChanges();
        }
    }
}
