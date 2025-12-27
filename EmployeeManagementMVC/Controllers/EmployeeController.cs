using Microsoft.AspNetCore.Mvc;
using EmployeeManagementMVC.Data;
using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeDbContext _context;

        public EmployeeController(EmployeeDbContext context)
        {
            _context = context;
        }

        // GET: Employee
        public IActionResult Index()
        {
            return View(_context.Employees.ToList());
        }

        // GET: Employee/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        // GET: Employee/Edit/5
        public IActionResult Edit(int id)
        {
            return View(_context.Employees.Find(id));
        }

        // POST: Employee/Edit
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: Employee/Delete/5
        public IActionResult Delete(int id)
        {
            return View(_context.Employees.Find(id));
        }

        // POST: Employee/Delete
        [HttpPost]
        public IActionResult Delete(Employee employee)
        {
            var emp = _context.Employees.Find(employee.EmployeeId);
            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
