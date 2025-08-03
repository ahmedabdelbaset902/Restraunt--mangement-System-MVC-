using BurgerRestaurantSystem.Models;

namespace BurgerRestaurantSystem.BL
{
    public class ClsEmployees
    {
        private readonly ConfigContext _context;

        public ClsEmployees(ConfigContext context)
        {
            _context = context;
        }

        public List<EmployeeModel> GetData()
        {
            try
            {
                return _context.TbEmployee.ToList();
            }
            catch
            {
                return new List<EmployeeModel>();
            }
        }

        public EmployeeModel GetById(int id)
        {
            try
            {
                return _context.TbEmployee.FirstOrDefault(a => a.Id == id);
            }
            catch
            {
                return null;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                var category = GetById(id);
                if (category != null)
                {
                    _context.TbEmployee.Remove(category);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }



    }
}

