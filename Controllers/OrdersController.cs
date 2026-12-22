using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tahmeesa.Data;
using Tahmeesa.Models;

namespace Tahmeesa.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // READ: الأدمن يشوف كل الطلبات، اليوزر يشوف طلباته بس
        public async Task<IActionResult> Index()
        {
            var query = _context.Orders
                .Include(o => o.Product)
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                var userId = _userManager.GetUserId(User);
                query = query.Where(o => o.UserId == userId);
            }

            var orders = await query.ToListAsync();
            return View(orders);
        }

        // CREATE: صفحة شراء منتج
        [HttpGet]
        public async Task<IActionResult> Create(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                return NotFound();

            ViewBag.Product = product;
            var order = new Order
            {
                ProductId = product.Id,
                Quantity = 1
            };
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int productId, int quantity, string? notes)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                return NotFound();

            if (quantity < 1 || quantity > 50)
            {
                ModelState.AddModelError("Quantity", "الكمية لازم تكون بين 1 و 50");
            }
            else if (product.StockQuantity < quantity)
            {
                ModelState.AddModelError("Quantity", $"الكمية المتاحة في المخزون حالياً {product.StockQuantity} فقط");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Product = product;
                return View(new Order { ProductId = productId, Quantity = quantity, Notes = notes });
            }

            var userId = _userManager.GetUserId(User)!;
            var order = new Order
            {
                UserId = userId,
                ProductId = product.Id,
                Quantity = quantity,
                TotalPrice = product.Price * quantity,
                Notes = notes,
                OrderDate = DateTime.Now
            };

            // خصم الكمية من المخزون
            product.StockQuantity -= quantity;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"تم تسجيل طلبك ({product.Name}) بنجاح!";
            return RedirectToAction(nameof(Index));
        }

        // UPDATE: تعديل الطلب (صاحب الطلب بس أو الأدمن)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && order.UserId != userId)
                return Forbid();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, int quantity, string? notes)
        {
            var order = await _context.Orders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null || order.Product == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && order.UserId != userId)
                return Forbid();

            if (quantity < 1 || quantity > 50)
            {
                ModelState.AddModelError("Quantity", "الكمية لازم تكون بين 1 و 50");
                return View(order);
            }

            // حساب الفرق وتحديث المخزون بدقة
            int diff = quantity - order.Quantity;
            if (diff > 0 && order.Product.StockQuantity < diff)
            {
                ModelState.AddModelError("Quantity", $"أقصى كمية متاحة للتعديل هي {order.Product.StockQuantity + order.Quantity}");
                return View(order);
            }

            order.Product.StockQuantity -= diff;
            order.Quantity = quantity;
            order.TotalPrice = order.Product.Price * quantity;
            order.Notes = notes;

            await _context.SaveChangesAsync();
            TempData["Success"] = "تم تعديل طلبك بنجاح";
            return RedirectToAction(nameof(Index));
        }

        // DELETE / RETURN AJAX: إلغاء واسترجاع الطلب بدون Refresh مع إرجاع الكمية للمخزون
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return Json(new { success = false, message = "الطلب غير موجود" });

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && order.UserId != userId)
                return Json(new { success = false, message = "غير مصرح لك بإلغاء هذا الطلب" });

            // إرجاع الكمية للمخزون مرة تانية
            if (order.Product != null)
            {
                order.Product.StockQuantity += order.Quantity;
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "تم استرجاع وإلغاء الطلب بنجاح" });
        }
    }
}