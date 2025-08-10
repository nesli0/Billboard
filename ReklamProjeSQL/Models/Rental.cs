using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReklamProjeSQL.Models
{
    public class Rental
    {
        public int Id { get; set; }
        public int AdvertiserId { get; set; }
        public int BillboardId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public string AdImagePath { get; set; }

        public User User { get; set; }
        public Billboard Billboard { get; set; }
    }
}