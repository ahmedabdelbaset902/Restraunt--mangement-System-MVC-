using BurgerRestaurantSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Linq;

namespace BurgerRestaurantSystem.Controllers
{
    public class ProfitReportsController : Controller
    {
        private readonly ConfigContext _context;

        public ProfitReportsController(ConfigContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(string type = "monthly")
        {
            var profits = new List<ProfitModel>();

            var sales = await _context.TbSales.ToListAsync();
            var expenses = await _context.TbExpenses.ToListAsync();
            var employees = await _context.TbEmployee.ToListAsync(); // المرتبات

            var groupedSales = GroupByPeriod(sales, type);
            var groupedExpenses = GroupByPeriod(expenses, type);
            var groupedSalaries = GroupByPeriod(employees, type);

            var allPeriods = GeneratePeriods(type); // ⬅️ نضمن عرض كل الفترات حتى لو مفيش بيانات

            foreach (var period in allPeriods)
            {
                groupedSales.TryGetValue(period, out decimal totalSales);
                groupedExpenses.TryGetValue(period, out decimal totalExpenses);
                groupedSalaries.TryGetValue(period, out decimal totalSalaries);

                profits.Add(new ProfitModel
                {
                    PeriodType = GetArabicPeriodLabel(type),
                    PeriodDate = period,
                    PeriodName = GetPeriodName(period, type),
                    TotalSales = totalSales,
                    TotalExpenses = totalExpenses,
                    TotalSalaries = totalSalaries
                });
            }

            return View(profits.OrderBy(p => p.PeriodDate).ToList());

        }

        private Dictionary<DateTime, decimal> GroupByPeriod<T>(List<T> list, string type)
        {
            var result = new Dictionary<DateTime, decimal>();

            foreach (var item in list)
            {
                DateTime date;
                decimal amount;

                if (item is SaleModel sale)
                {
                    date = sale.Date.Date;

                    amount = sale.TotalAmount; // ✅ الصح

                }
                else if (item is Expenses expense)
                {
                    date = expense.Date;
                    amount = expense.Amount;
                }
                else if (item is EmployeeModel employee)
                {
                    // المرتب شهري ثابت لكل موظف
                    date = DateTime.Today; // ممكن تربط مع جدول مرتبات لو موجود
                    amount = employee.Salary ?? 0;
                }
                else continue;

                DateTime key = type switch
                {
                    "monthly" => new DateTime(date.Year, date.Month, 1),
                    "quarterly" => new DateTime(date.Year, ((date.Month - 1) / 3) * 3 + 1, 1),
                    "yearly" => new DateTime(date.Year, 1, 1),
                    _ => date
                };

                if (result.ContainsKey(key))
                    result[key] += amount;
                else
                    result[key] = amount;
            }

            return result;
        }

        private List<DateTime> GeneratePeriods(string type)
        {
            var now = DateTime.Now;
            var list = new List<DateTime>();

            if (type == "monthly")
            {
                for (int month = 1; month <= 12; month++)
                {
                    list.Add(new DateTime(now.Year, month, 1));
                }
            }
            else if (type == "quarterly")
            {
                for (int q = 1; q <= 4; q++)
                {
                    int startMonth = (q - 1) * 3 + 1;
                    list.Add(new DateTime(now.Year, startMonth, 1));
                }
            }
            else if (type == "yearly")
            {
                list.Add(new DateTime(now.Year, 1, 1));
            }

            return list;
        }

        private string GetPeriodName(DateTime period, string type)
        {
            if (type == "monthly")
                return period.ToString("MMMM yyyy", new CultureInfo("ar-EG"));
            else if (type == "quarterly")
            {
                int quarter = ((period.Month - 1) / 3) + 1;
                return $"الربع {quarter} - {period.Year}";
            }
            else if (type == "yearly")
                return $"سنة {period.Year}";

            return period.ToShortDateString();
        }

        private string GetArabicPeriodLabel(string type)
        {
            return type switch
            {
                "monthly" => "شهري",
                "quarterly" => "ربع سنوي",
                "yearly" => "سنوي",
                _ => "غير معروف"
            };
        }


    }
}
