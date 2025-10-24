using Game_Website.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace Game_Website.Controllers
{
    public class GameController : Controller
    {
        private Context db = new Context();

        // GET: Game/Details/5
        public ActionResult Details(int? id)
        {
            try
            {
                if (id == null)
                {
                    ViewBag.ErrorMessage = "Geçersiz oyun ID’si.";
                    return View("~/Views/Shared/Error.cshtml");
                }
                var oyun = db.Oyunlar
                                 .Include(o => o.Resimler)
                                 .Include(o => o.IndirmeLinkleri)
                                 .Include(o => o.Yorumlar)
                                 .Include(o => o.Favoriler)
                                 .FirstOrDefault(o => o.OyunID == id);

                if (oyun == null)
                {
                    ViewBag.ErrorMessage = "Bu oyun bulunamadı.";
                    return View("~/Views/Shared/Error.cshtml");
                }

                return View(oyun);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Beklenmeyen bir hata oluştu.";
                ViewBag.Details = ex.Message;
                return View("~/Views/Shared/Error.cshtml");
            }
        }



        [HttpPost]
        public ActionResult AddComment(int OyunID, string Icerik)
        {
            // 1️⃣ Kullanıcı giriş yapmamışsa
            if (Session["KullaniciID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 2️⃣ Boş yorum kontrolü
            if (string.IsNullOrWhiteSpace(Icerik))
            {
                TempData["Error"] = "Yorum boş olamaz.";
                return RedirectToAction("Details", new { id = OyunID });
            }

            // 3️⃣ Oturumdan kullanıcıyı al
            int kullaniciId = Convert.ToInt32(Session["KullaniciID"]);
            var kullanici = db.Kullanicilar.FirstOrDefault(k => k.KullaniciID == kullaniciId);

            if (kullanici == null)
            {
                // Güvenlik kontrolü: kullanıcı veritabanında bulunamadıysa
                return RedirectToAction("Login", "Account");
            }

            // 4️⃣ Günlük yorum limiti kontrolü (max 5)
            DateTime bugunBaslangic = DateTime.Today;
            DateTime bugunBitis = DateTime.Today.AddDays(1);

            int gunlukYorumSayisi = db.Yorumlar
                .Count(y => y.KullaniciID == kullaniciId
                            && y.OyunID == OyunID
                            && y.Tarih >= bugunBaslangic
                            && y.Tarih < bugunBitis);

            if (gunlukYorumSayisi >= 5)
            {
                TempData["Error"] = "Bugün bu oyun için maksimum 5 yorum hakkınız doldu.";
                return RedirectToAction("Details", new { id = OyunID });
            }

            // 5️⃣ Yorum oluştur ve kaydet
            var yorum = new Yorum
            {
                OyunID = OyunID,
                KullaniciID = kullanici.KullaniciID,
                Icerik = Icerik,
                Tarih = DateTime.Now
            };

            db.Yorumlar.Add(yorum);
            db.SaveChanges();

            // 6️⃣ Yorum sonrası oyunun detayına dön
            return RedirectToAction("Details", new { id = OyunID });
        }




        [HttpPost]
        public ActionResult ToggleFavorite(int oyunId)
        {
            if (Session["KullaniciID"] == null)
            {
                return Json(new { success = false, message = "Giriş yapmalısınız.", redirect = Url.Action("Login", "Account") });
            }

            int kullaniciId = (int)Session["KullaniciID"];

            var favori = db.FavoriOyunlar.FirstOrDefault(f => f.KullaniciID == kullaniciId && f.OyunID == oyunId);

            if (favori != null)
            {
                // Favoriden kaldır
                db.FavoriOyunlar.Remove(favori);
                db.SaveChanges();
                return Json(new { success = true, isFavorite = false });
            }
            else
            {
                // Favoriye ekle
                var yeniFavori = new FavoriOyuns
                {
                    KullaniciID = kullaniciId,
                    OyunID = oyunId
                };
                db.FavoriOyunlar.Add(yeniFavori);
                db.SaveChanges();
                return Json(new { success = true, isFavorite = true });
            }
        }




    }

}
