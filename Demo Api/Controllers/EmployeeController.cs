using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Demo_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
      
        private static List<Employee> employees = new List<Employee>();

       
        [HttpGet]
        public IActionResult GetEmployees()
        {
            return Ok(employees);
        }

      
        [HttpGet("{id}")]
        public IActionResult GetEmployee(int id)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
                return NotFound($"Employee with ID {id} not found");

            return Ok(employee);
        }

        
        [HttpPost]
        public IActionResult AddEmployee([FromBody] Employee newEmployee)
        {
           
            newEmployee.Id = employees.Count > 0 ? employees.Max(e => e.Id) + 1 : 1;

            employees.Add(newEmployee);

            return CreatedAtAction(nameof(GetEmployee), new { id = newEmployee.Id }, newEmployee);
        }

       
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee updatedEmployee)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
                return NotFound($"Employee with ID {id} not found");

            employee.Name = updatedEmployee.Name;
            employee.Email = updatedEmployee.Email;
            employee.Contact = updatedEmployee.Contact;
            employee.Department = updatedEmployee.Department;

            return Ok(employee);
        }

        
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
                return NotFound($"Employee with ID {id} not found");

            employees.Remove(employee);

            return Ok($"Employee with ID {id} deleted successfully");
        }
    }

 
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Contact { get; set; }
        public string Department { get; set; }
    }
}

