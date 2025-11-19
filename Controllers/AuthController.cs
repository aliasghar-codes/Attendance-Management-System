using AMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Data;

namespace AMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly string connectionString;

        public AuthController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpPost("signup")]
        public IActionResult Signup([FromForm] SignupModel model)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "INSERT INTO signup (Username, Email, Password) VALUES (@Username, @Email, @Password)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Username", SqlDbType.NVarChar).Value = model.Username;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = model.Email;
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = model.Password;

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            var cookieOptions = new CookieOptions
                            {                      
                                Expires = DateTimeOffset.UtcNow.AddDays(7)  
                            };

                            Response.Cookies.Append("UserSession", $"{model.Email}", cookieOptions);

                            return Ok(new 
                            { message = "Signup successful!", redirectUrl = Url.Content("~/") });
                        }
                        else
                        {
                            return StatusCode(500, new { message = "Error inserting data." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
                return StatusCode(500, "Internal server error.");
            }
            }

        [HttpPost("login")]
        public IActionResult Login([FromForm] LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "SELECT Password FROM signup WHERE Email = @Email";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", model.Email ?? "");

                        var storedPassword = cmd.ExecuteScalar() as string;

                        if (storedPassword == null)
                        {
                            return Unauthorized(new { message = "User not found." });
                        }

                        if (storedPassword != model.Password) 
                        {
                            return Unauthorized(new { message = "Invalid password." });
                        }

                        var cookieOptions = new CookieOptions
                        {
                            Expires = DateTimeOffset.UtcNow.AddDays(7)
                        };

                        Response.Cookies.Append("UserSession", $"{model.Email}", cookieOptions);

                        return Ok(new { message = "Login successful", redirectUrl = Url.Content("~/") });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Login error: " + ex.Message);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpGet("GetUserData")]
        public IActionResult GetUserData()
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

                    string sql = "SELECT Username, Email FROM signup WHERE Email = @Email";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var userData = new
                                {
                                    Username = reader["Username"].ToString(),
                                    Email = reader["Email"].ToString()
                                };
                                return Ok(userData);
                            }
                            else
                            {
                                return NotFound(new { message = "User not found." });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
                return StatusCode(500, "Internal server error.");
            }
        }


    }
}
