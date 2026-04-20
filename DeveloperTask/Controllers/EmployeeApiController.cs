using EmployeeTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeApiController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeApiController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Get(string? fromDate, string? toDate, string? gender)
        {
            try
            {
                var data = _context.Employees.AsQueryable();

                if (!string.IsNullOrEmpty(fromDate) &&
                    DateTime.TryParse(fromDate, out DateTime fd))
                {
                    data = data.Where(x => x.DOB.HasValue && x.DOB.Value >= fd);
                }

                if (!string.IsNullOrEmpty(toDate) &&
                    DateTime.TryParse(toDate, out DateTime td))
                {
                    data = data.Where(x => x.DOB.HasValue && x.DOB.Value <= td);
                }

                if (!string.IsNullOrEmpty(gender))
                {
                    data = data.Where(x => x.Gender == gender);
                }

                var result = data.Select(x => new
                {
                    x.Id,
                    x.EmployeeCode,
                    Name = x.FirstName + " " + x.LastName,
                    x.DOB,
                    x.Gender,
                    x.ContactNo,
                    Age = x.DOB.HasValue ? DateTime.Now.Year - x.DOB.Value.Year : 0
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server error", error = ex.Message });
            }
        }

    }
}