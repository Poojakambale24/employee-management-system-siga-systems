//using EmployeeManagementSystem.Models;
//using Microsoft.AspNetCore.Mvc;
//using System.Diagnostics;
//using EmployeeManagementSystem.Data;
//using Microsoft.EntityFrameworkCore;

//namespace EmployeeManagementSystem.Controllers
//{
//    public class HomeController : Controller
//    {
//        private readonly ILogger<HomeController> _logger;

//        // DATABASE CONTEXT

//        private readonly AppDbContext _context;

//        // CONSTRUCTOR

//        public HomeController(
//            ILogger<HomeController> logger,
//            AppDbContext context)
//        {
//            _logger = logger;
//            _context = context;
//        }

//        // DASHBOARD

//        public async Task<IActionResult> Index()
//        {
//            ViewBag.TotalEmployees =
//                await _context.Employees.CountAsync();

//            ViewBag.ActiveEmployees =
//                await _context.Employees
//                    .CountAsync(e => e.IsActive);

//            ViewBag.InactiveEmployees =
//                await _context.Employees
//                    .CountAsync(e => !e.IsActive);

//            ViewBag.TotalDepartments =
//                await _context.Departments.CountAsync();

//            return View();
//        }

//        // PRIVACY

//        public IActionResult Privacy()
//        {
//            return View();
//        }

//        // ERROR PAGE

//        [ResponseCache(Duration = 0,
//            Location = ResponseCacheLocation.None,
//            NoStore = true)]

//        public IActionResult Error()
//        {
//            return View(
//                new ErrorViewModel
//                {
//                    RequestId =
//                        Activity.Current?.Id ??
//                        HttpContext.TraceIdentifier
//                });
//        }
//    }
//}


using EmployeeManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalEmployees = _context.Employees.Count();

            ViewBag.TotalDepartments =
                _context.Employees
                .Select(e => e.Department)
                .Distinct()
                .Count();

            ViewBag.ActiveEmployees =
                _context.Employees.Count(e => e.IsActive);

            ViewBag.InactiveEmployees =
                _context.Employees.Count(e => !e.IsActive);

            // IMPORTANT
            ViewBag.Departments =
                _context.Employees
                .Select(e => e.Department)
                .Distinct()
                .ToList();

            var employees = _context.Employees.ToList();

            return View(employees);
        }
    }
}