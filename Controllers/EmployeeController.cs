
using AdminYserApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdminYserApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : Controller
    {
        [HttpGet]
        public IActionResult GetEmployees()
        {
            List<Employee> employees = new List<Employee>()
            {
                new Employee
                {
                    EmpId = 1,
                    EmpName = "Aiswarya",
                    DeptName = "IT",
                    PfNo = "PF1001",
                    Scale = "25000-50000"
                },
                new Employee
                {
                    EmpId = 2,
                    EmpName = "Rahul",
                    DeptName = "HR",
                    PfNo = "PF1002",
                    Scale = "30000-60000"
                },
                new Employee
                {
                    EmpId = 3,
                    EmpName = "Arun",
                    DeptName = "Finance",
                    PfNo = "PF1003",
                    Scale = "35000-70000"
                }
            };

            return Ok(employees);
        }
    }
}
