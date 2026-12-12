using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Controllers
{

    public class EmployeeController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        // GET: /Employee/ApplyLeave
        public IActionResult ApplyLeave()
        {
            return View();
        }

        // GET: /Employee/MyLeaves
        public IActionResult MyLeaves()
        {
            return View();
        }

        public IActionResult RequestExtraLeave()
        {
            return View();
        }

        public IActionResult MyExtraLeaves()
        {
            return View();
        }

        public IActionResult Salary()
        {
            return View();
        }

        
    }
}
