using Game_Website.Models;
using System.Linq;
using System.Web.Mvc;

namespace Game_Website.Controllers
{
    public class AccountController : Controller
    {
        private Context db = new Context();

        // GET: Account/Login

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string sifre)
        {
            var kullanici = db.Kullanicilar
                              .FirstOrDefault(u => u.Email == email && u.Sifre == sifre);

            if (kullanici != null)
            {
                Session["KullaniciID"] = kullanici.KullaniciID;
                Session["KullaniciAdi"] = kullanici.KullaniciAdi;
                Session["Rol"] = kullanici.Rol;

                // Eğer kullanıcı admin ise admin paneline yönlendir
                if (kullanici.Rol == "admin")
                {
                    return RedirectToAction("Index", "Admin");
                }

                // Diğer kullanıcılar için normal ana sayfaya yönlendir
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "Email veya şifre yanlış!";
            return View();
        }


        // GET: Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        // GET: Account/Register
        public ActionResult Register()
        {
            return View();  
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(string kullaniciAdi, string email, string sifre)
        {
            if (db.Kullanicilar.Any(u => u.Email == email))
            {
                ViewBag.Hata = "Bu email zaten kayıtlı!";
                return View();
            }

            var yeniKullanici = new Kullanici
            {
                KullaniciAdi = kullaniciAdi,
                Email = email,
                Sifre = sifre,
                Rol = "Kullanici"
            };

            db.Kullanicilar.Add(yeniKullanici);
            db.SaveChanges();

            Session["KullaniciID"] = yeniKullanici.KullaniciID;
            Session["KullaniciAdi"] = yeniKullanici.KullaniciAdi;
            Session["Rol"] = yeniKullanici.Rol;

            return RedirectToAction("Index", "Home");
        }



    }
}
