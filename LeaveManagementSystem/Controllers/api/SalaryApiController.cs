
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.DTOs;
using System.Security.Claims;

namespace LeaveManagementSystem.Controllers.Api
{
    [Route("api/salary")]
    [ApiController]
    public class SalaryApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SalaryApiController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpPost("set")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetSalary([FromBody] SalarySetDto dto)
        {
            // 1. Check karo ki is employee ki koi existing salary hai ya nahi
            var existingSalaries = await _context.Salaries
                .Where(s => s.UserId == dto.UserId)
                .OrderBy(s => s.EffectiveFrom)
                .ToListAsync();

            // 2. Agar koi salary nahi hai, toh directly add karo
            if (existingSalaries.Count == 0)
            {
                var newSalary = new Salary
                {
                    UserId = dto.UserId,
                    BaseSalary = dto.BaseSalary,
                    PerDayDeduction = dto.PerDayDeduction,
                    EffectiveFrom = dto.EffectiveFrom,
                    EffectiveTo = null,
                    CreatedAt = DateTime.Now
                };

                _context.Salaries.Add(newSalary);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Salary set successfully!" });
            }

            // 3. Check karo ki nayi salary ka EffectiveFrom kahan fit hota hai

            // Case A: Agar nayi salary sabse pehle shuru ho rahi hai
            if (dto.EffectiveFrom < existingSalaries.First().EffectiveFrom)
            {
                // Pehli salary ko adjust karo
                var firstSalary = existingSalaries.First();
                firstSalary.EffectiveFrom = dto.EffectiveFrom;
                firstSalary.BaseSalary = dto.BaseSalary;
                firstSalary.PerDayDeduction = dto.PerDayDeduction;
            }
            // Case B: Agar nayi salary beech mein ya baad mein shuru ho rahi hai
            else
            {
                // Current active salary dhundho
                var currentSalary = existingSalaries
                    .FirstOrDefault(s => s.EffectiveTo == null);

                if (currentSalary != null)
                {
                    // Agar nayi salary current se pehle shuru ho rahi hai
                    if (dto.EffectiveFrom <= currentSalary.EffectiveFrom)
                    {
                        // Current salary ko update karo
                        currentSalary.BaseSalary = dto.BaseSalary;
                        currentSalary.PerDayDeduction = dto.PerDayDeduction;
                        currentSalary.EffectiveFrom = dto.EffectiveFrom;
                    }
                    else
                    {
                        // Nayi salary current ke baad shuru ho rahi hai
                        // Current salary ko close karo
                        currentSalary.EffectiveTo = dto.EffectiveFrom.AddDays(-1);

                        // Nayi salary add karo
                        var newSalary = new Salary
                        {
                            UserId = dto.UserId,
                            BaseSalary = dto.BaseSalary,
                            PerDayDeduction = dto.PerDayDeduction,
                            EffectiveFrom = dto.EffectiveFrom,
                            EffectiveTo = null,
                            CreatedAt = DateTime.Now
                        };

                        _context.Salaries.Add(newSalary);
                    }
                }
                else
                {
                    // Koi active salary nahi hai, toh nayi add karo
                    var newSalary = new Salary
                    {
                        UserId = dto.UserId,
                        BaseSalary = dto.BaseSalary,
                        PerDayDeduction = dto.PerDayDeduction,
                        EffectiveFrom = dto.EffectiveFrom,
                        EffectiveTo = null,
                        CreatedAt = DateTime.Now
                    };

                    _context.Salaries.Add(newSalary);
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Salary updated successfully!" });
        }

        // ✅ Employee: Apni salary history dekhna
        [HttpGet("my-history")]
        [Authorize]
        public async Task<IActionResult> GetMySalaryHistory()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var history = await _context.Salaries
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.EffectiveFrom)
                .Select(s => new SalaryHistoryDto
                {
                    Id = s.Id,
                    BaseSalary = s.BaseSalary,
                    PerDayDeduction = s.PerDayDeduction,
                    EffectiveFrom = s.EffectiveFrom,
                    EffectiveTo = s.EffectiveTo
                })
                .ToListAsync();

            return Ok(history);
        }

        // ✅ Employee: Apni deductions dekhna
        [HttpGet("my-deductions")]
        [Authorize]
        public async Task<IActionResult> GetMyDeductions()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var deductions = await _context.SalaryDeductions
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.DeductionDate)
                .Select(d => new SalaryDeductionDto
                {
                    Id = d.Id,
                    DeductionDate = d.DeductionDate,
                    DaysDeducted = d.DaysDeducted,
                    AmountDeducted = d.AmountDeducted,
                    Reason = d.Reason
                })
                .ToListAsync();

            return Ok(deductions);
        }

        [HttpGet("current")]
        [Authorize]
        public async Task<IActionResult> GetCurrentSalary()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

            int userId = int.Parse(userIdClaim);

            var salary = await _context.Salaries
                .Where(s => s.UserId == userId && s.EffectiveTo == null)
                .FirstOrDefaultAsync();

            // ✅ FIX: Agar salary nahi mili, toh 404 dene ke bajaye 200 OK bhejo (Taaki console mein red error na aaye)
            if (salary == null)
            {
                return Ok(new
                {
                    isSet = false,
                    baseSalary = 0,
                    perDayDeduction = 0
                });
            }

            // Agar salary mil gayi, toh data bhejo
            return Ok(new
            {
                isSet = true,
                baseSalary = salary.BaseSalary,
                perDayDeduction = salary.PerDayDeduction,
                effectiveFrom = salary.EffectiveFrom
            });
        }

    }
}