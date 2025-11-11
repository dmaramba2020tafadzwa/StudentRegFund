using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentRegFund.Data;
using StudentRegFund.Helper;
using StudentRegFund.Models;
using StudentRegFund.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Controllers
{    
    public class PaymentRecordController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OnlineApplicationDbContext _context;
		public PaymentRecordController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, OnlineApplicationDbContext context)
		{
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                    var records = (from paymentRecd in _context.PaymentRecords
                                   join stu in _context.Students on paymentRecd.StudentId equals stu.Id
                                   where !paymentRecd.Deleted && paymentRecd.IsActive
                                   select new PaymentRecordViewModel {
                                       FullName = $"{stu.FirstName} {stu.LastName}",
                                       regNo = stu.StudentRegNo,
                                       Amount = paymentRecd.Amount,
                                       EcocashNumber = paymentRecd.EcocashNumber,
                                       BankAccount = paymentRecd.BankAccount,
                                       DataeofPyament = paymentRecd.DateCreated
                                   }).ToList();                                 
                    //var precords = _context.PaymentRecords.Where(x => x.Deleted == false && x.IsActive == true ).ToList();
                    var registered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true).Count();
                    var Unregistered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false).Count();
                    var TotalStudent = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").Count();
                    ViewBag.RegisteredCount = registered;
                    ViewBag.NotRegisteredCount = Unregistered;
                    ViewBag.Allstudents = TotalStudent;
                 //   return Json(new { data = records });
                   return View(records);
                }
				else
				{
                    return RedirectToAction(nameof(ViewPaymentsRecords));
				}               
            }
            return RedirectToAction("Login", "Account");
        }
        public async Task<IActionResult> ViewPaymentsRecords()
		{
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
			{
                var studentPaymentRecord = (from paymentRecd in _context.PaymentRecords
                                            join stu in _context.Students on paymentRecd.StudentId equals stu.Id
                                            where !paymentRecd.Deleted && paymentRecd.IsActive
                                            select new PaymentRecordViewModel
                                            {
                                                FullName = $"{stu.FirstName} {stu.LastName}",
                                                regNo = stu.StudentRegNo,
                                                Amount = paymentRecd.Amount,
                                                EcocashNumber = paymentRecd.EcocashNumber,
                                                BankAccount = paymentRecd.BankAccount,
                                                DataeofPyament = paymentRecd.DateCreated
                                            }).ToList();
                var isRegistered = _context.Students
                    .Any(x => x.Deleted == false && x.Id == user.StudentId && x.StudentStatus == false);
                if (isRegistered)
                {
                    ViewBag.NotRegisteredCount = "<span style='color:red; font-size:17px;'>You are not registered.</span>";
                    ViewBag.RegisteredCount = "<span style='color:red; font-size:17px;'>You are not registered.</span>";
                    var (totalNotification, notifications) = await NotificationHelper.GetNotifications(_userManager, _context, User.Identity.Name);
                    ViewBag.Notification = totalNotification;

                }
                else
                {
                    ViewBag.NotRegisteredCount = "<span style='color:green; font-size:17px;'>You're registered.</span>";
                    ViewBag.RegisteredCount = "<span style='color:green; font-size:17px;'>You are  registered.</span>";
                }
                ViewBag.Allstudents = 1;
                return View(studentPaymentRecord);              
            }
            return RedirectToAction("Login", "Account");
        }
        [HttpGet]
        public IActionResult AddEcocashPayment()
		{
            
            return View();
		}
        [HttpPost]
        public async Task<IActionResult> AddEcocashPayment(AddEcocashpaymentViewModel model)
		{
           
            if (User.Identity.IsAuthenticated)
            {
                var user = _userManager.GetUserAsync(User).Result;
                var studentId = user.StudentId;
                if (ModelState.IsValid)
                {
                    var regAmount = _context.RequiredRegirationAmounts
                .FirstOrDefault(x => x.Id == 2)?.RequiredRegAmount;

                    if (regAmount.HasValue && model.Amount >= regAmount.Value)
                    {
                        
                        ModelState.AddModelError("", "You can't register as the amount entered is not equivalent to the required registration amount.");
                        return View(model); 
                    }
                    PaymentRecord newRecord = new PaymentRecord()
                    {
                        StudentId = studentId,
                        Amount = model.Amount,
                        IsEquivalentToReAmount = true,
                        EcocashNumber = model.EcocashNumber,
                        IsActive = true,
                        Deleted = false
                    };
                    Student update = _context.Students.Find(user.StudentId);
                    update.StudentStatus = true;
                    _context.PaymentRecords.Add(newRecord);
                   await _context.SaveChangesAsync();                   
                    TempData["success"] = "Data successfully added";
                    return RedirectToAction(nameof(Index));
                }
            }            
                return View();
		}
        public IActionResult AddBankPayment()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddBankPayment(AddBankPaymentViewModel model)
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = _userManager.GetUserAsync(User).Result;
                var studentId = user.StudentId;
                if (ModelState.IsValid)
                {
                    var regAmount = _context.RequiredRegirationAmounts
                .FirstOrDefault(x => x.Id == 2)?.RequiredRegAmount;

                    if (regAmount.HasValue && model.Amount != regAmount.Value)
                    {

                        ModelState.AddModelError("", "You can't register as the amount entered is not equivalent to the required registration amount.");
                        return View(model); 
                    }
                    PaymentRecord newRecord = new PaymentRecord()
                    {
                        StudentId = studentId,
                        Amount = model.Amount,
                        IsEquivalentToReAmount = true,
                        BankAccount = model.BankAccount,
                        IsActive = true,
                        Deleted = false
                    };
                    Student update = _context.Students.Find(user.StudentId);
                    update.StudentStatus = true;
                    _context.PaymentRecords.Add(newRecord);
                    await _context.SaveChangesAsync();
                    TempData["success"] = "Data successfully added";
                    return RedirectToAction(nameof(Index));
                }
            }
            return View();           
        }
		#region API Call
        [HttpGet]
        public async Task <IActionResult > GetAll()
		{
            var user = await _userManager.GetUserAsync(User);
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                    var records = (from paymentRecd in _context.PaymentRecords
                                   join stu in _context.Students on paymentRecd.StudentId equals stu.Id
                                   where !paymentRecd.Deleted && paymentRecd.IsActive
                                   select new PaymentRecordViewModel
                                   {
                                       FullName = $"{stu.FirstName} {stu.LastName}",
                                       regNo = stu.StudentRegNo,
                                       Amount = paymentRecd.Amount,
                                       EcocashNumber = paymentRecd.EcocashNumber,
                                       BankAccount = paymentRecd.BankAccount,
                                       DataeofPyament = paymentRecd.DateCreated
                                   }).ToList();
                    //var precords = _context.PaymentRecords.Where(x => x.Deleted == false && x.IsActive == true ).ToList();
                    var registered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true).Count();
                    var Unregistered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false).Count();
                    var TotalStudent = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").Count();
                    ViewBag.RegisteredCount = registered;
                    ViewBag.NotRegisteredCount = Unregistered;
                    ViewBag.Allstudents = TotalStudent;
                    return Json(new { data = records });
                }
                else
                {
                    return RedirectToAction(nameof(ViewPaymentsRecords));
                }
            }
            return RedirectToAction("Login", "Account");
        }
        public async Task<IActionResult> getRecords()
        {
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                var studentPaymentRecord = (from paymentRecd in _context.PaymentRecords
                                             join stu in _context.Students on paymentRecd.StudentId equals stu.Id
                                             where !paymentRecd.Deleted && paymentRecd.IsActive &&stu.Id ==user.StudentId
                                             select new PaymentRecordViewModel
                                             {
                                                 FullName = $"{stu.FirstName} {stu.LastName}",
                                                 regNo = stu.StudentRegNo,
                                                 Amount = paymentRecd.Amount,
                                                 EcocashNumber = paymentRecd.EcocashNumber,
                                                 BankAccount = paymentRecd.BankAccount,
                                                 DataeofPyament = paymentRecd.DateCreated
                                             }).ToList();
                var isRegistered = _context.Students
                    .Any(x => x.Deleted == false && x.Id == user.StudentId && x.StudentStatus == false);
                if (isRegistered)
                {
                    ViewBag.NotRegisteredCount = "<span style='color:red; font-size:17px;'>You are not registered.</span>";
                    ViewBag.RegisteredCount = "<span style='color:red; font-size:17px;'>You are not registered.</span>";
                    var (totalNotification, notifications) = await NotificationHelper.GetNotifications(_userManager, _context, User.Identity.Name);
                    ViewBag.Notification = totalNotification;

                }
                else
                {
                    ViewBag.NotRegisteredCount = "<span style='color:green; font-size:17px;'>You're registered.</span>";
                    ViewBag.RegisteredCount = "<span style='color:green; font-size:17px;'>You are  registered.</span>";
                }
                ViewBag.Allstudents = 1;
               // return View(studentPaymentRecord);
               return Json(new { data = studentPaymentRecord });

            }
            return RedirectToAction("Login", "Account");
        }
        [HttpDelete]
        [AcceptVerbs("Get", "Post")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var precords = _context.PaymentRecords.FirstOrDefault(s => s.Id == id);
            if (precords != null)
            {
                precords.Deleted = true;
                precords.IsActive = false;
                _context.PaymentRecords.Update(precords);                
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Data deleted Successfully" });
            }
            return Json(new { success = false, message = "Error while deleting" });
        }
#endregion
    }
}
