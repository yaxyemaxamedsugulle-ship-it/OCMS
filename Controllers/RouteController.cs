using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RouteController : Controller
    {
        private readonly IRouteService _routeService;

        public RouteController(IRouteService routeService)
        {
            _routeService = routeService;
        }

        public async Task<IActionResult> Index()
        {
            var routes = await _routeService.GetAllRoutesAsync();
            return View(routes);
        }

        public async Task<IActionResult> Details(int id)
        {
            var route = await _routeService.GetRouteByIdAsync(id);
            if (route == null) return NotFound();
            return View(route);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RouteViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var route = new OCMS2.Models.Route
            {
                Origin = model.Origin,
                Destination = model.Destination,
                DistanceKm = model.DistanceKm,
                EstimatedTimeHours = model.EstimatedTimeHours,
                Status = model.Status
            };

            var success = await _routeService.CreateRouteAsync(route);

            if (success)
            {
                TempData["SuccessMessage"] = "Route-ka si guul leh ayaa loo abuuray!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var route = await _routeService.GetRouteByIdAsync(id);
            if (route == null) return NotFound();

            var model = new RouteViewModel
            {
                RouteId = route.RouteId,
                Origin = route.Origin,
                Destination = route.Destination,
                DistanceKm = route.DistanceKm,
                EstimatedTimeHours = route.EstimatedTimeHours,
                Status = route.Status
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RouteViewModel model)
        {
            if (id != model.RouteId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var route = new OCMS2.Models.Route
            {
                RouteId = model.RouteId,
                Origin = model.Origin,
                Destination = model.Destination,
                DistanceKm = model.DistanceKm,
                EstimatedTimeHours = model.EstimatedTimeHours,
                Status = model.Status
            };

            var success = await _routeService.UpdateRouteAsync(route);

            if (success)
            {
                TempData["SuccessMessage"] = "Route-ka si guul leh ayaa loo cusboonaysiiyay!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _routeService.DeleteRouteAsync(id);
                TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                    success ? "Route-ka waa la tirtiray!" : "Khalad ayaa dhacay.";
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                TempData["ErrorMessage"] = "Route-kan lama tirtiri karo — shipments ayaa weli ku xiran.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}