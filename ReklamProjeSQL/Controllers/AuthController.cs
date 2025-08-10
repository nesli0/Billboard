using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ReklamProjeSQL.Models;

namespace ReklamProjeSQL.Controllers
{
    public class AuthController : Controller
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ReklamDB"].ConnectionString;

        [HttpGet]
        public JsonResult CheckEmail(string email)
        {
            bool exists = false;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE Email = @Email", conn);
                cmd.Parameters.AddWithValue("@Email", email);

                int count = (int)cmd.ExecuteScalar();
                exists = count > 0;
            }

            return Json(new { exists = exists }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Register(User register)
        {
            if (!ModelState.IsValid)
            {
                TempData["LoginError"] = "Please fill in all required fields.";
                return RedirectToAction("Index", "Home");
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Email var mı kontrol et
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM [User] WHERE Email = @Email", conn);
                checkCmd.Parameters.AddWithValue("@Email", register.Email);
                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    TempData["LoginError"] = "This email is already taken.";
                    return RedirectToAction("Index", "Home");
                }

                // Yeni kullanıcı ekle
                SqlCommand insertCmd = new SqlCommand(@"INSERT INTO [User] 
                    (FirstName, LastName, Email, Password, UserType, Phone, Address, BirthDay)
                    VALUES (@FirstName, @LastName, @Email, @Password, @UserType, @Phone, @Address, @BirthDay)", conn);

                insertCmd.Parameters.AddWithValue("@FirstName", register.FirstName);
                insertCmd.Parameters.AddWithValue("@LastName", register.LastName);
                insertCmd.Parameters.AddWithValue("@Email", register.Email);
                insertCmd.Parameters.AddWithValue("@Password", register.Password);
                insertCmd.Parameters.AddWithValue("@UserType", "user");
                insertCmd.Parameters.AddWithValue("@Phone", (object)register.Phone ?? DBNull.Value);
                insertCmd.Parameters.AddWithValue("@Address", (object)register.Address ?? DBNull.Value);
                insertCmd.Parameters.AddWithValue("@BirthDay", (object)register.BirthDay ?? DBNull.Value);

                insertCmd.ExecuteNonQuery();
            }

            TempData["Success"] = "Registration successful. You can now log in.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["LoginError"] = "Email and password cannot be empty.";
                return RedirectToAction("Index", "Home");
            }

            User user = null;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM [User] WHERE Email = @Email AND Password = @Password", conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        user = new User
                        {
                            Id = Convert.ToInt32(rdr["Id"]),
                            FirstName = rdr["FirstName"].ToString(),
                            LastName = rdr["LastName"].ToString(),
                            UserType = rdr["UserType"]?.ToString()
                        };
                    }
                }
            }

            if (user != null)
            {
                Session["UserID"] = user.Id;
                Session["User"] = user.FirstName + " " + user.LastName;
                Session["UserType"] = user.UserType;

                if (user.UserType?.ToLower() == "admin")
                    return RedirectToAction("Dashboard", "Admin");

                return RedirectToAction("Index", "Home");
            }

            TempData["LoginError"] = "Invalid email or password.";
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}