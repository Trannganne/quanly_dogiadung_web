using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class GioHangItem
    {
        public string MASP { get; set; }
        public string TENSP { get; set; }
        public string HINHDAIDIEN { get; set; }
        public int GIA { get; set; }
        public int SOLUONG { get; set; }
        public int THANHTIEN
        {
            get { return GIA * SOLUONG; }
        }
    }
}