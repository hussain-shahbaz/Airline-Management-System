using Airline.DataAccess;
using AirlineMS.DataAccess;
using AirlineMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace AirlineMS.Controllers
{
    public class BookFlightsController : Controller
    {
        public IActionResult Index(int user_id)
        {
            ViewBag.UserID = user_id;
            List<Flight> flights = FlightDL.GetAllFlights();
            return View(flights);
        }
        public IActionResult ChooseSeats(int flight_id)
        {
            var seats = SeatDL.LoadAll()
                .Where(s => s.FlightID == flight_id)
                .ToList();
            return View(seats);
        }
        public IActionResult BookFlight()
        {
            return View();  
        }
        [HttpGet]
        public IActionResult BookFlight(int seatId, int userId, int flightId)
        {
            Booking b = new Booking(seatId, flightId, userId);
            BookingDL.AddBooking(b);
            TempData["success"] = "Flight booked successfully";
            return RedirectToAction("Index", "BookFlights", new { user_id = userId, flight_id = flightId });
        }


    }
}
