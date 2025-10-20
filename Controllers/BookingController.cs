    using Airline.DataAccess;
    using AirlineMS.DataAccess;
    using AirlineMS.Models;
    using Microsoft.AspNetCore.Mvc;

    namespace AirlineMS.Controllers
    {
        public class BookingController : Controller
        {
            public IActionResult FlightExplore()
            {
                var flights = FlightDL.GetAllFlights();
                return View(flights);
            }  
            
        
            public IActionResult Index(int flight_id)
            {
                var seats = SeatDL.LoadAll()
                    .Where(s => s.FlightID == flight_id)
                    .ToList();
                return View(seats);
            }


        }
    }
