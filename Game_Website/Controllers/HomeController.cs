using Game_Website.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace Game_Website.Controllers
{
    public class HomeController : Controller
    {
        private Context db = new Context();

        public ActionResult Index(int page = 1)
        {
            int pageSize = 20; // Sayfa başına oyun sayısı

            if (page < 1)
                page = 1;

            var oyunlar = db.Oyunlar
                            .Include(o => o.Resimler) // Resimleri dahil et
                            .OrderBy(o => o.OyunID)
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)db.Oyunlar.Count() / pageSize);

            return View(oyunlar);
        }


        public ActionResult Oyun_Turleri(string kategori = null, int page = 1)
        {
            int pageSize = 12;

            var oyunlarQuery = db.Oyunlar.AsQueryable();

            if (!string.IsNullOrEmpty(kategori))
            {
                string kategoriLower = kategori.ToLower();
                oyunlarQuery = oyunlarQuery.Where(o => o.Kategori.ToLower().Contains(kategoriLower));
            }

            int totalGames = oyunlarQuery.Count();
            ViewBag.TotalPages = (int)Math.Ceiling(totalGames / (double)pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.SelectedKategori = kategori;

            var oyunList = oyunlarQuery
                            .OrderBy(o => o.OyunID)
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

            return View("Oyun_Turleri", oyunList);
        }





        public ActionResult Favoriler()
        {
            // Session'dan kullanıcı ID'sini al
            if (Session["KullaniciID"] == null)
            {
                // Kullanıcı giriş yapmamışsa login sayfasına yönlendir
                TempData["Uyari"] = "Giriş yapmalısınız.";
                return RedirectToAction("Login", "Account");
            }

            int kullaniciId = (int)Session["KullaniciID"];
            // Kullanıcının favori oyunlarının ID'lerini al
            var favoriOyunIdler = db.FavoriOyunlar
                                     .Where(f => f.KullaniciID == kullaniciId)
                                     .Select(f => f.OyunID)
                                     .ToList();

            // Bu ID’lere ait oyunların tüm detaylarını Oyunlar tablosundan getir
            var favoriOyunlar = db.Oyunlar
                                   .Where(o => favoriOyunIdler.Contains(o.OyunID))
                                   .ToList();

            return View(favoriOyunlar);
        }
        public ActionResult Search(string searchKeyword, int page = 1)
        {
            int pageSize = 1000;

            var oyunlarQuery = db.Oyunlar.AsQueryable();

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                oyunlarQuery = oyunlarQuery.Where(o => o.OyunAdi.Contains(searchKeyword));
            }

            int totalGames = oyunlarQuery.Count();
            ViewBag.TotalPages = (int)Math.Ceiling(totalGames / (double)pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.SearchKeyword = searchKeyword;
            ViewBag.CheckFavorites = false;

            var oyunList = oyunlarQuery
                            .OrderBy(o => o.OyunID)
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

            return PartialView("_OyunListPartial", oyunList);
        }
        public ActionResult Profil()
        {
            return View();
     
        }
    
    
    
    }



}