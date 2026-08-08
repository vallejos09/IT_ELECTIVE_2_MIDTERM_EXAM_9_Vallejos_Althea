using HotelGuestMonitoringSystem.Models;
using HotelGuestMonitoringSystem.Models.Entities;

namespace HotelGuestMonitoringSystem.Repositories
{
    public class UserRepository : IUserRepository
    {
        private static List<User> _users = new List<User>();
        private static int _nextId = 1;

        public void Add(User user)
        {
            user.Id = _nextId++;
            _users.Add(user);
        }

        public User GetByUsernameOrEmail(string usernameOrEmail)
        {
            return _users.FirstOrDefault(u =>
                u.Username.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase));
        }

        public bool UsernameOrEmailExists(string username, string email)
        {
            return _users.Any(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }
    }
}