using EmployeeManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpDataController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public EmpDataController(EmployeeDbContext context)
        {
            _context = context;
        }

        // ===================== CREATE =====================
        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] EmpData employee)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // FK validation
                bool designationExists = await _context.Designations
                    .AnyAsync(d => d.designationId == employee.designationId);

                if (!designationExists)
                    return BadRequest("Invalid Designation Id.");

                employee.createdDate = DateTime.UtcNow;
                employee.modifiedDate = DateTime.UtcNow;

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetEmployeeById),
                    new { id = employee.employeeId }, employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ===================== READ ALL + FILTER + PAGINATION =====================
        [HttpGet]
        public async Task<IActionResult> GetEmployees(
            int? designationId,
            string? name,
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {
                var query = _context.Employees
                    .Include(e => e.Designation)
                    .ThenInclude(d => d!.Department)
                    .AsQueryable();

                if (designationId.HasValue)
                    query = query.Where(e => e.designationId == designationId.Value);

                if (!string.IsNullOrEmpty(name))
                    query = query.Where(e => e.name.Contains(name));

                int totalRecords = await query.CountAsync();

                var data = await query
                    .OrderByDescending(e => e.employeeId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(e => new
                    {
                        e.employeeId,
                        e.name,
                        e.contactNo,
                        e.email,
                        e.role,
                        DesignationName = e.Designation!.designationName,
                        DepartmentName = e.Designation!.Department!.departmentName
                    })
                    .ToListAsync();

                return Ok(new
                {
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Data = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ===================== READ BY ID =====================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            try
            {
                var employee = await _context.Employees
                    .Include(e => e.Designation)
                    .ThenInclude(d => d!.Department)
                    .Where(e => e.employeeId == id)
                    .Select(e => new
                    {
                        e.employeeId,
                        e.name,
                        e.contactNo,
                        e.email,
                        e.city,
                        e.state,
                        e.address,
                        e.role,
                        DesignationName = e.Designation!.designationName,
                        DepartmentName = e.Designation!.Department!.departmentName
                    })
                    .FirstOrDefaultAsync();

                if (employee == null)
                    return NotFound("Employee not found.");

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ===================== UPDATE =====================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmpData employee)
        {
            try
            {
                if (id != employee.employeeId)
                    return BadRequest("ID mismatch.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                bool exists = await _context.Employees.AnyAsync(e => e.employeeId == id);
                if (!exists)
                    return NotFound("Employee not found.");

                bool designationExists = await _context.Designations
                    .AnyAsync(d => d.designationId == employee.designationId);

                if (!designationExists)
                    return BadRequest("Invalid Designation Id.");

                employee.modifiedDate = DateTime.UtcNow;

                _context.Entry(employee).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ===================== DELETE =====================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(id);
                if (employee == null)
                    return NotFound("Employee not found.");

                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();

                return Ok("Employee deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
