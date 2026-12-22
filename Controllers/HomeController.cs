using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tahmeesa.Data;
using Tahmeesa.Models;

namespace Tahmeesa.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();

            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin"))
                {
                    // ÅÍÕÇÆíÇÊ ááÜ Admin Dashboard Ýí ÇáÕÝÍÉ ÇáÑÆíÓíÉ
                    ViewBag.TotalProducts = products.Count;
                    ViewBag.TotalOrders = await _context.Orders.CountAsync();
                    ViewBag.TotalRevenue = await _context.Orders.SumAsync(o => (decimal?)o.TotalPrice) ?? 0m;
                    ViewBag.LowStockCount = products.Count(p => p.StockQuantity <= 10);
                }
                else
                {
                    // ÅÍÕÇÆíÇÊ ÓÑíÚÉ ááÜ User Úä ØáÈÇÊå
                    var userId = _userManager.GetUserId(User);
                    ViewBag.MyOrdersCount = await _context.Orders.CountAsync(o => o.UserId == userId);
                    ViewBag.MyTotalSpent = await _context.Orders
                        .Where(o => o.UserId == userId)
                        .SumAsync(o => (decimal?)o.TotalPrice) ?? 0m;
                }
            }

            return View(products);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}