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
    public class BillboardController : Controller
    {
        // GET: Billboard
        private string connStr = ConfigurationManager.ConnectionStrings["ReklamDB"].ConnectionString;

        public ActionResult Details(int id)
        {
            if (Session["User"] == null)
            {
                TempData["LoginError"] = "Please login to view billboard details.";
                return RedirectToAction("Index", "Home");
            }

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

            if (billboard == null)
                return HttpNotFound();

            return View(billboard);
        }
    }
}