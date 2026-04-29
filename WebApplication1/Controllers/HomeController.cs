using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using WebApplication1.Models;
using System.IO;
using System.Text.RegularExpressions;


namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        QL_DOGIADUNGEntities data= new QL_DOGIADUNGEntities();

        //======================================== KHÁCH HÀNG ==============================================================

        public ActionResult Index()
        {
            

            List<SANPHAM> ds=data.SANPHAMs.ToList();
            return View(ds);
        }

        public ActionResult menu_loai()
        {
            List<NHOMSP> ds_nhom=data.NHOMSPs.ToList();

            List<DANHMUC> ds_danhmuc = data.DANHMUCs.ToList();
            ViewBag.DSDM = ds_danhmuc;
            return View(ds_nhom);
        }

        public ActionResult HTSanPhamtheoDM(string madm)
        {
            List<SANPHAM> dsSP = data.SANPHAMs.Where(item => item.MADM == madm).ToList();
            return View("Index", dsSP);
        }

        public ActionResult SanPhamLienQuan(string madm)
        {
            List<SANPHAM> dsSP = data.SANPHAMs.Where(item => item.MADM == madm).ToList();
            return PartialView( dsSP);
        }

        //Home/Chitiet_SP_KH/?masp=@sp.MASP

        public ActionResult Chitiet_SP_KH(string masp)
        {
            SANPHAM sp = data.SANPHAMs.FirstOrDefault(item => item.MASP == masp);

            List<SANPHAM> dssp = data.SANPHAMs.Where(item => item.MADM == sp.MADM).ToList();
            ViewBag.dsDM = dssp;

            List<DANHGIA> ds_cmt=data.DANHGIAs.Where(t=>t.MASP==masp).ToList();
            ViewBag.cmt=ds_cmt;

            var ratings = data.DANHGIAs.Where(d => d.MASP == masp);
            double avgRating = (double)(ratings.Any() ? ratings.Average(d => d.SOSAO) : 0);

            ViewBag.SaoTB = Math.Round(avgRating, 1);

            return View(sp);
        }

        public ActionResult timkiem()
        {
            ViewBag.thuonghieu = data.THUONGHIEUx.ToList();
            return View();
        }
        [HttpPost]
        public ActionResult XLTk(string txtTuKhoa, FormCollection c)
        {
            string th = c["ds_thuonghieu"];
            double gia1 = double.Parse(c["Gia1"].ToString());
            double gia2 = double.Parse(c["Gia2"].ToString());

            List<SANPHAM> dsSP = data.SANPHAMs.Where(item => item.TENSP.Contains(txtTuKhoa)&&item.GIA>=gia1&&item.GIA<=gia2&&item.MATH==th).ToList();
            return View("Index", dsSP);
        }

        //đang tới chỗ xử lý giá thấp giá cao(tìm kiếm)

        public ActionResult LichSuMuaHang(string matk)
        {
            List<DONHANG> ds_dh = data.DONHANGs.Where(t => t.KHACHHANG.MATK == matk).ToList();

            List<CHITIET_DONHANG> ds_chitietdonhang=data.CHITIET_DONHANG.ToList();
            ViewBag.ds_chitietdonhang = ds_chitietdonhang;

            return View(ds_dh);
        }


        //======================================== ADMIN ==============================================================
        public ActionResult Index_1()
        {
            ViewBag.sl_sp = data.SANPHAMs.Count();
            ViewBag.sl_dh=data.DONHANGs.Count();
            ViewBag.doanhthu = data.CHITIET_DONHANG.Sum(t => t.THANHTIEN);

            return View();
        }

        public ActionResult Top5_banchay()
        { 
            List<SP_BANCHAY> sp_banchay = (from ct in data.CHITIET_DONHANG
                              join dh in data.DONHANGs on ct.MADH equals dh.MADH
                              join tt in data.TRANGTHAI_DONHANG on dh.MATT_DON equals tt.MATT_DON
                              join sp in data.SANPHAMs on ct.MASP equals sp.MASP
                              where tt.TENTT_DON == "ĐÃ GIAO HÀNG"
                              group ct by new { sp.MASP, sp.TENSP } into g
                              orderby g.Sum(x => x.SOLUONG) descending
                              select new SP_BANCHAY
                              {
                                  Masp = g.Key.MASP,
                                  Tensp = g.Key.TENSP,
                                  TongSoLuongBan = (int)g.Sum(x => x.SOLUONG)
                              }).Take(5).ToList();
            
            return PartialView(sp_banchay);
        }
        
        public ActionResult SANPHAM()
        {
            List<SANPHAM> ds_sanpham = data.SANPHAMs.ToList();

            return View(ds_sanpham);
        }

        //Home/Details_SP/?masp=@sp.MASP

        public ActionResult Details_SP(string masp)
        {
            SANPHAM sp = data.SANPHAMs.FirstOrDefault(t=>t.MASP==masp);

            return View(sp);
        }

        //Home/Edit_SP

        public ActionResult Edit_SP(string masp)
        {
            SANPHAM sp = data.SANPHAMs.SingleOrDefault(t => t.MASP == masp);

            if(sp == null)
            {
                Response.StatusCode = 404;
                return null;
            }    
            ViewBag.MADM = new SelectList(data.DANHMUCs.ToList().OrderBy(n=>n.TENDM), "MADM", "TENDM",sp.MADM);
            ViewBag.MATH = new SelectList(data.THUONGHIEUx.ToList().OrderBy(n => n.TENTH), "MATH", "TENTH",sp.MATH);
            ViewBag.MATT = new SelectList(data.TRANGTHAIs.ToList().OrderBy(n => n.TENTT), "MATT", "TENTT",sp.MATT);

            return View(sp);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit_SP(SANPHAM sp, HttpPostedFileBase fileUpload, IEnumerable<HttpPostedFileBase> file_dshinh)
        {
            ViewBag.MADM = new SelectList(data.DANHMUCs.ToList().OrderBy(n => n.TENDM), "MADM", "TENDM");
            ViewBag.MATH = new SelectList(data.THUONGHIEUx.ToList().OrderBy(n => n.TENTH), "MATH", "TENTH");
            ViewBag.MATT = new SelectList(data.TRANGTHAIs.ToList().OrderBy(n => n.TENTT), "MATT", "TENTT");


            if (ModelState.IsValid)
            {
                var spCu = data.SANPHAMs.SingleOrDefault(s => s.MASP == sp.MASP);
                if (spCu == null)
                {
                    return HttpNotFound();
                }

                if (fileUpload != null && fileUpload.ContentLength > 0)
                {
                    var filename = Path.GetFileName(fileUpload.FileName);
                    var path = Path.Combine(Server.MapPath("~/Hinhsanpham"), filename);

                    if (System.IO.File.Exists(path))
                        ViewBag.thongbao = "Hình ảnh đã tồn tại! ";
                    else
                    {
                        fileUpload.SaveAs(path);
                    }

                    spCu.HINHDAIDIEN = filename;
                }

                if (file_dshinh != null && file_dshinh.Any(f => f != null && f.ContentLength > 0))
                {
                    ViewBag.thongbao = "Tui ở đây ";
                    List<string> listhinh = new List<string>();
                    foreach (var file in file_dshinh)
                    {
                        var tenFile = Path.GetFileName(file.FileName);
                        var path_hinh = Path.Combine(Server.MapPath("~/Hinhsanpham"), tenFile);
                        file.SaveAs(path_hinh);
                        listhinh.Add(tenFile);
                    }
                    spCu.DSHINH = string.Join(",", listhinh); // Ghi đè danh sách cũ
                }

                spCu.TENSP = sp.TENSP;
                spCu.GIA = sp.GIA;
                spCu.MOTA = sp.MOTA;
                spCu.MADM = sp.MADM;
                spCu.MATH = sp.MATH;
                spCu.MATT = sp.MATT;

                data.SaveChanges();

            }    

            return RedirectToAction("SANPHAM");
        }
        
        public ActionResult Create()
        {
            ViewBag.MaDM = new SelectList(data.DANHMUCs.ToList().OrderBy(t => t.TENDM), "MADM", "TENDM");
            ViewBag.MATH = new SelectList(data.THUONGHIEUx.ToList().OrderBy(t => t.TENTH), "MATH", "TENTH");
            ViewBag.MATT = new SelectList(data.TRANGTHAIs.ToList().OrderBy(t => t.TENTT), "MATT", "TENTT");

            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(SANPHAM sp, HttpPostedFileBase fileUpload, IEnumerable<HttpPostedFileBase> file_dshinh)
        {
            ViewBag.MaDM = new SelectList(data.DANHMUCs.ToList().OrderBy(t => t.TENDM), "MADM", "TENDM");
            ViewBag.MATH = new SelectList(data.THUONGHIEUx.ToList().OrderBy(t => t.TENTH), "MATH", "TENTH");
            ViewBag.MATT = new SelectList(data.TRANGTHAIs.ToList().OrderBy(t => t.TENTT), "MATT", "TENTT");

            if(fileUpload==null)
            {
                ViewBag.thongbao = "Vui lòng chọn ảnh đại diện!";
                return View();
            }

            if (file_dshinh == null || !file_dshinh.Any(f => f != null && f.ContentLength > 0))
            {
                ViewBag.thongbao = "Vui lòng chọn ít nhất 1 ảnh chi tiết!";
                return View();
            }

            if (ModelState.IsValid)
            {
                var filename=Path.GetFileName(fileUpload.FileName);

                var path=Path.Combine(Server.MapPath("~/Content/images"), filename);

                if(System.IO.File.Exists(path))
                {
                    ViewBag.thongbao = "Hình ảnh đã tồn tại!";
                }
                else
                {
                    fileUpload.SaveAs(path);
                }

                sp.HINHDAIDIEN = filename;

                List<string>listhinh=new List<string>();
                foreach(var file in file_dshinh)
                {
                    if(file!=null &&file.ContentLength>0)
                    {
                        var tenFile = Path.GetFileName(file.FileName);

                        var path_hinh = Path.Combine(Server.MapPath("~/Content/images"), tenFile);

                        if (System.IO.File.Exists(path_hinh))
                        {
                            ViewBag.thongbao = "Hình ảnh chi tiết này đã tồn tại!";
                        }
                        else
                        {
                            file.SaveAs(path_hinh);
                        }
                        listhinh.Add(tenFile);
                    }
                }

                sp.DSHINH = string.Join(",", listhinh);
                try
                {
                    data.SANPHAMs.Add(sp);
                    data.SaveChanges();
                }

                catch (System.Data.SqlClient.SqlException ex)
                {
                    Console.WriteLine("Lỗi SQL: " + ex.Message);
                    ViewBag.thongbao = "Có lỗi khi lưu vào CSDL!";
                }
                catch (Exception ex)
                {
                    ViewBag.thongbao = "Lỗi khác: " + ex.Message;
                }
            }    
            return RedirectToAction("SANPHAM");
        }

        public ActionResult Delete(string masp)
        {
            SANPHAM sp = data.SANPHAMs.SingleOrDefault(t => t.MASP == masp);

            if (sp == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            ViewBag.MADM = new SelectList(data.DANHMUCs.ToList().OrderBy(n => n.TENDM), "MADM", "TENDM", sp.MADM);
            ViewBag.MATH = new SelectList(data.THUONGHIEUx.ToList().OrderBy(n => n.TENTH), "MATH", "TENTH", sp.MATH);
            ViewBag.MATT = new SelectList(data.TRANGTHAIs.ToList().OrderBy(n => n.TENTT), "MATT", "TENTT", sp.MATT);

            return View(sp);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult Delete(string masp,bool? xoaHinh)
        {
            SANPHAM sp = data.SANPHAMs.SingleOrDefault(t => t.MASP == masp);

            if (sp == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            if (xoaHinh == true)
            {
                try
                {
                    // Xóa ảnh đại diện nếu có
                    if (!string.IsNullOrEmpty(sp.HINHDAIDIEN))
                    {
                        var pathAnh = Server.MapPath("~/Content/images/" + sp.HINHDAIDIEN);
                        if (System.IO.File.Exists(pathAnh))
                            System.IO.File.Delete(pathAnh);
                    }

                    // Xóa danh sách ảnh chi tiết nếu có
                    if (!string.IsNullOrEmpty(sp.DSHINH))
                    {
                        foreach (var tenHinh in sp.DSHINH.Split(','))
                        {
                            var pathChiTiet = Server.MapPath("~/Content/images/" + tenHinh.Trim());
                            if (System.IO.File.Exists(pathChiTiet))
                                System.IO.File.Delete(pathChiTiet);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Loi = "Không thể xóa hình: " + ex.Message;
                }
            }

            data.SANPHAMs.Remove(sp);
            data.SaveChanges();


            return RedirectToAction("SANPHAM");
        }

        public ActionResult ThongKeDoanhThu()
        {
            var ds_doanhthu = data.DONHANGs.Where(dh => dh.NGAYDAT.HasValue && dh.NGAYDAT.Value.Year == 2024).GroupBy(dh => dh.NGAYDAT.Value.Month).OrderBy(g => g.Key)
                        .Select(g => new DoanhThu
                        {
                            Ngay = g.Key,
                            tongDoanhThu = (decimal)g.Sum(x => x.TONGTIEN)
                        }).ToList();


            return View(ds_doanhthu);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        // ----------------------------- ĐƠN HÀNG ------------------------------------
        public ActionResult ShowDonHang()
        {
            List<DONHANG> ds_donhang=data.DONHANGs.ToList();

            return View(ds_donhang);
        }
        //Home/ChiTietDonHang/?madh=@dh.MADH

        public ActionResult ChiTietDonHang(string madh)
        {
            List<CHITIET_DONHANG> ds_ctdonhang = data.CHITIET_DONHANG.Where(t=>t.MADH==madh).ToList();
            DONHANG donhang = data.DONHANGs.FirstOrDefault(t => t.MADH == madh);
            ViewBag.donhang = donhang;

            List<TRANGTHAI_DONHANG> ds_ttdh = data.TRANGTHAI_DONHANG.ToList();

            ViewBag.ds_ttdh = ds_ttdh;

            List<PT_THANHTOAN> ds_pt = data.PT_THANHTOAN.ToList();

            ViewBag.ds_pt = ds_pt;
            return View(ds_ctdonhang);
        }

        
        //Home/CapNhatDonHang/?madh=@dh.MADH
        [HttpPost]
        public ActionResult CapNhat_DonHang( FormCollection fc)
        {
            string madh = fc["MADH"];
            string sdt = fc["sdt"];
            string diachi = fc["diachigiao"];
            string matt_don = fc["matt"];
            string mapt = fc["mapt"];

            DONHANG dh=data.DONHANGs.SingleOrDefault(d=>d.MADH == madh);

            if(dh==null)
                return HttpNotFound();

            // Cập nhật thông tin đơn
            dh.DIACHIGIAO = diachi;
            dh.MATT_DON = matt_don;
            dh.MAPT = mapt;

            if(matt_don.Trim()== "TTDH005")
            {
                if(dh.NGAYGIAO==null)
                {
                    dh.NGAYGIAO = DateTime.Now;
                }    
            }    

            // Cập nhật khách hàng
            KHACHHANG kh = data.KHACHHANGs.FirstOrDefault(k => k.MAKH == dh.MAKH);
            if(kh!=null)
            {
                kh.SDT = sdt;
            }

            // Cập nhật chi tiết đơn hàng
            List<CHITIET_DONHANG> ct_donhang = data.CHITIET_DONHANG.Where(t => t.MADH == madh).ToList();

            foreach(CHITIET_DONHANG ct in ct_donhang)
            {
                string key = "soluong_" + ct.MASP;
                int newSL = int.Parse(fc[key]);

                ct.SOLUONG=newSL;
                
            }   
            
            data.SaveChanges();


            return RedirectToAction("ShowDonHang");
        }
        //==================================GIO HANG======================================================================
        // Lấy giỏ hàng từ Session
        public List<GioHangItem> LayGioHang()
        {
            List<GioHangItem> gioHang = Session["GioHang"] as List<GioHangItem>;
            if (gioHang == null)
            {
                gioHang = new List<GioHangItem>();
                Session["GioHang"] = gioHang;
            }
            return gioHang;
        }

        // Tính tổng số lượng sản phẩm trong giỏ
        private int TongSoLuong(List<string> maspChon)
        {
            List<GioHangItem> gioHang = LayGioHang();
            var spDaChon = gioHang.Where(g => maspChon.Contains(g.MASP)).ToList();
            return spDaChon.Sum(item => item.SOLUONG);
        }

        // Tính tổng tiền
        private int TongTien(List<string> maspChon)
        {
            List<GioHangItem> gioHang = LayGioHang();
            var spDaChon = gioHang.Where(g => maspChon.Contains(g.MASP)).ToList();

            return spDaChon.Sum(item => item.THANHTIEN);
        }

        // Home/ThemGioHang?masp=SP001
        public ActionResult ThemGioHang(string masp)
        {
            // Kiểm tra đã đăng nhập chưa
            TAIKHOAN tk = Session["TAIKHOAN"] as TAIKHOAN;
            if (tk == null)
            {
                return RedirectToAction("DangNhap", "Account");
            }

            SANPHAM sp = data.SANPHAMs.FirstOrDefault(s => s.MASP == masp);
            if (sp == null)
            {
                return HttpNotFound();
            }

            List<GioHangItem> gioHang = LayGioHang();
    
            // Kiểm tra sản phẩm đã có trong giỏ chưa
            GioHangItem item = gioHang.FirstOrDefault(g => g.MASP == masp);
    
            if (item == null)
            {
                // Thêm mới
                item = new GioHangItem
                {
                    MASP = sp.MASP,
                    TENSP = sp.TENSP,
                    HINHDAIDIEN = sp.HINHDAIDIEN,
                    GIA = (int)sp.GIA,
                    SOLUONG = 1
                };
                gioHang.Add(item);
            }
            else
            {
                // Tăng số lượng
                item.SOLUONG++;
            }

            Session["GioHang"] = gioHang;
            return RedirectToAction("XemGioHang");
        }

        // Home/XemGioHang
        public ActionResult XemGioHang()
        {
            List<GioHangItem> gioHang = LayGioHang();
            ViewBag.TongSoLuong = gioHang.Sum(x=>x.SOLUONG);
            ViewBag.TongTien = gioHang.Sum(x => x.THANHTIEN);
            return View(gioHang);
        }

        // Home/CapNhatGioHang
        [HttpPost]
        public ActionResult CapNhatGioHang(string masp, int soluong)
        {
            List<GioHangItem> gioHang = LayGioHang();
            GioHangItem item = gioHang.FirstOrDefault(g => g.MASP == masp);
    
            if (item != null)
            {
                if (soluong > 0)
                {
                    item.SOLUONG = soluong;
                }
                else
                {
                    gioHang.Remove(item);
                }
            }
    
            Session["GioHang"] = gioHang;
            return RedirectToAction("XemGioHang");
        }

        // Home/XoaKhoiGioHang?masp=SP001
        public ActionResult XoaKhoiGioHang(string masp)
        {
            List<GioHangItem> gioHang = LayGioHang();
            GioHangItem item = gioHang.FirstOrDefault(g => g.MASP == masp);
    
            if (item != null)
            {
                gioHang.Remove(item);
            }
    
            Session["GioHang"] = gioHang;
            return RedirectToAction("XemGioHang");
        }

        // Home/XoaTatCaGioHang
        public ActionResult XoaTatCaGioHang()
        {
            Session["GioHang"] = null;
            return RedirectToAction("XemGioHang");
        }

        // Home/ThanhToan
        public ActionResult ThanhToan(List<string> maspChon)
        {
            // Kiểm tra đã đăng nhập chưa
            TAIKHOAN tk = Session["TAIKHOAN"] as TAIKHOAN;
            if (tk == null)
            {
                return RedirectToAction("DangNhap", "Account");
            }

            List<GioHangItem> gioHang = LayGioHang();
            if (gioHang == null || gioHang.Count == 0)
            {
                return RedirectToAction("XemGioHang");
            }
            var spDaChon = gioHang.Where(g => maspChon.Contains(g.MASP)).ToList();

            ViewBag.TongTien = TongTien(maspChon);
            ViewBag.PhiShip = 30000; // Phí ship cố định
            ViewBag.TongThanhToan = TongTien(maspChon) + 30000;
    
            // Lấy danh sách phương thức thanh toán
            ViewBag.DSPT = data.PT_THANHTOAN.ToList();
    
            return View(spDaChon);
        }

        // Home/XuLyThanhToan
        [HttpPost]
        public ActionResult XuLyThanhToan(List<string> maspChon,string diachigiao, string mapt)
        {
            
            TAIKHOAN tk = Session["TAIKHOAN"] as TAIKHOAN;
            if (tk == null)
            {
                return RedirectToAction("DangNhap", "Account");
            }

            // Lấy thông tin khách hàng
            KHACHHANG kh = data.KHACHHANGs.FirstOrDefault(k => k.MATK == tk.MATK);
            if (kh == null)
            {
                ViewBag.ThongBao = "Không tìm thấy thông tin khách hàng!";
                return View("ThanhToan");
            }

            List<GioHangItem> gioHang = LayGioHang();
            if (gioHang == null || gioHang.Count == 0)
            {
                return RedirectToAction("XemGioHang");
            }

            var spDaChon = gioHang.Where(g => maspChon.Contains(g.MASP)).ToList();
            if (string.IsNullOrEmpty(mapt))
            {
                ViewBag.ThongBao = "Bạn chưa chọn phương thức thanh toán!";
                Console.Write("Bạn chưa chọn phương thức thanh toán!");
                return View("ThanhToan", spDaChon);
            }
            // Tạo mã đơn hàng tự động
            string last = data.DONHANGs.OrderByDescending(d => d.MADH).Select(d => d.MADH).FirstOrDefault();

            int number = 1;
            if (!string.IsNullOrEmpty(last))
            {
                number = int.Parse(last.Substring(2)) + 1;
            }
            string maDHMoi = "DH" + number.ToString("D3");

            // Tạo đơn hàng
            DONHANG donHang = new DONHANG
            {
                MADH = maDHMoi,
                MAKH = kh.MAKH,
                NGAYDAT = DateTime.Now,
                TONGTIEN = TongTien(maspChon),
                MATT_DON = "TTDH001", // Chờ xác nhận
                MAPT = mapt,
                DIACHIGIAO = string.IsNullOrEmpty(diachigiao) ? kh.DIACHI : diachigiao,
                PHISHIP = 30000
            };

            data.DONHANGs.Add(donHang);

            // Tạo chi tiết đơn hàng
            string lastCT = data.CHITIET_DONHANG
                       .OrderByDescending(ct => ct.MACT_DON)
                       .Select(ct => ct.MACT_DON)
                       .FirstOrDefault();

            int next = 1;
            if (!string.IsNullOrEmpty(lastCT))
            {
                next = int.Parse(lastCT.Substring(4)) + 1;
            }
            int stt = 1;
            foreach (var item in spDaChon)
            {
               
                string maCTMoi = "CTDH" + next.ToString("D3");

                CHITIET_DONHANG chiTiet = new CHITIET_DONHANG
                {
                    MACT_DON = maCTMoi,
                    MADH = maDHMoi,
                    MASP = item.MASP,
                    SOLUONG = item.SOLUONG,
                    GIA = item.GIA,
                    GIAMGIA = 0
                };
        
                data.CHITIET_DONHANG.Add(chiTiet);
                stt++;
                next++;
            }

            // Lưu vào database
            try
            {
                
                data.SaveChanges(); 
                // Xóa giỏ hàng
                //Session["GioHang"] = null;
                List<GioHangItem> gioHangSession = Session["GioHang"] as List<GioHangItem>;
                gioHangSession = gioHangSession.Where(g => !maspChon.Contains(g.MASP)).ToList();
                Session["GioHang"] = gioHangSession;
                ViewBag.ThongBao = "Đặt hàng thành công! Mã đơn hàng: " + maDHMoi;
                ViewBag.MaDH = maDHMoi;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ThongBao = "Có lỗi xảy ra: " + ex.Message;
                ViewBag.DSPT = data.PT_THANHTOAN.ToList();
                ViewBag.TongTien = TongTien(maspChon);
                ViewBag.PhiShip = 30000;
                ViewBag.TongThanhToan = ViewBag.TongTien + ViewBag.PhiShip;
                return View("ThanhToan", spDaChon);
            }
        }
    }
}