using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LeaveManagementSystem.Models;
using System.Security.Claims;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LeaveManagementSystem.Controllers.Api
{
    [Route("api/users")]
    [ApiController]
    public class UsersApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("employees")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetEmployees(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string search = "",
    [FromQuery] string fromDate = "",
    [FromQuery] string toDate = "")
        {
            try
            {
                // ✅ Page aur PageSize ko safe range mein rakho
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 10;
                if (pageSize > 100) pageSize = 100;

                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var currentUser = await _context.Users.FindAsync(currentUserId);
                if (currentUser == null) return Unauthorized(new { message = "User not found" });

                int? managerIdFilter = (currentUser.RoleId == 2) ? currentUserId : (int?)null;
                string searchTerm = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

                // ✅ Dates ko safely DateTime mein parse karo (invalid ya empty ho toh NULL)
                DateTime? parsedFromDate = DateTime.TryParse(fromDate, out var fd)
                    ? fd.Date
                    : (DateTime?)null;

                DateTime? parsedToDate = DateTime.TryParse(toDate, out var td)
                    ? td.Date.AddDays(1).AddTicks(-1) // End of day tak include karne ke liye
                    : (DateTime?)null;

                var employees = new List<object>();
                int totalRecords = 0;

                using (var connection = _context.Database.GetDbConnection())
                {
                    if (connection.State != ConnectionState.Open)
                        await connection.OpenAsync();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "GetEmployeesPaginated";
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 30;

                        command.Parameters.Add(new SqlParameter("@ManagerId", SqlDbType.Int) { Value = (object)managerIdFilter ?? DBNull.Value });
                        command.Parameters.Add(new SqlParameter("@SearchTerm", SqlDbType.NVarChar, 100) { Value = (object)searchTerm ?? DBNull.Value });
                        command.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = (object)parsedFromDate ?? DBNull.Value });
                        command.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = (object)parsedToDate ?? DBNull.Value });
                        command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = page });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = pageSize });

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            // ✅ STEP 1: Pehla Result Set (Employees Data) padho
                            while (await reader.ReadAsync())
                            {
                                employees.Add(new
                                {
                                    id = Convert.ToInt32(reader["Id"]),
                                    fullName = reader["FullName"].ToString(),
                                    email = reader["Email"].ToString()
                                });
                            }

                            // ✅ STEP 2: Dusra Result Set (Total Count) padho
                            if (await reader.NextResultAsync())
                            {
                                if (await reader.ReadAsync())
                                {
                                    totalRecords = Convert.ToInt32(reader["TotalRecords"]);
                                }
                            }
                        }
                    }
                }

                int totalPages = (totalRecords > 0) ? (int)Math.Ceiling(totalRecords / (double)pageSize) : 0;

                return Ok(new
                {
                    items = employees,
                    totalRecords = totalRecords,
                    currentPage = page,
                    totalPages = totalPages,
                    hasPrevious = page > 1,
                    hasNext = page < totalPages
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Server Error",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }
    }
}

