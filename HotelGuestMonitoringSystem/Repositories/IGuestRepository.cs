using HotelGuestMonitoringSystem.Models;
using HotelGuestMonitoringSystem.Models.Entities;

namespace HotelGuestMonitoringSystem.Repositories
{
    public interface IGuestRepository
    {
        List<Guest> GetAll();
        Guest GetById(int id);
        void Add(Guest guest);
        void Update(Guest guest);
        List<Guest> Search(string term);
    }
}