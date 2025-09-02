using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using BlogApplication.Context;
using BlogApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;

namespace BlogApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly BlogDbContext _context;

        public HomeController(BlogDbContext context,ILogger<HomeController> logger)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var posts = _context.Posts
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.PublishedDate)
                .ToList();
            // Veritabanýndaki yayýnlanmýþ postlarý alýr ve PublishedDate'e göre azalan sýrada sýralar.
            return View(posts);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(string name, string email, string phone, string message)
        {
            try {
                SendEmail(name, email, phone, message);
                ViewBag.Message = "Mesajýnýz baþarýyla gönderildi.";
                
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Mesajýnýz gönderilirken bir hata oluþtu.Lütfen daha sonra tekrar deneyin.";
            }
            return View();
        }

        public void SendEmail(string name,string email, string phone, string message)
        {
            var mail = new MailMessage();
            mail.From = new MailAddress("hanataru35@gmail.com");
            mail.To.Add("hanataru35@gmail.com");
            mail.Subject = "Yeni Ýletiþim Formu Mesajý";
            mail.Body = $"Ýsim: {name}\nEmail: {email}\nTelefon : {phone}\nMesaj: {message}";

            var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential("hanataru35@gmail.com", "frlv ixyk elgf fcpv"),
                EnableSsl = true
            };
            smtp.Send(mail);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
