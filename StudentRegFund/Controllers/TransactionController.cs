using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
    [Authorize]
    public class TransactionController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OnlineApplicationDbContext _context;
        public TransactionController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, OnlineApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }
        public async  Task<IActionResult> Index(string search)
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            ViewData["CurrentFilter"] = search;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")                {
                    // Admin user can view all transactions
                    var transactions = _context.Transactions
                        .Where(s => !s.Deleted)
                        .Join(_context.Students,
                            transaction => transaction.StudentId,
                            student => student.Id,
                            (transaction, student) => new TransactionViewModel
                            {
                                Id = transaction.Id,
                                Regnumber = student.StudentRegNo,
                                FullName = $"{student.FirstName}  {student.FirstName}",
                                Email = student.Email,
                                Level  = student.Level,
                                Amount = transaction.Amount,
                                Date = transaction.TransactionDate
                            }).ToList();
                    if (!String.IsNullOrEmpty(search))
                        {
                        transactions = transactions.Where(t => t.Regnumber.Contains(search)).ToList();
                        ViewBag.RegisteredCount = _context.Students
                      .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true)
                      .Count();

                        ViewBag.NotRegisteredCount = _context.Students
                            .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false)
                            .Count();

                        ViewBag.Allstudents = _context.Students
                            .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com")
                            .Count();
                        return View(transactions);
                        }  
                    var transactionList = transactions.ToList();
                    ViewBag.RegisteredCount = _context.Students
                      .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true)
                      .Count();

                    ViewBag.NotRegisteredCount = _context.Students
                        .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false)
                        .Count();

                    ViewBag.Allstudents = _context.Students
                        .Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com")
                        .Count();
                    return View(transactionList);
                }
                else
                {
                    // Regular user can view transactions based on their own student ID
                    var transactions = _context.Transactions
                        .Where(s => s.StudentId == user.StudentId && !s.Deleted)
                        .Join(_context.Students,
                            transaction => transaction.StudentId,
                            student => student.Id,
                            (transaction, student) => new TransactionViewModel
                            {
                                Id = transaction.Id,
                                Regnumber = student.StudentRegNo,
                                FullName = $"{student.FirstName}  {student.FirstName}",
                                Email = student.Email,                                
                                Level = student.Level,
                                Amount = transaction.Amount,
                                Date = transaction.TransactionDate
                            })
                        .ToList();                  
                    var isRegistered = _context.Students
                        .Any(x => x.Deleted == false && x.Id == user.StudentId && x.StudentStatus == false);
                    if (isRegistered)
                    {
                        ViewBag.NotRegisteredCount = "<span style='background-color:red; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are not registered.</span>";
                        ViewBag.RegisteredCount = "<span style='background-color:red; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are not registered.</span>";
                        var (totalNotification, notifications) = await NotificationHelper.GetNotifications(_userManager, _context, User.Identity.Name);
                        ViewBag.Notification = totalNotification;
                    }
                    else
                    {
                        ViewBag.NotRegisteredCount = "<span style='background-color:green; font-size: smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You're registered.</span>";
                        ViewBag.RegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are registered.</span>";
                    }
                    ViewBag.Allstudents = 1;
                    return View(transactions);
                }
            }
            else
            {                
                return RedirectToAction("Login", "Account");
            }           
        }
     
    }
}
