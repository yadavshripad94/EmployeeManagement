using EmployeeManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public DesignationController(EmployeeDbContext context)
        {
            _context = context;
        }

        // ===================== CREATE =====================
        [HttpPost]
        public async Task<IActionResult> CreateDesignation([FromBody] Designation designation)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Check Department exists
                bool departmentExists = await _context.Departments
                    .AnyAsync(d => d.departmentId == designation.departmentId);

                if (!departmentExists)
                    return BadRequest("Invalid Department Id.");

                // Unique designation per department
                bool exists = await _context.Designations.AnyAsync(d =>
                    d.departmentId == designation.departmentId &&
                    d.designationName.ToLower() == designation.designationName.ToLower());

                if (exists)
                    return Conflict("Designation already exists in this department.");

                _context.Designations.Add(designation);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetDesignationById),
                    new { id = designation.designationId }, designation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ===================== READ ALL + FILTER + PAGINATION =====================
        [HttpGet]
        public async Task<IActionResult> GetDesignations(
            int? departmentId,
            string? name,
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {
                var query = _context.Designations
                    .Include(d => d.Department)
                    .AsQueryable();

                if (departmentId.HasValue)
                    query = query.Where(d => d.departmentId == departmentId.Value);

                if (!string.IsNullOrEmpty(name))
                    query = query.Where(d => d.designationName.Contains(name));

                int totalRecords = await query.CountAsync();

                var data = await query
                    .OrderBy(d => d.designationName)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(d => new
                    {
                        d.designationId,
                        d.designationName,
                        d.departmentId,
                        DepartmentName = d.Department!.departmentName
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
        public async Task<IActionResult> GetDesignationById(int id)
        {
            try
            {
                var designation = await _context.Designations
                    .Include(d => d.Department)
                    .Where(d => d.designationId == id)
                    .Select(d => new
                    {
                        d.designationId,
                        d.designationName,
                        d.departmentId,
                        DepartmentName = d.Department!.departmentName
                    })
                    .FirstOrDefaultAsync();

                if (designation == null)
                    return NotFound("Designation not found.");

                return Ok(designation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ===================== UPDATE =====================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDesignation(int id, [FromBody] Designation designation)
        {
            try
            {
                if (id != designation.designationId)
                    return BadRequest("ID mismatch.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                bool departmentExists = await _context.Departments
                    .AnyAsync(d => d.departmentId == designation.departmentId);

                if (!departmentExists)
                    return BadRequest("Invalid Department Id.");

                bool exists = await _context.Designations.AnyAsync(d =>
                    d.departmentId == designation.departmentId &&
                    d.designationName.ToLower() == designation.designationName.ToLower() &&
                    d.designationId != id);

                if (exists)
                    return Conflict("Designation already exists in this department.");

                _context.Entry(designation).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(designation);
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound("Designation not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ===================== DELETE =====================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDesignation(int id)
        {
            try
            {
                var designation = await _context.Designations.FindAsync(id);
                if (designation == null)
                    return NotFound("Designation not found.");

                _context.Designations.Remove(designation);
                await _context.SaveChangesAsync();

                return Ok("Designation deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
