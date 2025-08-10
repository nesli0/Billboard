using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReklamProjeSQL.Models
{
    public class Billboard
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public string Neighborhood { get; set; }
        public string Status { get; set; }
        public decimal? Price { get; set; }
        public string ImageUrl { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}