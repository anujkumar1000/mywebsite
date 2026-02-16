using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MyWebsite.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        public IActionResult Register(string FullName, string Email, string Password)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Users (FullName, Email, Password) VALUES (@FullName, @Email, @Password)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", FullName);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Password", Password);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Success"] = "Registered Successfully!";
            return RedirectToAction("Login");
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Login(string Email, string Password)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT FullName FROM Users WHERE Email=@Email AND Password=@Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Password", Password);

                con.Open();
                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    HttpContext.Session.SetString("UserName", result?.ToString() ?? "");
                    TempData["Success"] = "Login Successfully!";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Invalid Email or Password";
                }
            }

            return View();
        }

        // GET: Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();                        // Clear session data
            TempData["Success"] = "Logged Out Successfully!";   // Set success message
            return RedirectToAction("Index", "Home");           // Redirect to Home page
        }
    }
}
