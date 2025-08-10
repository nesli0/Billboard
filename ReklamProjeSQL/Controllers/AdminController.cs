using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ReklamProjeSQL.Models;

namespace ReklamProjeSQL.Controllers
{
    public class AdminController : Controller
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ReklamDB"].ConnectionString;

        public ActionResult Dashboard()
        {
            var model = new ListViewModel
            {
                Users = GetUsers(),
                Billboards = GetBillboards(),
                Rentals = GetRentals()
            };
            return View(model);
        }
        [HttpPost]
        public ActionResult AddBillboard(Billboard model, HttpPostedFileBase ImageFile)
        {
            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                string fileName = Path.GetFileName(ImageFile.FileName);
                string path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                ImageFile.SaveAs(path);
                model.ImageUrl = "/Uploads/" + fileName;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = @"INSERT INTO Billboard (Location, Neighborhood, Width, Height, Latitude, Longitude, Price, Status, ImageUrl)
                         VALUES (@Location, @Neighborhood, @Width, @Height, @Latitude, @Longitude, @Price, @Status, @ImageUrl)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Location", model.Location);
                cmd.Parameters.AddWithValue("@Neighborhood", model.Neighborhood);
                cmd.Parameters.AddWithValue("@Width", model.Width ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Height", model.Height ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Latitude", model.Latitude ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Longitude", model.Longitude ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", model.Price ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", model.Status);
                cmd.Parameters.AddWithValue("@ImageUrl", model.ImageUrl ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }

            TempData["Msg"] = "Billboard added successfully.";
            return RedirectToAction("Dashboard");
        }
        public ActionResult EditUser(int id)
        {
            var user = GetUserById(id);
            if (user == null)
                return HttpNotFound();
            return View(user);
        }

        [HttpPost]
        public ActionResult EditUser(User model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE [User] SET FirstName=@FirstName, LastName=@LastName, Email=@Email, BirthDay=@BirthDay, Phone=@Phone, Address=@Address, Password=@Password WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", model.Id);
                cmd.Parameters.AddWithValue("@FirstName", model.FirstName);
                cmd.Parameters.AddWithValue("@LastName", model.LastName);
                cmd.Parameters.AddWithValue("@Email", model.Email);
                cmd.Parameters.AddWithValue("@BirthDay", model.BirthDay ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", model.Phone ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", model.Address ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Password", model.Password);
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Dashboard");
        }
        [HttpPost]
        public ActionResult DeleteUser(int id)
        {
            int adminId = (int)(Session["UserID"] ?? 0);
            string userType = Session["UserType"]?.ToString().ToLower();

            if (adminId == 0 || userType != "admin")
            {
                return RedirectToAction("Index", "Home");
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM [User] WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    TempData["Error"] = "User not found or already deleted.";
                }
                else
                {
                    TempData["Msg"] = "User deleted successfully.";
                }
            }

            return RedirectToAction("Dashboard");
        }
        public ActionResult EditBillboard(int id)
        {
            var billboard = GetBillboardById(id);
            if (billboard == null)
                return HttpNotFound();
            return View(billboard);
        }

        [HttpPost]
        public ActionResult EditBillboard(Billboard model, HttpPostedFileBase ImageFile)
        {
            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                string fileName = Path.GetFileName(ImageFile.FileName);
                string path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                ImageFile.SaveAs(path);
                model.ImageUrl = "/Uploads/" + fileName;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Billboard SET Location=@Location, Neighborhood=@Neighborhood, Width=@Width, Height=@Height, Latitude=@Latitude, Longitude=@Longitude, Price=@Price, Status=@Status, ImageUrl=@ImageUrl WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", model.Id);
                cmd.Parameters.AddWithValue("@Location", model.Location);
                cmd.Parameters.AddWithValue("@Neighborhood", model.Neighborhood);
                cmd.Parameters.AddWithValue("@Width", model.Width ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Height", model.Height ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Latitude", model.Latitude ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Longitude", model.Longitude);
                cmd.Parameters.AddWithValue("@Price", model.Price ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", model.Status);
                cmd.Parameters.AddWithValue("@ImageUrl", model.ImageUrl ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public ActionResult DeleteBillboard(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM Billboard WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    TempData["Error"] = "Billboard not found or already deleted.";
                }
                else
                {
                    TempData["Msg"] = "Billboard deleted successfully.";
                }
            }

            return RedirectToAction("Dashboard");
        }


        private List<User> GetUsers()
        {
            var users = new List<User>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM [User]", conn);
                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    users.Add(new User
                    {
                        Id = Convert.ToInt32(rdr["Id"]),
                        FirstName = rdr["FirstName"].ToString(),
                        LastName = rdr["LastName"].ToString(),
                        Phone = rdr["Phone"] != DBNull.Value ? rdr["Phone"].ToString() : null,
                        Address = rdr["Address"] != DBNull.Value ? rdr["Address"].ToString() : null,
                        Email = rdr["Email"] != DBNull.Value ? rdr["Email"].ToString() : null,
                        Password = rdr["Password"] != DBNull.Value ? rdr["Password"].ToString() : null,
                        UserType = rdr["UserType"] != DBNull.Value ? rdr["UserType"].ToString() : null,
                        BirthDay = rdr["BirthDay"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(rdr["BirthDay"]) : null
                    });
                }
            }
            return users;
        }

        private List<Billboard> GetBillboards()
        {
            var list = new List<Billboard>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Billboard", conn);
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    list.Add(new Billboard
                    {
                        Id = Convert.ToInt32(rdr["Id"]),
                        Location = rdr["Location"].ToString(),
                        Neighborhood = rdr["Neighborhood"].ToString(),
                        Width = rdr["Width"] != DBNull.Value ? Convert.ToDecimal(rdr["Width"]) : (decimal?)null,
                        Height = rdr["Height"] != DBNull.Value ? Convert.ToDecimal(rdr["Height"]) : (decimal?)null,
                        Latitude = rdr["Latitude"] != DBNull.Value ? Convert.ToDecimal(rdr["Latitude"]) : (decimal?)null,
                        Longitude = rdr["Longitude"] != DBNull.Value ? Convert.ToDecimal(rdr["Longitude"]) : 0,
                        Price = rdr["Price"] != DBNull.Value ? Convert.ToDecimal(rdr["Price"]) : (decimal?)null,
                        Status = rdr["Status"].ToString(),
                        ImageUrl = rdr["ImageUrl"].ToString()
                    });
                }
            }
            return list;
        }

        private List<Rental> GetRentals()
        {
            var rentals = new List<Rental>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Rental", conn);
                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    int advertiserId = Convert.ToInt32(rdr["AdvertiserId"]);
                    int billboardId = Convert.ToInt32(rdr["BillboardId"]);

                    rentals.Add(new Rental
                    {
                        Id = Convert.ToInt32(rdr["Id"]),
                        AdvertiserId = advertiserId,
                        BillboardId = billboardId,
                        StartDate = Convert.ToDateTime(rdr["StartDate"]),
                        EndDate = Convert.ToDateTime(rdr["EndDate"]),
                        TotalPrice = Convert.ToDecimal(rdr["TotalPrice"]),
                        Status = rdr["Status"].ToString(),
                        AdImagePath = rdr["AdImagePath"]?.ToString(),

                        // 👇 navigation benzeri manuel yüklemeler
                        User = GetUserById(advertiserId),
                        Billboard = GetBillboardById(billboardId)
                    });
                }
            }

            return rentals;
        }

        private Billboard GetBillboardById(int id)
        {
            Billboard result = null;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Billboard WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    result = new Billboard
                    {
                        Id = Convert.ToInt32(rdr["Id"]),
                        Location = rdr["Location"].ToString(),
                        Width = rdr["Width"] != DBNull.Value ? Convert.ToDecimal(rdr["Width"]) : (decimal?)null,
                        Height = rdr["Height"] != DBNull.Value ? Convert.ToDecimal(rdr["Height"]) : (decimal?)null,
                        Neighborhood = rdr["Neighborhood"].ToString(),
                        Status = rdr["Status"].ToString(),
                        Price = rdr["Price"] != DBNull.Value ? Convert.ToDecimal(rdr["Price"]) : (decimal?)null,
                        ImageUrl = rdr["ImageUrl"].ToString(),
                        Latitude = rdr["Latitude"] != DBNull.Value ? Convert.ToDecimal(rdr["Latitude"]) : (decimal?)null,
                        Longitude = rdr["Longitude"] != DBNull.Value ? Convert.ToDecimal(rdr["Longitude"]) : 0
                    };
                }
            }
            return result;
        }

        private User GetUserById(int id)
        {
            User result = null;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM [User] WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    result = new User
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
            return result;
        }
        [HttpPost]
        public ActionResult DeleteRental(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Önce pano durumunu Available yapalım
                string getBillboardIdQuery = "SELECT BillboardId FROM Rental WHERE Id = @Id";
                int billboardId;
                using (SqlCommand cmd = new SqlCommand(getBillboardIdQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    var result = cmd.ExecuteScalar();
                    if (result == null) return HttpNotFound();
                    billboardId = Convert.ToInt32(result);
                }

                string updateBillboardStatus = "UPDATE Billboard SET Status = 'Available' WHERE Id = @BillboardId";
                using (SqlCommand cmd = new SqlCommand(updateBillboardStatus, conn))
                {
                    cmd.Parameters.AddWithValue("@BillboardId", billboardId);
                    cmd.ExecuteNonQuery();
                }

                // Sonra rental kaydını sil
                string deleteRental = "DELETE FROM Rental WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(deleteRental, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Msg"] = "Rental deleted successfully.";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public ActionResult ApproveRental(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string getBillboardIdQuery = "SELECT BillboardId FROM Rental WHERE Id = @Id";
                int billboardId;
                using (SqlCommand cmd = new SqlCommand(getBillboardIdQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    var result = cmd.ExecuteScalar();
                    if (result == null) return HttpNotFound();
                    billboardId = Convert.ToInt32(result);
                }

                string updateRentalStatus = "UPDATE Rental SET Status = 'Approved' WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(updateRentalStatus, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }

                string updateBillboardStatus = "UPDATE Billboard SET Status = 'Occupied' WHERE Id = @BillboardId";
                using (SqlCommand cmd = new SqlCommand(updateBillboardStatus, conn))
                {
                    cmd.Parameters.AddWithValue("@BillboardId", billboardId);
                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Msg"] = "Rental approved successfully.";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public ActionResult CancelRental(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string getBillboardIdQuery = "SELECT BillboardId FROM Rental WHERE Id = @Id";
                int billboardId;
                using (SqlCommand cmd = new SqlCommand(getBillboardIdQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    var result = cmd.ExecuteScalar();
                    if (result == null) return HttpNotFound();
                    billboardId = Convert.ToInt32(result);
                }

                string updateRentalStatus = "UPDATE Rental SET Status = 'Rejected' WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(updateRentalStatus, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }

                string updateBillboardStatus = "UPDATE Billboard SET Status = 'Available' WHERE Id = @BillboardId";
                using (SqlCommand cmd = new SqlCommand(updateBillboardStatus, conn))
                {
                    cmd.Parameters.AddWithValue("@BillboardId", billboardId);
                    cmd.ExecuteNonQuery();
                }
            }

            TempData["Msg"] = "Rental rejected.";
            return RedirectToAction("Dashboard");
        }
    
}
}