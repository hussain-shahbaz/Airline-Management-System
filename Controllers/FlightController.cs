using AirlimeMS.DataAccess;
using Airline.DataAccess;
using AirlineMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
namespace AirlineMS.Controllers
{
    public class FlightController : Controller
    {
        // GET: Flight/Index
        public IActionResult Index()
        {
            List<Flight> flights = FlightDL.GetAllFlights();
            return View(flights);
        }


        // GET: Flight/Create
        public IActionResult Create()
        {
            // Prepare a list of planes for the combo box
            ViewBag.Planes = new SelectList(PlaneDL.GetAllPlanes(), "PlaneID", "Model");
            return View();
        }

        // POST: Flight/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("PlaneID,Origin,Destination,DepartureTime,ArrivalTime")] Flight flight)
        {
            if (ModelState.IsValid)
            {
                FlightDL.AddFlight(flight);
                TempData["success"] = "Flight added successfully!";
                return RedirectToAction(nameof(Index));
            }
            // Prepare a list of planes in case of failure to resubmit
            ViewBag.Planes = new SelectList(PlaneDL.GetAllPlanes(), "PlaneID", "Model", flight.PlaneID);
            return View(flight);
        }

        public IActionResult Edit(int id)
        {
            Flight flight = FlightDL.GetFlightById(id);
            if (flight == null)
            {
                return NotFound();
            }
            return View(flight);
        }

        [HttpPost]
        public IActionResult Edit(Flight flight)
        {

            if (ModelState.IsValid)
            {
                var success = FlightDL.UpdateFlight(flight);
                if (success)
                {
                    TempData["success"] = "Flight updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["error"] = "Failed To Update!";
                }
            }
            ViewBag.Planes = new SelectList(PlaneDL.GetAllPlanes(), "PlaneID", "Model", flight.PlaneID);
            return View(flight);
        }
        public IActionResult Delete(int id)
        {
            Flight flight = FlightDL.GetFlightById(id);
            if (flight == null)
            {
                return NotFound();
            }
            return View(flight);
        }

        // POST: Flight/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            bool result = FlightDL.DeleteFlight(id);
            if (result)
            {
                TempData["success"] = "Flight deleted successfully!";
            }
            else
            {
                TempData["error"] = "Failed to delete flight!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

