using HotelGuestMonitoringSystem.Models;
using HotelGuestMonitoringSystem.Models.Entities;

namespace HotelGuestMonitoringSystem.Repositories
{
    public interface IUserRepository
    {
        void Add(User user);
        User GetByUsernameOrEmail(string usernameOrEmail);
        bool UsernameOrEmailExists(string username, string email);
    }
}