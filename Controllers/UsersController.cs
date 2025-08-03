using BurgerRestaurantSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BurgerRestaurantSystem.Controllers
{
    public class UsersController : Controller
    {
       
        private readonly ConfigContext configContext;
        private readonly UserManager<IdentityUser> UserManager;
        private readonly SignInManager<IdentityUser> SignInManager;

        public UsersController(ConfigContext config, SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
           
            configContext = config;
            SignInManager = signInManager;
            UserManager = userManager;
        }
       
        // GET: Login
        public IActionResult LoginPage()
        {
            return View(new LoginPage());
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> LoginPage(LoginPage model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await UserManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            var loginResult = await SignInManager.PasswordSignInAsync(user, model.Password, isPersistent: true, lockoutOnFailure: false);

            if (loginResult.Succeeded)
            {




                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        // GET: Register
        public IActionResult RegisterPage()
        {
            return View(new RegisterPage());
        }

        // POST: Register
        [HttpPost]
        public async Task<IActionResult> RegisterPage(RegisterPage model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = await UserManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError(string.Empty, "Email is already registered.");
                return View(model);
            }

            var user = new IdentityUser
            {
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.Phone,
            };

            try
            {
                var result = await UserManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    var passwordHash = user.PasswordHash;

                    var newRegister = new RegisterPage
                    {
                        UserName = model.UserName,
                        Email = model.Email,
                        Phone = model.Phone,
                        Gender = model.Gender,
                        CreatedAt = DateTime.Now,
                        Password = passwordHash,

                    };

                    configContext.TbRegisterPage.Add(newRegister);
                    await configContext.SaveChangesAsync();

                    await SignInManager.SignInAsync(user, isPersistent: false);

                    var isAdmin = await UserManager.IsInRoleAsync(user, "Admin");

                    if (isAdmin)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
            }

            return View(model);
        }

        // GET: Logout
        public async Task<IActionResult> LogOut()
        {
            await SignInManager.SignOutAsync();
            return Redirect("~/");
        }
    }
}
