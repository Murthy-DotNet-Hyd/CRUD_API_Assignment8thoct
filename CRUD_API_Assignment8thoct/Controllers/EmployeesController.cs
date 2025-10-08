using CRUD_API_Assignment8thoct.Models;
using CRUD_API_Assignment8thoct.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_API_Assignment8thoct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;

        public EmployeesController(IEmployeeRepository repo)
        {
            _repo = repo;
        }

       
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            return Ok(_repo.GetAllEmployees());
        }

     
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _repo.GetEmployeeById(id);
            if (employee == null)
                return NotFound(new { message = "Employee not found" });
            return Ok(employee);
        }

       
        [HttpGet("bydepartment")]
        public IActionResult GetEmployeeByDep([FromQuery] string department)
        {
            var employee = _repo.GetEmployeeByDep(department);
            if (employee == null)
                return NotFound(new { message = $"No employee found in {department} department" });
            return Ok(employee);
        }

        
        [HttpPost]
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _repo.AddEmployee(employee);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

      
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (id != employee.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = _repo.GetEmployeeById(id);
            if (existing == null)
                return NotFound();

            _repo.UpdateEmployee(employee);
            return NoContent();
        }

     
        [HttpPatch("{id}")]
        public IActionResult PatchEmployee(int id, [FromBody] Employee partial)
        {
            var existing = _repo.GetEmployeeById(id);
            if (existing == null)
                return NotFound();

            _repo.Patch(id, partial.Name, partial.Email);
            return Ok(_repo.GetEmployeeById(id));
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var existing = _repo.GetEmployeeById(id);
            if (existing == null)
                return NotFound();

            _repo.DeleteEmployee(id);
            return NoContent();
        }

        
        [HttpOptions]
        public IActionResult Options()
        {
            Response.Headers.Add("Allow", "GET, POST, PUT, PATCH, DELETE, OPTIONS");
            return Ok();
        }
    }
}
