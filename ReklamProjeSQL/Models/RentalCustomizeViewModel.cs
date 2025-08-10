using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ReklamProjeSQL.Models
{
    public class RentalCustomizeViewModel
    {
        public int BillboardId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public decimal PricePerDay { get; set; }
        public decimal TotalPrice => (EndDate - StartDate).Days * PricePerDay;

        public string BillboardImageUrl { get; set; }
        [Required]
        public HttpPostedFileBase UploadedImage { get; set; }
    }
}