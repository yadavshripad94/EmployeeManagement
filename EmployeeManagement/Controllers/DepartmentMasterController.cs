using EmployeeManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public DepartmentMasterController(EmployeeDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetDepartments(
           string? name,
           bool? isActive,
           int pageNumber = 1,
           int pageSize = 10)
        {
            try
            {
                var query = _context.Departments.AsQueryable();

                // Filter by name
                if (!string.IsNullOrEmpty(name))
                    query = query.Where(d => d.departmentName.Contains(name));

                // Filter by status
                if (isActive.HasValue)
                    query = query.Where(d => d.isActive == isActive.Value);

                int totalRecords = await query.CountAsync();

                var data = await query
                    .OrderBy(d => d.departmentName)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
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

        //GET by ID

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            try
            {
                var department = await _context.Departments.FindAsync(id);
                if (department == null)
                    return NotFound("Department not found.");

                return Ok(department);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //CREATE 
        [HttpPost]
        public async Task<IActionResult> CreateDepartment([FromBody] Department department)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                bool exists = await _context.Departments
                    .AnyAsync(d => d.departmentName.ToLower() == department.departmentName.ToLower());

                if (exists)
                    return Conflict("Department name already exists.");

                _context.Departments.Add(department);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetDepartmentById),
                    new { id = department.departmentId }, department);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, Department department)
        {
            try
            {
                if (id != department.departmentId)
                    return BadRequest("ID mismatch.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                bool exists = await _context.Departments.AnyAsync(d =>
                    d.departmentName.ToLower() == department.departmentName.ToLower()
                    && d.departmentId != id);

                if (exists)
                    return Conflict("Department name already exists.");

                _context.Entry(department).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(department);
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound("Department not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // DELETE 
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                var department = await _context.Departments.FindAsync(id);
                if (department == null)
                    return NotFound("Department not found.");

                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();

                return Ok("Department deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }


}

