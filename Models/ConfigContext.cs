using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using BurgerRestaurantSystem;
using Microsoft.EntityFrameworkCore;

namespace BurgerRestaurantSystem.Models
{
    public class ConfigContext : IdentityDbContext<IdentityUser>
    {
        public ConfigContext(DbContextOptions<ConfigContext> options)
       : base(options)
        {
        }

        public virtual DbSet<EmployeeModel> TbEmployee { get; set; }
        public virtual DbSet<RegisterPage> TbRegisterPage { get; set; }
        public virtual DbSet<LoginPage> TbLoginPage { get; set; }
        public virtual DbSet<Expenses> TbExpenses { get; set; }
        public virtual DbSet<ProfitModel> TbProfit { get; set; }
        public virtual DbSet<SaleModel> TbSales { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<string>().HaveMaxLength(400);
            configurationBuilder.Properties<decimal>().HaveColumnType("decimal(8,2)");
            configurationBuilder.Properties<DateTime>().HaveColumnType("DateTime");
        }




    }

  
}
