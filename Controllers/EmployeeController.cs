using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OCMS2.Interfaces;
using OCMS2.Models;
using OCMS2.ViewModels;

namespace OCMS2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            return View(employees);
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var employee = new Employee
            {
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Department = model.Department,
                Position = model.Position,
                Salary = model.Salary,
                HireDate = model.HireDate,
                Status = model.Status
            };

            var success = await _employeeService.CreateEmployeeAsync(employee);

            if (success)
            {
                TempData["SuccessMessage"] = "Employee-ka si guul leh ayaa loo abuuray!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound();

            var model = new EmployeeViewModel
            {
                EmployeeId = employee.EmployeeId,
                FullName = employee.FullName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Department = employee.Department,
                Position = employee.Position,
                Salary = employee.Salary,
                HireDate = employee.HireDate,
                Status = employee.Status
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeViewModel model)
        {
            if (id != model.EmployeeId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var employee = new Employee
            {
                EmployeeId = model.EmployeeId,
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Department = model.Department,
                Position = model.Position,
                Salary = model.Salary,
                HireDate = model.HireDate,
                Status = model.Status
            };

            var success = await _employeeService.UpdateEmployeeAsync(employee);

            if (success)
            {
                TempData["SuccessMessage"] = "Employee-ka si guul leh ayaa loo cusboonaysiiyay!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Khalad ayaa dhacay.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _employeeService.DeleteEmployeeAsync(id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                success ? "Employee-ka waa la tirtiray!" : "Khalad ayaa dhacay.";

            return RedirectToAction(nameof(Index));
        }
    }
}