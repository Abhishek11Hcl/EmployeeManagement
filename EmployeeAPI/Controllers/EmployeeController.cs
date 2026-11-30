using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees = new()
        {
            new Employee
            {
                Id =1,
                Name="Abhi",
                Department = "Student",
                Salary=200000
            },
             new Employee
            {
                Id =2,
                Name="Ankit",
                Department = "Student",
                Salary=400000
            },
             new Employee
            {
                Id =3,
                Name="Akash",
                Department = "Student",
                Salary=300000
            }
        };
        [HttpGet]

        public ActionResult<List<Employee>> GetEmployees()
        {
            return Ok(employees);
        }
      [HttpGet("id")]

        public ActionResult<List<Employee>> GetEmployeeById()
        {
           var employee = employees.FirstOrDefault(t=>t.Id == id);
           if(employee==null)
            {
                return NotFound("Employee not found");
            }
            return Ok(employee);
        }

    }
}