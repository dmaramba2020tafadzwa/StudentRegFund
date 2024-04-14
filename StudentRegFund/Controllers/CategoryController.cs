using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentRegFund.Data;
using StudentRegFund.Helper;
using StudentRegFund.Models;
using StudentRegFund.ViewModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Controllers
{
	public class CategoryController : Controller
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly SignInManager<ApplicationUser> _signInManager;
		private readonly OnlineApplicationDbContext _context;
		private readonly IWebHostEnvironment _hostEnvironment;

		public CategoryController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,  OnlineApplicationDbContext context, IWebHostEnvironment hostEnvironment)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_context = context;
			_hostEnvironment = hostEnvironment;
		}
		public IActionResult Index()
		{
			var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
			ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
			var data = (from item in _context.PaymentCategories
						where item.IsActive == true && item.IsDelete == false
						orderby item.DateCreated, item.PaymentMethod
						select item).ToList();
			return View(data);
		}
		[HttpGet]
		public  IActionResult Create()
		{
			var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
			ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> Create(AddCategoryViewmodel model, IFormFile image)
		{
			if (image != null)
			{
				var name = Path.Combine(_hostEnvironment.WebRootPath + "/Images", Path.GetFileName(image.FileName));
				await image.CopyToAsync(new FileStream(name, FileMode.Create));
				model. Image= "Images/" + image.FileName;
			}
			return View();
		}
		#region Api calls
		public async Task<IActionResult> GetAll()
		{
			var categories = (from item in _context.PaymentCategories
						where item.IsActive == true && item.IsDelete == false
						orderby item.DateCreated, item.PaymentMethod
						select item).ToList();
			return Json(new { data = categories });		
		}
		#endregion
	}
}
