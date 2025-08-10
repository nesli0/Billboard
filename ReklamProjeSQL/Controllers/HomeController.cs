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
    public class HomeController : Controller
    {
        private string connStr = ConfigurationManager.ConnectionStrings["ReklamDB"].ConnectionString;

        public ActionResult Index()
        {
            var availableBillboards = GetAvailableBillboards();
            var mapBillboards = GetMapBillboards();

            var model = new HomeIndexViewModel
            {
                AvailableBillboards = availableBillboards,
                MapBillboards = mapBillboards
            };

            return View(model);
        }

        // SQL’den Status = 'Available' olan panoları getir
        private List<Billboard> GetAvailableBillboards()
        {
            var list = new List<Billboard>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Billboard WHERE LOWER(Status) = 'available'";
                SqlCommand cmd = new SqlCommand(query, conn);
                var rdr = cmd.ExecuteReader();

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
                        Longitude = rdr["Longitude"] != DBNull.Value ? Convert.ToDecimal(rdr["Longitude"]) : (decimal?)null,
                        Price = rdr["Price"] != DBNull.Value ? Convert.ToDecimal(rdr["Price"]) : (decimal?)null,
                        Status = rdr["Status"].ToString(),
                        ImageUrl = rdr["ImageUrl"]?.ToString()
                    });
                }
            }

            return list;
        }

        // Harita için BillboardViewModel listesi
        private List<Billboard> GetMapBillboards()
        {
            var list = new List<Billboard>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT Id, Location, Latitude, Longitude, Status FROM Billboard WHERE Status = 'Available'";
                SqlCommand cmd = new SqlCommand(query, conn);
                var rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    list.Add(new Billboard
                    {
                        Id = Convert.ToInt32(rdr["Id"]),
                        Location = rdr["Location"].ToString(),
                        Latitude = rdr["Latitude"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Latitude"]) : null,
                        Longitude = rdr["Longitude"] != DBNull.Value ? (decimal?)Convert.ToDecimal(rdr["Longitude"]) : null,
                        Status = rdr["Status"].ToString()
                    });
                }
            }

            return list;
        }
        public ActionResult Privacy()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }
        public ActionResult FAQ()
        {
            return View();
        }

        public ActionResult Support()
        {
            return View();
        }
    }
}