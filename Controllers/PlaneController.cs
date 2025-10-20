using AirlimeMS.DataAccess;
using AirlineMS.Models;
using Microsoft.AspNetCore.Mvc;
namespace AirlineMS.Controllers
{
    public class PlaneController : Controller
    {
        public IActionResult Index()
        {
            var planes = PlaneDL.GetAllPlanes();
            return View(planes);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Plane plane)
        {
            if (ModelState.IsValid)
            {
                PlaneDL.AddPlane(plane);
                TempData["success"] = "Plane created successfully.";
                return RedirectToAction("Index");
            }
            return View(plane);
        }

        public IActionResult Edit(int id)
        {
            var plane = PlaneDL.GetPlaneById(id);
            if (plane == null) return NotFound();
            return View(plane);
        }

        [HttpPost]
        public IActionResult Edit(Plane plane)
        {
            if (ModelState.IsValid)
            {
                PlaneDL.UpdatePlane(plane);
                TempData["success"] = "Plane updated successfully.";
                return RedirectToAction("Index");
            }
            return View(plane);
        }

        public IActionResult Delete(int id)
        {
            var plane = PlaneDL.GetPlaneById(id);
            if (plane == null) return NotFound();
            return View(plane);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            bool success = PlaneDL.DeletePlane(id);
            if (success)
            {

                TempData["success"] = "Plane deleted successfully.";
            }
            else
            {
                TempData["error"] = "Plane couldnt delete becauyse it has flights";
            }

                return RedirectToAction("Index");
        }
    }
}

