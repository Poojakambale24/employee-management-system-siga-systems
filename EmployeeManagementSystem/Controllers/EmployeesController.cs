using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public EmployeesController(
            AppDbContext context,
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // =========================
        // EMPLOYEE LIST
        // =========================

        public async Task<IActionResult> Index(
     string searchString,
     string departmentFilter,
     int page = 1)
        {
            int pageSize = 5;

            var employees =
                _context.Employees.AsQueryable();

            // SEARCH

            if (!string.IsNullOrEmpty(searchString))
            {
                employees = employees.Where(s =>
                    s.Name.Contains(searchString) ||
                    s.Email.Contains(searchString));
            }

            // DEPARTMENT FILTER

            if (!string.IsNullOrEmpty(departmentFilter))
            {
                employees = employees.Where(e =>
                    e.Department == departmentFilter);
            }

            // DEPARTMENTS FOR DROPDOWN

            ViewBag.Departments =
                await _context.Departments
                    .Select(d => d.DepartmentName)
                    .ToListAsync();

            // DASHBOARD COUNTS

            ViewBag.TotalEmployees =
                await _context.Employees.CountAsync();

            ViewBag.ActiveEmployees =
                await _context.Employees
                    .CountAsync(e => e.IsActive);

            ViewBag.InactiveEmployees =
                await _context.Employees
                    .CountAsync(e => !e.IsActive);

            ViewBag.TotalDepartments =
                await _context.Departments.CountAsync();

            // PAGINATION

            int totalEmployees =
                await employees.CountAsync();

            ViewBag.TotalPages =
                (int)Math.Ceiling(
                    totalEmployees / (double)pageSize);

            ViewBag.CurrentPage = page;

            var pagedEmployees =
                await employees
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            return View(pagedEmployees);
        }
        // =========================
        // DETAILS
        // =========================

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // =========================
        // CREATE GET
        // =========================

        public IActionResult Create()
        {
            return View();
        }

        // =========================
        // CREATE POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Employee employee,
            IFormFile ImageFile)
        {
            // TEMP DEBUG

            Console.WriteLine("CREATE METHOD HIT");

            // REMOVE VALIDATION ISSUE

            if (true)
            {
                // IMAGE UPLOAD

                if (ImageFile != null && ImageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        "employee-images");

                    // CREATE FOLDER IF NOT EXISTS

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // UNIQUE FILE NAME

                    string uniqueFileName =
                        Guid.NewGuid().ToString() +
                        "_" +
                        ImageFile.FileName;

                    string filePath = Path.Combine(
                        uploadsFolder,
                        uniqueFileName);

                    // SAVE IMAGE

                    using (var fileStream =
                        new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(fileStream);
                    }

                    // SAVE IMAGE PATH

                    employee.ImagePath =
                        "/employee-images/" + uniqueFileName;
                }

                // DEFAULT ACTIVE

                employee.IsActive = true;

                // SAVE EMPLOYEE

                _context.Employees.Add(employee);

                await _context.SaveChangesAsync();

                TempData["Success"] =
  "Employee Added Successfully!";
                // SUCCESS

                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        // =========================
        // EDIT GET
        // =========================

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }
        // =========================
        // EDIT POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Employee employee,
            IFormFile ImageFile)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

            try
            {
                // NEW IMAGE UPLOAD

                if (ImageFile != null && ImageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        "employee-images");

                    // CREATE FOLDER

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // UNIQUE FILE NAME

                    string uniqueFileName =
                        Guid.NewGuid().ToString() +
                        "_" +
                        ImageFile.FileName;

                    string filePath = Path.Combine(
                        uploadsFolder,
                        uniqueFileName);

                    // SAVE NEW IMAGE

                    using (var stream =
                        new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    // UPDATE IMAGE PATH

                    employee.ImagePath =
                        "/employee-images/" + uniqueFileName;
                }

                _context.Update(employee);

                await _context.SaveChangesAsync();
                TempData["Success"] =
    "Employee Updated Successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(employee);
            }
        }

        // =========================
        // DELETE GET
        // =========================

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // =========================
        // DELETE POST
        // =========================

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);

                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Employee Deleted Successfully!";

            return RedirectToAction(nameof(Index));
        }
        // =========================
        // TOGGLE STATUS
        // =========================

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            // TOGGLE ACTIVE / INACTIVE

            employee.IsActive = !employee.IsActive;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // =========================
        // CHECK EMPLOYEE EXISTS
        // =========================

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }
    }
}