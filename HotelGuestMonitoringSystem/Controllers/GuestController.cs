using HotelGuestMonitoringSystem.Models;
using HotelGuestMonitoringSystem.Models.DTOs.Guest;
using HotelGuestMonitoringSystem.Models.Entities;
using HotelGuestMonitoringSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelGuestMonitoringSystem.Controllers
{
    [Authorize]
    public class GuestController : Controller
    {
        private readonly IGuestRepository _guestRepository;

        public GuestController(IGuestRepository guestRepository)
        {
            _guestRepository = guestRepository;
        }

        [HttpGet]
        public IActionResult Index(string searchTerm)
        {
            var guests = string.IsNullOrWhiteSpace(searchTerm)
                ? _guestRepository.GetAll()
                : _guestRepository.Search(searchTerm);

            ViewData["SearchTerm"] = searchTerm;
            return View(guests);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var guest = _guestRepository.GetById(id);
            if (guest == null) return NotFound();

            return View(guest);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GuestCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var guest = new Guest
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                ContactNumber = dto.ContactNumber,
                RoomNumber = dto.RoomNumber,
                NumberOfGuests = dto.NumberOfGuests,
                CheckInDateTime = DateTime.Now,
                ExpectedCheckOutDate = dto.ExpectedCheckOutDate,
                ActualCheckOutDateTime = null,
                Status = GuestStatus.CheckedIn,
                Notes = dto.Notes
            };

            _guestRepository.Add(guest);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var guest = _guestRepository.GetById(id);
            if (guest == null) return NotFound();

            if (guest.Status != GuestStatus.CheckedIn)
            {
                TempData["Error"] = "Cannot edit a guest who has already checked out.";
                return RedirectToAction("Details", new { id });
            }

            var dto = new GuestEditDto
            {
                Id = guest.Id,
                FirstName = guest.FirstName,
                LastName = guest.LastName,
                ContactNumber = guest.ContactNumber,
                RoomNumber = guest.RoomNumber,
                NumberOfGuests = guest.NumberOfGuests,
                ExpectedCheckOutDate = guest.ExpectedCheckOutDate,
                Notes = guest.Notes
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(GuestEditDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var guest = _guestRepository.GetById(dto.Id);
            if (guest == null) return NotFound();

            if (guest.Status != GuestStatus.CheckedIn)
            {
                TempData["Error"] = "Cannot edit a guest who has already checked out.";
                return RedirectToAction("Details", new { id = dto.Id });
            }

            guest.FirstName = dto.FirstName;
            guest.LastName = dto.LastName;
            guest.ContactNumber = dto.ContactNumber;
            guest.RoomNumber = dto.RoomNumber;
            guest.NumberOfGuests = dto.NumberOfGuests;
            guest.ExpectedCheckOutDate = dto.ExpectedCheckOutDate;
            guest.Notes = dto.Notes;

            _guestRepository.Update(guest);

            return RedirectToAction("Details", new { id = dto.Id });
        }

        [HttpGet]
        public IActionResult CheckOut(int id)
        {
            var guest = _guestRepository.GetById(id);
            if (guest == null) return NotFound();

            if (guest.Status != GuestStatus.CheckedIn)
            {
                TempData["Error"] = "Guest is already checked out.";
                return RedirectToAction("Details", new { id });
            }

            return View(guest);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckOutConfirmed(int id)
        {
            var guest = _guestRepository.GetById(id);
            if (guest == null) return NotFound();

            guest.Status = GuestStatus.CheckedOut;
            guest.ActualCheckOutDateTime = DateTime.Now;

            _guestRepository.Update(guest);

            return RedirectToAction("Details", new { id });
        }
    }
}