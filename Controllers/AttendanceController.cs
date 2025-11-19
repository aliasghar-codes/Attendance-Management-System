using AMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Buffers.Text;
using System.Data;
using System.Data.SqlClient;

namespace AMS.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly string connectionString;

        public AttendanceController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

       
        [HttpPost("FindStudents")]
        public IActionResult FindStudents([FromForm] string Class, [FromForm] string Section)
        {
            try
            {
                var email = Request.Cookies["UserSession"];
                if (string.IsNullOrEmpty(email))
                {
                    return Unauthorized(new { message = "User session cookie not found." });
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                SELECT name, roll_no, class, section, email 
                FROM students 
                WHERE email = @Email AND class = @Class AND section = @Section";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;
                        cmd.Parameters.Add("@Class", SqlDbType.NVarChar).Value = Class;
                        cmd.Parameters.Add("@Section", SqlDbType.NVarChar).Value = Section;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            var results = new List<object>();
                            while (reader.Read())
                            {
                                results.Add(new
                                {
                                    Name = reader["name"].ToString(),
                                    RollNo = reader["roll_no"].ToString(),
                                    Class = reader["class"].ToString(),
                                    Section = reader["section"].ToString(),
                                    Email = reader["email"].ToString()
                                });
                            }

                            if (results.Count > 0)
                            {
                                return Ok(results);
                            }
                            else
                            {
                                return NotFound(new { message = "No students found for the given class and section." });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("FindStudentsByClassSection Error: " + ex.Message);
                return StatusCode(500, new { message = "Internal server error." });
            }
        }

        [HttpPost("MarkAttendance")]
        public IActionResult MarkAttendance([FromForm] string[] Name, [FromForm] string[] RollNo, [FromForm] string[] Class, [FromForm] string[] Section, [FromForm] string[] Attendance, [FromForm] DateTime Date)
        {
            try
            {
                var email = Request.Cookies["UserSession"];
                if (string.IsNullOrEmpty(email))
                {
                    return Unauthorized(new { message = "User session cookie not found." });
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    for (int i = 0; i < Name.Length; i++)
                    {
                        string sql = @"
                    INSERT INTO attendance (name, roll_no, class, section, email, attendance, date)
                    VALUES (@Name, @RollNo, @Class, @Section, @Email, @Attendance, @Date)";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = Name[i];
                            cmd.Parameters.Add("@RollNo", SqlDbType.NVarChar).Value = RollNo[i];
                            cmd.Parameters.Add("@Class", SqlDbType.NVarChar).Value = Class[i];
                            cmd.Parameters.Add("@Section", SqlDbType.NVarChar).Value = Section[i];
                            cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;
                            cmd.Parameters.Add("@Attendance", SqlDbType.NChar).Value = Attendance[i] == "true" ? "P" : "A";
                            cmd.Parameters.Add("@Date", SqlDbType.Date).Value = Date;

                            cmd.ExecuteNonQuery();
                        }
                    }
                    return Ok(new { message = "Attendance marked successfully." });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("MarkAttendance Error: " + ex.Message);
                return StatusCode(500, new { message = "Internal server error." });
            }
        }

        [HttpPost("FindAttendance")]
        public IActionResult FindAttendance([FromForm] string Class, [FromForm] string Section)
        {
            try
            {
                var email = Request.Cookies["UserSession"];
                if (string.IsNullOrEmpty(email))
                {
                    return Unauthorized(new { message = "User session cookie not found." });
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                SELECT name, roll_no, class, section, email, attendance, date 
                FROM attendance 
                WHERE email = @Email AND class = @Class AND section = @Section";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;
                        cmd.Parameters.Add("@Class", SqlDbType.NVarChar).Value = Class;
                        cmd.Parameters.Add("@Section", SqlDbType.NVarChar).Value = Section;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            var results = new List<object>();
                            while (reader.Read())
                            {
                                results.Add(new
                                {
                                    Name = reader["name"].ToString(),
                                    RollNo = reader["roll_no"].ToString(),
                                    Class = reader["class"].ToString(),
                                    Section = reader["section"].ToString(),
                                    Attendance = reader["attendance"].ToString(),
                                    Date = reader["date"].ToString(),
                                    Email = reader["email"].ToString()
                                });
                            }

                            if (results.Count > 0)
                            {
                                return Ok(results);
                            }
                            else
                            {
                                return NotFound(new { message = "No students found for the given class and section." });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("FindStudentsByClassSection Error: " + ex.Message);
                return StatusCode(500, new { message = "Internal server error." });
            }
        }

    }
}
