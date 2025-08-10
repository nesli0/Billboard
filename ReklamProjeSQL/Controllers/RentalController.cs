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
    public class RentalController : Controller
    {
        // GET: Rental
        private string connStr = ConfigurationManager.ConnectionStrings["ReklamDB"].ConnectionString;

        [HttpPost]
        public ActionResult RentRedirect(int BillboardId, DateTime StartDate, DateTime EndDate)
        {
            Billboard billboard = null;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Billboard WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", BillboardId);

                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        billboard = new Billboard
                        {
                            Id = BillboardId,
                            Price = rdr["Price"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Price"]) : null,
                            ImageUrl = rdr["ImageUrl"]?.ToString()
                        };
                    }
                }
            }

            if (billboard == null)
                return HttpNotFound();

            var model = new RentalCustomizeViewModel
            {
                BillboardId = BillboardId,
                StartDate = StartDate,
                EndDate = EndDate,
                PricePerDay = billboard.Price ?? 0,
                BillboardImageUrl = billboard.ImageUrl
            };

            return View("Customize", model);
        }

        [HttpPost]
        public ActionResult Customize(RentalCustomizeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string imagePath = null;
            if (model.UploadedImage != null && model.UploadedImage.ContentLength > 0)
            {
                var fileName = Path.GetFileName(model.UploadedImage.FileName);
                imagePath = "/Uploads/" + fileName;
                var fullPath = Server.MapPath("~" + imagePath);
                model.UploadedImage.SaveAs(fullPath);
            }

            int userId = (int)(Session["UserID"] ?? 0);
            if (userId == 0)
            {
                // Kullanıcı giriş yapmamışsa login sayfasına yönlendirebilirsin
                return RedirectToAction("Login", "Account");
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Rental ekle
                SqlCommand insertCmd = new SqlCommand(
                    @"INSERT INTO Rental (AdvertiserId, BillboardId, StartDate, EndDate, TotalPrice, Status, AdImagePath) 
                      VALUES (@AdvertiserId, @BillboardId, @StartDate, @EndDate, @TotalPrice, @Status, @AdImagePath)", conn);

                insertCmd.Parameters.AddWithValue("@AdvertiserId", userId);
                insertCmd.Parameters.AddWithValue("@BillboardId", model.BillboardId);
                insertCmd.Parameters.AddWithValue("@StartDate", model.StartDate);
                insertCmd.Parameters.AddWithValue("@EndDate", model.EndDate);
                insertCmd.Parameters.AddWithValue("@TotalPrice", model.TotalPrice);
                insertCmd.Parameters.AddWithValue("@Status", "Waiting");
                insertCmd.Parameters.AddWithValue("@AdImagePath", (object)imagePath ?? DBNull.Value);

                insertCmd.ExecuteNonQuery();

                // Billboard durumunu "Waiting" yap
                SqlCommand updateCmd = new SqlCommand("UPDATE Billboard SET Status = @Status WHERE Id = @Id", conn);
                updateCmd.Parameters.AddWithValue("@Status", "Waiting");
                updateCmd.Parameters.AddWithValue("@Id", model.BillboardId);

                updateCmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index", "Home");
        }
    }
}