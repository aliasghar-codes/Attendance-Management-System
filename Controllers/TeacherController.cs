using Microsoft.AspNetCore.Mvc;
using System.Data;
using AMS.Models;
using System.Data.SqlClient;
using System;

namespace AMS.Controllers
{
    public class TeacherController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Student()
        {
            return View();
        }

        public IActionResult Attendance()
        {
            return View();
        }

        public IActionResult AttendanceReport()
        {
            return View();
        }
    }


    [ApiController]
    [Route("api/[controller]")]
    public class TeacherApiController : ControllerBase
    {
        private readonly string connectionString;

        public TeacherApiController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpPost("AddStudent")]
        public IActionResult AddStudent([FromForm] string Name, [FromForm] string RollNo, [FromForm] string Class, [FromForm] string Section)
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

                    string sql = @"INSERT INTO students (name, roll_no, class, section, email) 
                           VALUES (@Name, @Roll_No, @Class, @Section, @Email)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = Name;
                        cmd.Parameters.Add("@Roll_No", SqlDbType.NVarChar).Value = RollNo;
                        cmd.Parameters.Add("@Class", SqlDbType.NVarChar).Value = Class;
                        cmd.Parameters.Add("@Section", SqlDbType.NVarChar).Value = Section;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return Ok(new { message = "Student record added successfully." });
                        }
                        else
                        {
                            return StatusCode(500, new { message = "Failed to add student." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("AddStudent Error: " + ex.Message);
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpPost("FindStudent")]
        public IActionResult FindStudent([FromForm] string RollNo)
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

                    string sql = @"SELECT name, roll_no, class, section, email 
                           FROM students 
                           WHERE email = @Email AND roll_no = @Roll_No";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;
                        cmd.Parameters.Add("@Roll_No", SqlDbType.NVarChar).Value = RollNo;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var student = new
                                {
                                    Name = reader["name"].ToString(),
                                    RollNo = reader["roll_no"].ToString(),
                                    Class = reader["class"].ToString(),
                                    Section = reader["section"].ToString(),
                                    Email = reader["email"].ToString()
                                };

                                return Ok(student);
                            }
                            else
                            {
                                return NotFound(new { message = "Student not found." });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("FindStudent Error: " + ex.Message);
                return StatusCode(500, "Internal server error.");
            }
        }


        [HttpPost("UpdateStudent")]
        public IActionResult UpdateStudent([FromForm] string Name, [FromForm] string RollNo, [FromForm] string Class, [FromForm] string Section)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine(Name, RollNo, Class, Section);
                var email = Request.Cookies["UserSession"];

                if (string.IsNullOrEmpty(email))
                {
                    return Unauthorized(new { message = "User session cookie not found." });
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                UPDATE students
                SET name = @Name,
                    class = @Class,
                    section = @Section,
                    email = @Email
                WHERE roll_no = @RollNo";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object)Name ?? DBNull.Value;
                        cmd.Parameters.Add("@Class", SqlDbType.NVarChar).Value = (object)Class ?? DBNull.Value;
                        cmd.Parameters.Add("@Section", SqlDbType.NVarChar).Value = (object)Section ?? DBNull.Value;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;
                        cmd.Parameters.Add("@RollNo", SqlDbType.NVarChar).Value = RollNo;

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return Ok(new { message = "Student record updated successfully." });
                        }
                        else
                        {
                            return NotFound(new { message = "Student not found or no changes made." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("UpdateStudent Error: " + ex.Message);
                return StatusCode(500, new { message = "Internal server error." });
            }
        }

        [HttpPost("DeleteStudent")]
        public IActionResult DeleteStudent([FromForm] string RollNo)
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

                    string sql = @"DELETE FROM students WHERE roll_no = @RollNo AND email = @Email";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@RollNo", SqlDbType.NVarChar).Value = RollNo;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return Ok(new { message = "Student record deleted successfully." });
                        }
                        else
                        {
                            return NotFound(new { message = "Student not found." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DeleteStudent Error: " + ex.Message);
                return StatusCode(500, new { message = "Internal server error." });
            }
        }


        [HttpGet("GetAllStudents")]
        public IActionResult GetAllStudentsForCurrentUser()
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
            WHERE email = @Email
            ORDER BY roll_no";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;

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

                            return Ok(results);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetAllStudentsForCurrentUser Error: " + ex.Message);
                return StatusCode(500, new { message = "Internal server error." });
            }
        }
        }
    }
