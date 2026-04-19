using Microsoft.AspNetCore.Mvc;
using DatabaseFirstOdev.Models; // Modellerimizin yerini söylüyoruz
using System.Linq;

namespace DatabaseFirstOdev.Controllers
{
    public class SektorController : Controller
    {
        // 1. Boş kutumuzu (veritabanı nesnemizi) tanımlıyoruz
        OdevContext context;

        // 2. Yapıcı Metot (Bağlantı Program.cs'den hazır olarak bu kutuya geliyor)
        public SektorController(OdevContext _context)
        {
            context = _context;
        }

        // 3. Verileri listeleme metodu
        public IActionResult Listele()
        {
            // Sektor tablosundaki her şeyi listeye çevirip View'a (sayfaya) gönderiyoruz
            var degerler = context.Sektors.ToList();
            return View(degerler);
        }
    }
}