using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
    public class LoanController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OnlineApplicationDbContext _context;
        public LoanController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, OnlineApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            //   var model = _context.LoanApplications.Where(s=>s.Deleted==false).Include(c => c.FinancialInstitutions).ToList();
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                    return RedirectToAction(nameof(ViewAllLoanRequest));
                }
                else
                {
                    // Regular user can view transactions based on their own student ID
                    var loans = _context.LoanApplications
                        .Where(s => s.StudentId == user.StudentId && !s.Deleted)
                        .Join(_context.Students,
                          loan => loan.StudentId,
                            student => student.Id,
                           (loan, student) => new LoanApplicationViewModel
                           {
                               Id = loan.Id,
                               RegNumber = student.StudentRegNo,
                               HomeAddress = loan.HomeAddress,
                               NextOfKin = loan.NextOfKin,
                               Reason = loan.Reason,
                               Amount = loan.Amount,
                               IsApproved = loan.IsApproved,
                               IsRejected = loan.IsRejected,
                               FinancialInstitutions = _context.FinancialInstitutions.FirstOrDefault(fi => fi.Id == loan.FinancialInstitutionId)
                           })
                        .ToList();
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
                    return View(loans);
                }
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var financialInstitutions = _context.FinancialInstitutions
                                                     .Where(fi => fi.FinancialAidCapability == true &&fi.Deleted==false)
                                                       .ToList();
            financialInstitutions.Insert(0, new FinancialInstitution { Id = 0, Name = "[Please select]" });
            ViewData["financialInstitutionId"] = new SelectList(financialInstitutions, "Id", "Name");
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                var getReguiredReAmount = _context.RequiredRegirationAmounts.Where(s => s.Deleted == false);
                if (user.Email == "admin@gmail.com")
                {
                    ViewBag.RegisteredCount = _context.Students
                      .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true)
                      .Count();
                    ViewBag.NotRegisteredCount = _context.Students
                        .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false)
                        .Count();
                    ViewBag.Allstudents = _context.Students
                        .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com")
                        .Count();
                }
                else
                {
                    var isRegistered = _context.Students
                        .Any(x => x.Deleted == false && x.Id == user.StudentId && x.StudentStatus == false);
                    if (isRegistered)
                    {
                        ViewBag.NotRegisteredCount = "<span style='background-color:red; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are not registered.</span>";
                        ViewBag.RegisteredCount = "<span style='background-color:red; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are not registered.</span>";
                    }
                    else
                    {
                        ViewBag.NotRegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You're registered.</span>";
                        ViewBag.RegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are  registered.</span>";
                    }
                    ViewBag.Allstudents = 1;
                }
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(LoanApplication loanApplication)
        {
            var financialInstitutions = _context.FinancialInstitutions
                                        .Where(fi => fi.FinancialAidCapability == true && fi.Deleted == false)
                                        .ToList();
            ViewData["financialInstitutionId"] = new SelectList(financialInstitutions, "Id", "Name");
            var user = await _userManager.GetUserAsync(User);
            if (user != null && User.Identity.IsAuthenticated)
            {
                var student = _context.Students.FirstOrDefault(s => s.Id == user.StudentId && !s.StudentStatus);
                if (student != null)
                {
                    if (student != null)
                    {
                        var existingLoan = _context.LoanApplications.FirstOrDefault(l => l.StudentId == student.Id);
                        if (existingLoan == null)
                        {
                            loanApplication.StudentId = student.Id;
                            loanApplication.Deleted = false;
                            loanApplication.IsApproved = false;
                            loanApplication.IsApproved = false;
                            loanApplication.UpdatedBy = User.Identity.Name;
                            loanApplication.DateCreated = DateTime.Now;
                            _context.LoanApplications.Add(loanApplication);
                            _context.SaveChanges();
                            TempData["success"] = "Loan applied successfully";
                            return RedirectToAction(nameof(Index));
                        }
                        else
                        {
                            TempData["success"] = "You have already applied for a loan.";
                            return RedirectToAction(nameof(Index));
                        }
                    }
                    else
                    {
                        TempData["success"] = "No  student found ";
                        return RedirectToAction("login", "Student");
                    }
                }
                else
                {
                    return RedirectToAction("login", "Student");
                }
            }
            return View();
        }
        public async Task<IActionResult> ViewAllLoanRequest()
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                    // Admin user can view all transactions
                    var loans = _context.LoanApplications
                        .Where(s => !s.Deleted)
                        .Join(_context.Students,
                            loan => loan.StudentId,
                            student => student.Id,
                            (loan, student) => new LoanApplicationViewModel
                            {
                                Id = loan.Id,
                                RegNumber = student.StudentRegNo,
                                HomeAddress = loan.HomeAddress,
                                NextOfKin = loan.NextOfKin,
                                Reason = loan.Reason,
                                Amount = loan.Amount,
                                IsApproved = loan.IsApproved,
                                IsRejected =loan.IsRejected,
                                FinancialInstitutions = _context.FinancialInstitutions.FirstOrDefault(fi => fi.Id == loan.FinancialInstitutionId)
                            })
                        .ToList();
                    ViewBag.RegisteredCount = _context.Students
                        .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true)
                        .Count();

                    ViewBag.NotRegisteredCount = _context.Students
                        .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false)
                        .Count();

                    ViewBag.Allstudents = _context.Students
                        .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com")
                        .Count();
                    return View(loans);
                }
                else
                {
                    return RedirectToAction("login", "student");
                }               
            }
            return View();
        }
        [HttpGet]
        public IActionResult AproveOrReject(int? id)
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (id == null)
            {
                return NotFound();
            }
            var loan = _context.LoanApplications
                .Where(s => s.Id == id)
               .Select(s => new LoanApplication { IsApproved = s.IsApproved, IsRejected = s.IsRejected })
                .FirstOrDefault();
            if (loan==null)
            {
                return NotFound();
            }
            return View(loan);
        }
        [HttpPost]
        public async Task<IActionResult> AproveOrReject(LoanApplication loanApplication)
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            var stu = _context.Students.FirstOrDefault(s => s.Deleted == false && s.Id == user.StudentId);
          //  var existingLoanApplication = _context.LoanApplications.FirstOrDefault(s => s.StudentId == stu.Id);
                var existingLoanApplication =  _context.LoanApplications.FirstOrDefault(l => l.Id ==loanApplication.Id);
                if (existingLoanApplication != null)
                {
                    existingLoanApplication.IsApproved = loanApplication.IsApproved;
                    existingLoanApplication.IsRejected = !loanApplication.IsApproved;
                    var student = _context.Students.FirstOrDefault(s => s.Id == existingLoanApplication.StudentId);
                    if (loanApplication.IsApproved)
                    {
                        student.StudentStatus = true;
                        existingLoanApplication.IsApproved = true;
                        existingLoanApplication.IsRejected = false;
                    //copy data from loanApplication Table to Transaction table
                    var transaction = new Transaction
                    {
                        StudentId = existingLoanApplication.StudentId,
                        MethodOfPaymentId = existingLoanApplication.FinancialInstitutionId,
                        Amount = existingLoanApplication.Amount,
                        TransactionDate = DateTime.Now
                    };
                    _context.Transactions.Add(transaction);

                }
                    else
                    {
                        student.StudentStatus = false;
                        existingLoanApplication.IsRejected = true;
                        existingLoanApplication.IsApproved = false;                   
                    }
                    await _context.SaveChangesAsync();
                    return RedirectToAction("ViewAllLoanRequest");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Loan application not found.");
                }
                   
            return View(loanApplication);
        }
        public async Task<IActionResult> ViewLoanStats()
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                    ViewBag.approved = _context.LoanApplications.Where(s => s.Deleted == false && s.IsApproved == true).Count();
                    ViewBag.notApproved = _context.LoanApplications.Where(s => s.Deleted == false && s.IsRejected == true).Count();
                    ViewBag.TotalApplied = _context.LoanApplications.Where(s => s.Deleted == false).Count();
                    ViewBag.RegisteredCount = _context.Students
                      .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true)
                      .Count();
                    ViewBag.NotRegisteredCount = _context.Students
                        .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false)
                        .Count();
                    ViewBag.Allstudents = _context.Students
                        .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com")
                        .Count();
                }
                else
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            else
            {
                return RedirectToAction("login", "Student");
            }
                return View();
        }

    }
}
