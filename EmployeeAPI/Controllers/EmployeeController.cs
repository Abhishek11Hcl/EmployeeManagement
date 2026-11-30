
using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeControllers : ControllerBase
    {
        private static readonly List<Employee> employees = new List<Employee>()
        {
            new Employee
            {
                Id = 1,
                Name = "Abhi",
                Department = "IT",
                Designation = "Student",
                Salary = 10000000
            },
            new Employee
            {
                Id = 2,
                Name = "Ankit",
                Department = "IT",
                Designation = "Student",
                Salary = 10000000
            },
            new Employee
            {
                Id = 3,
                Name = "Chatur",
                Department = "IT",
                Designation = "Student",
                Salary = 10000000
            }
        };

        // GET: api/EmployeeControllers
        [HttpGet]
        public ActionResult<List<Employee>> GetEmployees()
        {
            return Ok(employees);
        }

        // GET: api/EmployeeControllers/1
        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployeeById(int id)
        {
            var employee = employees.FirstOrDefault(t => t.Id == id);

            if (employee == null)
            {
                return NotFound("Employee not found");
            }

            return Ok(employee);
        }
    }
}
