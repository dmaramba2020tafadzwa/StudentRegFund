using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentRegFund.Data;
using StudentRegFund.Models;
using StudentRegFund.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        public readonly OnlineApplicationDbContext _context;
        public AccountController(UserManager<ApplicationUser> userManager,
           SignInManager<ApplicationUser> signInManager, OnlineApplicationDbContext context)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
            _context = context;
        }
		[AllowAnonymous]
		public IActionResult Index()
        {
			return View();
        }
		[HttpGet]
		[HttpPost]
		public async Task<IActionResult> Logout()
		{
			await _signInManager.SignOutAsync();
			return RedirectToAction("login");
		}
		[AllowAnonymous]
		[HttpGet]
		public IActionResult Login()
		{
			return View();
		}
		[AllowAnonymous]
		[HttpPost]
		public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
		{
			if (ModelState.IsValid)
			{
				var user = await _userManager.FindByEmailAsync(model.Email);
				if (user != null)
				{
					var isDeleteAllowed = user.Deleted;
					if (!isDeleteAllowed)
					{
						var result = await _signInManager.PasswordSignInAsync(
			           model.Email, model.Password, model.RememberMe, false);
						if (result.Succeeded)
						{							
                            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                            {
                                return Redirect(returnUrl);
                            }
							TempData["success"] = "You have successfully logged in";
							return RedirectToAction("index", "Home");
                        }
                        else
                        {
							ModelState.AddModelError(string.Empty, "Please check your username and password");
						}						
					}
                    else
                    {
						ModelState.AddModelError(string.Empty, "Please you dnt have permission to login to the system");
					}				
				}
                else
                {
					ModelState.AddModelError(string.Empty, "Please check your username and password");
				}				
			}
           else
           {
				ModelState.AddModelError(string.Empty, "Please check your username and password");
			}
			return View(model);
		}			
	}
}
