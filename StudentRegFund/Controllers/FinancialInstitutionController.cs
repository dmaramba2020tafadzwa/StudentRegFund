using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentRegFund.Data;
using StudentRegFund.Helper;
using StudentRegFund.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Controllers
{
    public class FinancialInstitutionController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OnlineApplicationDbContext _context;
     
        public FinancialInstitutionController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, OnlineApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }
   
        public IActionResult Index()
        {

            var model = _context.FinancialInstitutions.Where(s=>s.Deleted==false).ToList();
            ViewBag.activeFinancialCapabilities = _context.FinancialInstitutions.Where(s => s.Deleted == false && s.FinancialAidCapability == true).Count();
            ViewBag.nonActiveFinancialCapabilities = _context.FinancialInstitutions.Where(s => s.Deleted == false && s.FinancialAidCapability == false).Count();
            ViewBag.totalFinancialCapabilities = _context.FinancialInstitutions.Where(s => s.Deleted == false).Count();
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var registered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true).Count();
            var Unregistered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false).Count();
            var TotalStudent = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").Count();
            ViewBag.RegisteredCount = registered;
            ViewBag.NotRegisteredCount = Unregistered;
            ViewBag.Allstudents = TotalStudent;

            return View(model);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(FinancialInstitution financialInstitution)
        {
            var user = await _userManager.GetUserAsync(User);
            if(ModelState.IsValid)
            {
               bool nameExists = _context.FinancialInstitutions.Any(f => f.Name == financialInstitution.Name);
                if (nameExists)
                {
                    ModelState.AddModelError("Name", "Name already exists. Please enter a new name.");
                    return View(financialInstitution);
                }
                _context.FinancialInstitutions.Add(financialInstitution);
                _context.SaveChanges();
                TempData["success"] = "data successfully added";
                return RedirectToAction(nameof(Index));
            }           
            return View(financialInstitution);
        }
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var financial = _context.FinancialInstitutions.FirstOrDefault(c => c.Id == id);
            if (financial == null)
            {
                return NotFound();
            }
            return View(financial);          
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {          
            if (id == null)
            {
                return NotFound();
            }
            var financial = _context.FinancialInstitutions.FirstOrDefault(c => c.Id == id);
            if (financial == null)
            {
                return NotFound();
            }
            return View(financial);           
        }
        [HttpPost]
        public IActionResult Edit(FinancialInstitution financialInstitution)
        {
            if (ModelState.IsValid)
            {
               
                _context.FinancialInstitutions.Update(financialInstitution);
                _context.SaveChanges();
                TempData["success"] = "data successfully Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(financialInstitution);
        }
        
		#region API calls
         public IActionResult GetAll()
		{
            var model = _context.FinancialInstitutions.Where(s => s.Deleted == false).ToList();
            return Json(new { data = model });
        }
        [HttpDelete]
        [AcceptVerbs("Get", "Post")]
        //[ActionName("Delete")]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }
            var data = _context.FinancialInstitutions.FirstOrDefault(s => s.Id == id);
            if (data != null)
            {
                data.Deleted = true;
                _context.SaveChanges();
                return Json(new { success = true, message = "Delete Successful" });

            }
            return Json(new { success = false, message = "Error while deleting" });
        }
        #endregion
    }
}
