using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReklamProjeSQL.Models
{
    public class RentalViewModel
    {
        public int Id { get; set; }
        public int AdvertiserId { get; set; }
        public int BillboardId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
    }
}