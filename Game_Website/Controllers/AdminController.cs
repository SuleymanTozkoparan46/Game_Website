using Game_Website.Models;
using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Game_Website.Controllers
{
    public class AdminController : Controller
    {
        private readonly Context db = new Context();

        // 🔹 Sadece admin erişebilir
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["Rol"] == null || Session["Rol"].ToString() != "admin")
            {
                filterContext.Result = RedirectToAction("Login", "Account");
                return;
            }

            base.OnActionExecuting(filterContext);
        }

        // 🔹 Admin panel ana sayfası
        public ActionResult Index()
        {
            var oyunlar = db.Oyunlar.ToList();
            return View(oyunlar);
        }

        // 🔹 Oyun ekleme formu (GET)
        [HttpGet]
        public ActionResult OyunEkle()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Kullanicilar()
        {
            var kullanicilar = db.Kullanicilar.ToList();
            return View(kullanicilar); 
        }

        // KullaniciEkle sayfası (GET)
        [HttpGet]
        public ActionResult KullaniciEkle()
        {
            return View(); 
        }

        // KullaniciEkle işlemi (POST)
        [HttpPost]
 
        public ActionResult KullaniciEkle(string KullaniciAdi, string Email, string Sifre, string Rol)
        {
            // Basit sunucu tarafı doğrulama
            if (string.IsNullOrWhiteSpace(KullaniciAdi) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Sifre) ||
                string.IsNullOrWhiteSpace(Rol))
            {
                TempData["Error"] = "Lütfen tüm zorunlu alanları doldurun.";
                return RedirectToAction("KullaniciEkle");
            }

            // Email tekrar kontrolü
            var exists = db.Kullanicilar.Any(u => u.Email == Email);
            if (exists)
            {
                TempData["Error"] = "Bu e-posta zaten kayıtlı.";
                return RedirectToAction("KullaniciEkle");
            }

            //// Şifreyi hashleyerek sakla (tercih edilir)
            //string hashedPassword;
            //try
            //{
            //    hashedPassword = Crypto.HashPassword(Sifre); // System.Web.Helpers kullanır
            //}
            //catch
            //{
            //    // Eğer Crypto yoksa doğrudan saklama (güvenli değil) — fakat tavsiye: Crypto kullan
            //    hashedPassword = Sifre;
            //}

            var yeniKullanici = new Kullanici
            {
                KullaniciAdi = KullaniciAdi,
                Email = Email,
                Sifre = Sifre,
                Rol = Rol
            };

            db.Kullanicilar.Add(yeniKullanici);
            db.SaveChanges();

            TempData["Success"] = "Kullanıcı başarıyla eklendi.";
            return RedirectToAction("Kullanicilar");
        }
        [HttpGet]
        public ActionResult KullaniciDuzenle(int id)
        {
            var kullanici = db.Kullanicilar.Find(id);
            if (kullanici == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("Kullanicilar");
            }
            return View(kullanici);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KullaniciDuzenle(Kullanici model)
        {
            var kullanici = db.Kullanicilar.Find(model.KullaniciID);
            if (kullanici == null)
            {
                TempData["Error"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("Kullanicilar");
            }

            // Güncelleme
            kullanici.KullaniciAdi = model.KullaniciAdi;
            kullanici.Email = model.Email;
            kullanici.Sifre = model.Sifre;
            kullanici.Rol = model.Rol;

            db.SaveChanges();
            TempData["Success"] = "Kullanıcı başarıyla güncellendi!";
            return RedirectToAction("Kullanicilar");
        }

        // (Opsiyonel) KullaniciSil metodu
        [HttpPost]
        public ActionResult KullaniciSil(int id)
        {
            var kullanici = db.Kullanicilar.Find(id);
            // Kullanıcı bulunamazsa
            if (kullanici == null)
            {
                ViewBag.ErrorMessage = "Kullanıcı bulunamadı.";
                ViewBag.Details = $"ID: {id} ile eşleşen kullanıcı yok.";
                return View("Error"); // Views/Shared/Error.cshtml veya Views/Admin/Error.cshtml
            }


            db.Kullanicilar.Remove(kullanici);
            db.SaveChanges();

            return new HttpStatusCodeResult(200);
        }


        public ActionResult Oyunlar()
        {
            var oyunlar = db.Oyunlar.ToList();
            return View(oyunlar);
        }


        // 🔹 Oyun ekleme işlemi (POST)
        [HttpPost]
        public ActionResult OyunEkle(string OyunAdi, string[] Kategoriler, string Aciklama, string TrailerLink,
                                      HttpPostedFileBase Resim, string ResimTip,
                                      string LinkURL, string LinkTip)
        {

            string kategoriString = (Kategoriler != null && Kategoriler.Any()) ? string.Join(",", Kategoriler) : "";

            var yeniOyun = new Oyun
            {
                OyunAdi = OyunAdi,
                Kategori = kategoriString,
                Aciklama = Aciklama,
                TrailerLink = TrailerLink
            };
            db.Oyunlar.Add(yeniOyun);
            db.SaveChanges();

            if (Resim != null && Resim.ContentLength > 0)
            {
                byte[] resimBytes;
                using (var reader = new BinaryReader(Resim.InputStream))
                {
                    resimBytes = reader.ReadBytes(Resim.ContentLength);
                }

                var oyunResim = new OyunResims
                {
                    OyunID = yeniOyun.OyunID,
                    Resim = resimBytes,
                    Tip = string.IsNullOrEmpty(ResimTip) ? "Kapak" : ResimTip
                };

                db.OyunResimler.Add(oyunResim);
                db.SaveChanges();
            }

            if (!string.IsNullOrWhiteSpace(LinkURL))
            {
                var oyunLink = new OyunLinks
                {
                    OyunID = yeniOyun.OyunID,
                    URL = LinkURL,
                    Tip = string.IsNullOrWhiteSpace(LinkTip) ? "Website" : LinkTip
                };
                db.OyunLinks.Add(oyunLink);
                db.SaveChanges();
            }

            TempData["Basari"] = "Oyun başarıyla eklendi!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult OyunDuzenle(int id)
        {
            var oyun = db.Oyunlar.Find(id);
            if (oyun == null)
            {
                TempData["Error"] = "Oyun bulunamadı.";
                return RedirectToAction("Index");
            }

            // Kategori stringini array'e dönüştür
            string[] seciliKategoriler = oyun.Kategori?.Split(',') ?? new string[] { };

            // Görseller ve linkleri al
            var resim = db.OyunResimler.FirstOrDefault(r => r.OyunID == oyun.OyunID);
            var link = db.OyunLinks.FirstOrDefault(l => l.OyunID == oyun.OyunID);

            ViewBag.ResimTip = resim?.Tip ?? "Kapak";
            ViewBag.LinkTip = link?.Tip ?? "Website";
            ViewBag.LinkURL = link?.URL;
            ViewBag.SeciliKategoriler = seciliKategoriler;

            return View(oyun);
        }



        // 🔹 Oyun düzenleme işlemi (POST)
        [HttpPost]
        public ActionResult OyunDüzenle(int OyunID, string OyunAdi, string[] Kategoriler, string Aciklama, string TrailerLink,
                                        HttpPostedFileBase Resim, string ResimTip,
                                        string LinkURL, string LinkTip)
        {
            var oyun = db.Oyunlar.Find(OyunID);
            if (oyun == null)
            {
                TempData["Error"] = "Oyun bulunamadı.";
                return RedirectToAction("Index");
            }

            string kategoriString = (Kategoriler != null && Kategoriler.Any()) ? string.Join(",", Kategoriler) : "";

            oyun.OyunAdi = OyunAdi;
            oyun.Kategori = kategoriString;
            oyun.Aciklama = Aciklama;
            oyun.TrailerLink = TrailerLink;
            db.SaveChanges();

            // 🔸 Resim güncelle
            if (Resim != null && Resim.ContentLength > 0)
            {
                byte[] resimBytes;
                using (var reader = new BinaryReader(Resim.InputStream))
                {
                    resimBytes = reader.ReadBytes(Resim.ContentLength);
                }

                var mevcutResim = db.OyunResimler.FirstOrDefault(r => r.OyunID == oyun.OyunID);
                if (mevcutResim != null)
                {
                    mevcutResim.Resim = resimBytes;
                    mevcutResim.Tip = string.IsNullOrEmpty(ResimTip) ? "Kapak" : ResimTip;
                }
                else
                {
                    db.OyunResimler.Add(new OyunResims
                    {
                        OyunID = oyun.OyunID,
                        Resim = resimBytes,
                        Tip = ResimTip
                    });
                }
                db.SaveChanges();
            }

            // 🔸 Link güncelle
            var mevcutLink = db.OyunLinks.FirstOrDefault(l => l.OyunID == oyun.OyunID);
            if (!string.IsNullOrWhiteSpace(LinkURL))
            {
                if (mevcutLink != null)
                {
                    mevcutLink.URL = LinkURL;
                    mevcutLink.Tip = string.IsNullOrWhiteSpace(LinkTip) ? "Website" : LinkTip;
                }
                else
                {
                    db.OyunLinks.Add(new OyunLinks
                    {
                        OyunID = oyun.OyunID,
                        URL = LinkURL,
                        Tip = string.IsNullOrWhiteSpace(LinkTip) ? "Website" : LinkTip
                    });
                }
                db.SaveChanges();
            }

            TempData["Success"] = "Oyun başarıyla güncellendi!";
            return RedirectToAction("Index");
        }


        // 🔹 Oyun silme
        [HttpPost]
        public ActionResult OyunSil(int id)
        {
            var oyun = db.Oyunlar.Find(id);
            if (oyun == null)
                return HttpNotFound();

            var resimler = db.OyunResimler.Where(r => r.OyunID == id).ToList();
            db.OyunResimler.RemoveRange(resimler);

            var favoriler = db.FavoriOyunlar.Where(f => f.OyunID == id).ToList();
            db.FavoriOyunlar.RemoveRange(favoriler);

            var linkler = db.OyunLinks.Where(l => l.OyunID == id).ToList();
            db.OyunLinks.RemoveRange(linkler);

            db.Oyunlar.Remove(oyun);
            db.SaveChanges();

            return new HttpStatusCodeResult(200);
        }

        [HttpPost]
        public ActionResult YorumSil(int yorumID, int oyunID)
        {
            var yorum = db.Yorumlar.Find(yorumID);
            if (yorum != null)
            {
                db.Yorumlar.Remove(yorum);
                db.SaveChanges();
                TempData["Success"] = "Yorum başarıyla silindi.";
            }
            else
            {
                TempData["Error"] = "Yorum bulunamadı.";
            }

            // Silmeden sonra tekrar aynı oyun düzenleme sayfasına yönlendir
            return RedirectToAction("OyunDuzenle", new { id = oyunID });

        }


    }
}
