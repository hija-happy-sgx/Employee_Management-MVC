using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace EmployeeManagement.Controllers
{
    public class EmployeeManagement : Controller
    {
        private readonly JsonFileHelper _jsonHelper;

        // Store JSON file in wwwroot or App_Data (create folder if needed)
        private readonly string _jsonFilePath;

        public EmployeeManagement(IWebHostEnvironment env)
        {
            _jsonFilePath = Path.Combine(env.ContentRootPath, "App_Data", "employees.json");
            _jsonHelper = new JsonFileHelper(_jsonFilePath);
        }

        public IActionResult Index()
        {
            var employees = _jsonHelper.ReadEmployees();
            return View(employees);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmployeeModel employee)
        {
            if (ModelState.IsValid)
            {
                var employees = _jsonHelper.ReadEmployees();
                employee.Id = employees.Any() ? employees.Max(e => e.Id) + 1 : 1;
                employees.Add(employee);
                _jsonHelper.SaveEmployees(employees);

                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        public IActionResult Edit(int id)
        {
            var employees = _jsonHelper.ReadEmployees();
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EmployeeModel employee)
        {
            if (ModelState.IsValid)
            {
                var employees = _jsonHelper.ReadEmployees();
                var emp = employees.FirstOrDefault(e => e.Id == employee.Id);
                if (emp == null)
                    return NotFound();

                emp.Name = employee.Name;
                emp.Email = employee.Email;
                emp.Department = employee.Department;

                _jsonHelper.SaveEmployees(employees);

                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        public IActionResult Delete(int id)
        {
            var employees = _jsonHelper.ReadEmployees();
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var employees = _jsonHelper.ReadEmployees();
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                employees.Remove(employee);
                _jsonHelper.SaveEmployees(employees);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
