using BurgerRestaurantSystem.BL;
using BurgerRestaurantSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BurgerRestaurantSystem;
using Microsoft.AspNetCore.Authorization;


namespace BurgerRestaurantSystem.Controllers
{
    public class EmployeesController : Controller

    {
        private readonly ClsEmployees _clsEmployees;

        ConfigContext _configContext;
        public EmployeesController(ConfigContext configContext, ClsEmployees clsEmployees)
        {
            _clsEmployees = clsEmployees;
            _configContext = configContext;

        }
        [Authorize(Roles = "Admin")]
        public IActionResult Staff()
        {
            var employees = _configContext.TbEmployee
                .OrderBy(e => e.Salary)
                .ToList();

            return View(employees);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || id == 0)
            {
                // إضافة جديدة
                return View(new EmployeeModel());
            }

            // تعديل: جلب العميل القديم
            var employee = await _configContext.TbEmployee.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee); // عرض بيانات العميل للتعديل
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Id == 0)
            {
                // إضافة عميل جديد
                _configContext.TbEmployee.Add(model);
            }
            else
            {
                // تعديل عميل موجود
                var employee = await _configContext.TbEmployee.FindAsync(model.Id);
                if (employee == null)
                {
                    return NotFound();
                }

                // تحديث البيانات
                employee.Name = model.Name;

                employee.Salary = model.Salary;
                employee.PhoneNumber = model.PhoneNumber;
                employee.Title = model.Title;

            }
            await _configContext.SaveChangesAsync();
            return RedirectToAction("Staff");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(int id)
        {

            var employee = await _configContext.TbEmployee.FirstOrDefaultAsync(m => m.Id == id);

            if (employee == null)
            {
                return NotFound(); // إذا لم يتم العثور على العنصر
            }


            _configContext.TbEmployee.Remove(employee);
            await _configContext.SaveChangesAsync();


            return RedirectToAction("Staff");
        }

    }
}
