using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReklamProjeSQL.Models
{
    public class ListViewModel
    {
        public List<User> Users { get; set; }
        public List<Billboard> Billboards { get; set; }
        public List<Rental> Rentals { get; set; }
    }
}