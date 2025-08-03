using BurgerRestaurantSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BurgerRestaurantSystem.Controllers
{
    public class DailySalesController : Controller
    {
        private readonly ConfigContext _context;

        public DailySalesController(ConfigContext context)
        {
            _context = context;
        }

        // GET: DailySales
        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            var sales = _context.TbSales
                                .OrderByDescending(s => s.Date)
                                .ToList();
            return View(sales);
        }

        // GET: DailySales/Create
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || id == 0)
            {
                // إضافة جديدة
                return View(new SaleModel());
            }

            // تعديل: جلب البيانات القديمة
            var sale = await _context.TbSales.FindAsync(id);
            if (sale == null)
            {
                return NotFound();
            }

            return View(sale); // عرض البيانات للتعديل
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SaleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Id == 0)
            {
                // إضافة سجل جديد
                _context.TbSales.Add(model);
            }
            else
            {
                // تعديل سجل موجود
                var sale = await _context.TbSales.FindAsync(model.Id);
                if (sale == null)
                {
                    return NotFound();
                }

                // تحديث البيانات
                sale.Date = model.Date;
                sale.CashierName = model.CashierName;
                sale.TotalAmount = model.TotalAmount;
                sale.NumberOfOrders = model.NumberOfOrders;
                sale.Notes = model.Notes;

            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(int id)
        {

            var employee = await _context.TbSales.FirstOrDefaultAsync(m => m.Id == id);

            if (employee == null)
            {
                return NotFound(); // إذا لم يتم العثور على العنصر
            }


            _context.TbSales.Remove(employee);
            await _context.SaveChangesAsync();


            return RedirectToAction("Index");
        }
    }
}
