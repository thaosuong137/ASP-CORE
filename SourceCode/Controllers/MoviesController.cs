using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241023887_DangThiThaoSuong.Data;
using _31241023887_DangThiThaoSuong.Models;
using _31241023887_DangThiThaoSuong.Extension;
using System.Text;

namespace _31241023887_DangThiThaoSuong.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

            public MoviesController(
                 ApplicationDbContext context,
                 IWebHostEnvironment env,
                    IConfiguration config)
                {
                   _context = context;
                 _env = env;
                  _config = config;
            }
        private async Task<string> SaveImageAsync(IFormFile file)
{
    if (file == null || file.Length == 0)
        return null;

    var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

    if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext))
        return null;

    var folder = Path.Combine(_env.WebRootPath, "images");

    Directory.CreateDirectory(folder);

    var fileName = Guid.NewGuid().ToString("N") + ext;

    using var stream = System.IO.File.Create(
        Path.Combine(folder, fileName));

    await file.CopyToAsync(stream);

    return "/images/" + fileName;
}

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movies.Include(m => m.GenreObj);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Movie movie)
{
    if (ModelState.IsValid)
    {
        var imagePath = await SaveImageAsync(movie.PictureUpload);

        movie.PicturePath = imagePath ?? "/images/no-image.jpg";

        _context.Add(movie);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    ViewData["GenreID"] = new SelectList(
        _context.Genres, "ID", "Name", movie.GenreID);

    return View(movie);
}

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Movie movie)
{
    if (id != movie.ID)
    {
        return NotFound();
    }

    if (ModelState.IsValid)
    {
        try
        {
            var newPath =
                await SaveImageAsync(movie.PictureUpload);

            if (newPath != null)
            {
                movie.PicturePath = newPath;
            }
            else if (string.IsNullOrEmpty(movie.PicturePath))
            {
                movie.PicturePath = "/images/no-image.jpg";
            }

            _context.Update(movie);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MovieExists(movie.ID))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    ViewData["GenreID"] = new SelectList(
        _context.Genres, "ID", "Name", movie.GenreID);

    return View(movie);
}

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
       public ActionResult AddToCart(int id)
{
    // Kiểm tra phim có tồn tại hay không
    var movie = _context.Movies
        .Where(x => x.ID == id)
        .FirstOrDefault();

    if (movie == null)
    {
        return RedirectToAction("Index");
    }

    // Lấy giỏ hàng từ Session
    var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

    // Kiểm tra sản phẩm đã có trong giỏ chưa
    var chiTietHoaDon = hoaDon.ChiTietHoaDons
        .Where(x => x.MaMovie == id)
        .FirstOrDefault();

    if (chiTietHoaDon == null)
    {
        chiTietHoaDon = new ChiTietHoaDon();
        chiTietHoaDon.MaMovie = id;
        chiTietHoaDon.MovieObj = movie;
        chiTietHoaDon.SoLuong = 1;

        hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
    }
    else
    {
        chiTietHoaDon.SoLuong++;
    }

    // Tính tổng tiền giỏ hàng
    hoaDon.TongTien = hoaDon.ChiTietHoaDons
        .Sum(x => x.SoLuong * x.MovieObj.Price);

    // Lưu giỏ hàng vào Session
    HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

    return View(hoaDon);
    } 
    public ActionResult RemoveFromCart(int maMovies)
{
    var hoaDon =
        HttpContext.Session.Get<HoaDon>("HoaDon");

    var chiTietHoaDon = hoaDon.ChiTietHoaDons
        .FirstOrDefault(x => x.MaMovie == maMovies);

    if (chiTietHoaDon != null)
    {
        hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
    }

    hoaDon.TongTien = hoaDon.ChiTietHoaDons
        .Sum(x => x.SoLuong * x.MovieObj.Price);

    HttpContext.Session.Set("HoaDon", hoaDon);

    return View("AddToCart", hoaDon);
    }
    public ActionResult Checkout()
{
    return View(new ShippingDetail());
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<ActionResult> Checkout(ShippingDetail detail)
{
    var hoaDon =
        HttpContext.Session.Get<HoaDon>("HoaDon");

    if (hoaDon.ChiTietHoaDons.Count == 0)
    {
        ModelState.AddModelError(
            "", "Giỏ hàng của bạn đang trống!");
    }

    if (ModelState.IsValid)
    {
        var order = new HoaDon
        {
            NgayLap = DateTime.Now,
            TongTien = hoaDon.TongTien
        };

        foreach (var ct in hoaDon.ChiTietHoaDons)
        {
            order.ChiTietHoaDons.Add(
                new ChiTietHoaDon
                {
                    MaMovie = ct.MaMovie,
                    SoLuong = ct.SoLuong
                });
        }

        _context.HoaDons.Add(order);
        _context.ShippingDetails.Add(detail);

        await _context.SaveChangesAsync();

        Func<string, string> enc =
            System.Net.WebUtility.HtmlEncode;

        StringBuilder body = new StringBuilder()
            .AppendLine("<p>Đơn hàng mới đã được ghi nhận</p><hr />")
            .AppendLine("<p>Sản phẩm:</p><ul>");

        foreach (var ct in hoaDon.ChiTietHoaDons)
        {
            var subtotal = ct.MovieObj.Price * ct.SoLuong;

            body.AppendLine(
                $"<li>{ct.SoLuong} x {enc(ct.MovieObj.Title)} ({subtotal:N0} đ)</li>");
        }

        body.AppendLine("</ul>")
            .AppendLine($"<p>Tổng tiền: {hoaDon.TongTien:N0} đ</p>")
            .AppendLine($"<p>Người nhận: {enc(detail.Name)}</p>")
            .AppendLine($"<p>Địa chỉ: {enc(detail.Address)}</p>")
            .AppendLine($"<p>Điện thoại: {enc(detail.Mobile)}</p>");

        var gmail = _config["Email:Address"];
        var appPassword = _config["Email:AppPassword"];

        if (!string.IsNullOrWhiteSpace(gmail) &&
            !string.IsNullOrWhiteSpace(appPassword))
        {
            await EmailServiceNew.SendMailGoogleSmtp(
                gmail,
                detail.Email,
                "Xác nhận đơn hàng",
                body.ToString(),
                gmail,
                appPassword);
        }

        HttpContext.Session.Remove("HoaDon");

        return View("CheckoutCompleted");
    }

    return View(detail);
    }

    }
}
