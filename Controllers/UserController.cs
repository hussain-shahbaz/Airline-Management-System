using AirlineMS.DataAccess;
using AirlineMS.DataAccess.IDataAccess;
using AirlineMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace AirlineMS.Controllers
{
    public class UserController : Controller
    {
        
        public IActionResult Index()
        {
            List<Passenger> passengers = UserDL.LoadPassengerUser(); ;
            return View(passengers);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var passenger = UserDL.GetPassengerById(id);
            if (passenger == null)
            {
                return NotFound();
            }
            return View(passenger);
        }

        [HttpPost]
        public IActionResult Edit(Passenger user)
        {
            if (ModelState.IsValid)
            {
                UserDL.UpdatePassenger(user); // Your logic to update the user
                TempData["success"] = "User updated successfully!";
                return RedirectToAction("Index");
            }

            TempData["error"] = "Failed to update user. Please check the form.";
            return View(user);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var passenger = UserDL.GetPassengerById(id);
            if (passenger == null)
            {
                return NotFound();
            }
            return View(passenger);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var success = UserDL.DeletePassenger(id);

            if (success)
            {
                TempData["success"] = "Passenger deleted successfully!";
            }
            else
            {
                TempData["error"] = "Error occurred while deleting the passenger.";
            }

            return RedirectToAction("Index");
        }
    }
}
