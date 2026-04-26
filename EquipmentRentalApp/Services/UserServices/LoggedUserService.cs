using EquipmentRentalApp.Data.Models.Entities;

namespace EquipmentRentalApp.Services.UserServices
{
    public class LoggedUserService
    {
        private User user;

        public User User
        {
            get => this.user;
            set
            {
                user = value;      //Add a value to the user after we fetch it
                IsLogged = user != null;
                IsAdmin = user?.Role == "administrator";
            }
            //Set is logged if user is not null
        }


        public bool IsAdmin { get; private set; }
        public bool IsLogged { get; private set; }

    }
}
