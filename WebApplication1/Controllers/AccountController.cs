using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        QL_DOGIADUNGEntities data= new QL_DOGIADUNGEntities();
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangKy(FormCollection fc)
        {
            string username = fc["TENDANGNHAP"];
            string password = fc["MATKHAU"];
            string hoten = fc["HOTEN"];
            string email = fc["EMAIL"];
            string sdt=fc["SDT"];
            string diachi = fc["DIACHI"];



            var existingUser = data.TAIKHOANs.FirstOrDefault(t => t.TENDANGNHAP == username);
            if (existingUser != null)
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại!";
                return View();
            }

            // Sinh mã tự động
            string matk = "TK" + DateTime.Now.Ticks.ToString().Substring(10);
            string makh = "KH" + DateTime.Now.Ticks.ToString().Substring(10);

            // Thêm tài khoản mới (mặc định là khách hàng)
            var tk = new TAIKHOAN
            {
                MATK = matk,
                MALOAI = "L001", // Hoặc mã loại người dùng trong bảng LOAINGUOIDUNG
                TENDANGNHAP = username,
                MATKHAU = password,
                MA_TTTK = "TTTK001" 
            };
            data.TAIKHOANs.Add(tk);

            // Thêm thông tin khách hàng
            var kh = new KHACHHANG
            {
                MAKH = makh,
                HOTEN = hoten,
                EMAIL = email,
                SDT = sdt,
                DIACHI = diachi,
                MATK = matk
            };
            data.KHACHHANGs.Add(kh);

            data.SaveChanges();

            ViewBag.Success = "Đăng ký thành công!";
            return RedirectToAction("DangNhap","Account");
        }

        public ActionResult DangNhap()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DangNhap(FormCollection fc)
        {
            string username = fc["username"];
            string password = fc["password"];

            TAIKHOAN tk=data.TAIKHOANs.FirstOrDefault(t=>t.TENDANGNHAP==username&&t.MATKHAU==password);

            if (tk==null)
            {
                ViewBag.Error = "Lỗi: Không tìm thấy tài khoản này!";
                return View();
            }

            if (tk.MA_TTTK.Trim().ToUpper() != "TTTK001")
            {
                ViewBag.Error = "Tài khoản đang bị khóa!" + tk.MA_TTTK+tk.MALOAI;
                return View();
            }

            Session["TAIKHOAN"] = tk;
            
            //if (tk.MALOAI.Trim().ToUpper() == "L002")
            //    return RedirectToAction("Index_1","Home");
            //else
                return RedirectToAction("Index", "Home");

        }

        public ActionResult DangXuat()
        {
            // Xóa toàn bộ session
           // Session.Clear();

            // Hoặc chỉ xóa session tài khoản
             Session["TAIKHOAN"] = null;

            // Trả về trang đăng nhập
            return RedirectToAction("DangNhap", "Account");
        }

        

    }
}