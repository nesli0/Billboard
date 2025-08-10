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
    public class CustomerController : Controller
    {
        // GET: Customer
        private string connStr = ConfigurationManager.ConnectionStrings["ReklamDB"].ConnectionString;

        public ActionResult AvailableBillboards()
        {
            var billboards = new List<Billboard>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Billboard WHERE LOWER(Status) = 'available'";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    billboards.Add(new Billboard
                    {
                        Id = Convert.ToInt32(rdr["Id"]),
                        Location = rdr["Location"].ToString(),
                        Neighborhood = rdr["Neighborhood"].ToString(),
                        Width = rdr["Width"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Width"]) : null,
                        Height = rdr["Height"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Height"]) : null,
                        Latitude = rdr["Latitude"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Latitude"]) : null,
                        Longitude = rdr["Longitude"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Longitude"]) : null,
                        Price = rdr["Price"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Price"]) : null,
                        Status = rdr["Status"].ToString(),
                        ImageUrl = rdr["ImageUrl"]?.ToString()
                    });
                }
            }

            return View(billboards);
        }

        public ActionResult MyAds()
        {
            int advertiserId = (int)(Session["UserID"] ?? 0);
            if (advertiserId == 0)
                return RedirectToAction("Index", "Home");

            var rentals = new List<Rental>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Rental WHERE AdvertiserId = @AdvertiserId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AdvertiserId", advertiserId);

                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    rentals.Add(new Rental
                    {
                        Id = Convert.ToInt32(rdr["Id"]),
                        AdvertiserId = Convert.ToInt32(rdr["AdvertiserId"]),
                        BillboardId = Convert.ToInt32(rdr["BillboardId"]),
                        StartDate = Convert.ToDateTime(rdr["StartDate"]),
                        EndDate = Convert.ToDateTime(rdr["EndDate"]),
                        TotalPrice = Convert.ToDecimal(rdr["TotalPrice"]),
                        Status = rdr["Status"].ToString(),
                        AdImagePath = rdr["AdImagePath"]?.ToString(),

                        Billboard = GetBillboardById(Convert.ToInt32(rdr["BillboardId"]))
                    });
                }
            }

            return View(rentals);
        }

        public ActionResult StartAd()
        {
            return View();
        }

        public ActionResult Profile(int id)
        {
            var user = GetUserById(id);
            if (user == null)
                return HttpNotFound();

            return View(user);
        }

        public ActionResult ProfileEdit(int id)
        {
            var user = GetUserById(id);
            if (user == null)
                return HttpNotFound();

            return View(user);
        }

        [HttpPost]
        public ActionResult ProfileEdit(User model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(@"UPDATE [User] SET 
                    FirstName = @FirstName, 
                    LastName = @LastName, 
                    Phone = @Phone, 
                    Address = @Address, 
                    Email = @Email, 
                    BirthDay = @BirthDay 
                    WHERE Id = @Id", conn);

                cmd.Parameters.AddWithValue("@FirstName", model.FirstName);
                cmd.Parameters.AddWithValue("@LastName", model.LastName);
                cmd.Parameters.AddWithValue("@Phone", (object)model.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", (object)model.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", model.Email);
                cmd.Parameters.AddWithValue("@BirthDay", (object)model.BirthDay ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", model.Id);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Profile", new { id = model.Id });
        }

        [HttpPost]
        public ActionResult CancelRental(int id)
        {
            int userId = (int)(Session["UserID"] ?? 0);
            if (userId == 0)
                return RedirectToAction("Index", "Home");

            Rental rental = null;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(@"SELECT r.*, b.Status as BillboardStatus FROM Rental r 
                    INNER JOIN Billboard b ON r.BillboardId = b.Id
                    WHERE r.Id = @RentalId AND r.AdvertiserId = @AdvertiserId", conn);

                cmd.Parameters.AddWithValue("@RentalId", id);
                cmd.Parameters.AddWithValue("@AdvertiserId", userId);

                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        rental = new Rental
                        {
                            Id = Convert.ToInt32(rdr["Id"]),
                            AdvertiserId = Convert.ToInt32(rdr["AdvertiserId"]),
                            BillboardId = Convert.ToInt32(rdr["BillboardId"]),
                            StartDate = Convert.ToDateTime(rdr["StartDate"]),
                            EndDate = Convert.ToDateTime(rdr["EndDate"]),
                            TotalPrice = Convert.ToDecimal(rdr["TotalPrice"]),
                            Status = rdr["Status"].ToString(),
                            AdImagePath = rdr["AdImagePath"]?.ToString()
                        };
                    }
                }
            }

            if (rental == null)
                return HttpNotFound();

            if (rental.Status == "Rejected")
            {
                TempData["Error"] = "This rental has already been rejected by the admin.";
                return RedirectToAction("MyAds");
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand updateRental = new SqlCommand("UPDATE Rental SET Status = @Status WHERE Id = @Id", conn);
                updateRental.Parameters.AddWithValue("@Status", "CancelledByUser");
                updateRental.Parameters.AddWithValue("@Id", rental.Id);
                updateRental.ExecuteNonQuery();

                SqlCommand updateBillboard = new SqlCommand("UPDATE Billboard SET Status = @Status WHERE Id = @Id", conn);
                updateBillboard.Parameters.AddWithValue("@Status", "Available");
                updateBillboard.Parameters.AddWithValue("@Id", rental.BillboardId);
                updateBillboard.ExecuteNonQuery();
            }

            TempData["Msg"] = "Your rental request has been cancelled.";
            return RedirectToAction("MyAds");
        }
       
        private Billboard GetBillboardById(int id)
        {
            Billboard billboard = null;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Billboard WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);

                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        billboard = new Billboard
                        {
                            Id = Convert.ToInt32(rdr["Id"]),
                            Location = rdr["Location"].ToString(),
                            Neighborhood = rdr["Neighborhood"].ToString(),
                            Width = rdr["Width"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Width"]) : null,
                            Height = rdr["Height"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Height"]) : null,
                            Latitude = rdr["Latitude"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Latitude"]) : null,
                            Longitude = rdr["Longitude"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Longitude"]) : null,
                            Price = rdr["Price"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Price"]) : null,
                            Status = rdr["Status"].ToString(),
                            ImageUrl = rdr["ImageUrl"]?.ToString()
                        };
                    }
                }
            }
            return billboard;
        }

        private User GetUserById(int id)
        {
            User user = null;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM [User] WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);

                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        user = new User
                        {
                            Id = Convert.ToInt32(rdr["Id"]),
                            FirstName = rdr["FirstName"].ToString(),
                            LastName = rdr["LastName"].ToString(),
                            Phone = rdr["Phone"]?.ToString(),
                            Address = rdr["Address"]?.ToString(),
                            Email = rdr["Email"]?.ToString(),
                            Password = rdr["Password"]?.ToString(),
                            UserType = rdr["UserType"]?.ToString(),
                            BirthDay = rdr["BirthDay"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(rdr["BirthDay"]) : null
                        };
                    }
                }
            }
            return user;
        }
    }
}