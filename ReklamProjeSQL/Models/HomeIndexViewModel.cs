using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReklamProjeSQL.Models
{
    public class HomeIndexViewModel
    {
        public List<Billboard> AvailableBillboards { get; set; }
        public List<Billboard> MapBillboards { get; set; }
    }
}