using BurgerRestaurantSystem.BL;
using BurgerRestaurantSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BurgerRestaurantSystem.Controllers
{
    public class ExpensesController : Controller
    {
        private readonly ClsEmployees _clsEmployees;

        ConfigContext _configContext;
        public ExpensesController(ConfigContext configContext, ClsEmployees clsEmployees)
        {
            _clsEmployees = clsEmployees;
            _configContext = configContext;

        }
        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            var expenses = _configContext.TbExpenses.ToList();
            return View(expenses);

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || id == 0)
            {
                // إضافة جديدة
                return View(new Expenses());
            }

            // تعديل: جلب العميل القديم
            var expenses = await _configContext.TbExpenses.FindAsync(id);
            if (expenses == null)
            {
                return NotFound();
            }

            return View(expenses); // عرض بيانات العميل للتعديل
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Expenses model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.ExpenseId == 0)
            {
                // إضافة عميل جديد
                _configContext.TbExpenses.Add(model);
            }
            else
            {
                // تعديل عميل موجود
                var expenses = await _configContext.TbExpenses.FindAsync(model.ExpenseId);
                if (expenses == null)
                {
                    return NotFound();
                }

                // تحديث البيانات
                expenses.ExpenseName = model.ExpenseName;
                expenses.Amount = model.Amount;
                expenses.Date = model.Date;
                expenses.Notes = model.Notes;


            }
            await _configContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(int id)
        {

            var expenses = await _configContext.TbExpenses.FirstOrDefaultAsync(m => m.ExpenseId == id);

            if (expenses == null)
            {
                return NotFound(); // إذا لم يتم العثور على العنصر
            }


            _configContext.TbExpenses.Remove(expenses);
            await _configContext.SaveChangesAsync();


            return RedirectToAction("Index");
        }

    }
}
