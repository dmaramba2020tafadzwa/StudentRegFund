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
    public class SavingController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OnlineApplicationDbContext _context;
        public SavingController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, OnlineApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                    return RedirectToAction(nameof(AllSavings));
                }
                else
                {
                    // Regular user can view transactions based on their own student ID
                    var savings = _context.Savings
                        .Where(s => s.StudentId == user.StudentId && !s.Deleted)
                        .Join(_context.Students,
                          saving => saving.StudentId,
                            student => student.Id,
                            (saving, student) => new SavingViewModel
                            {
                                Id = saving.Id,
                                StudentName = student.FirstName + " " + student.LastName,
                                FundAmountInRTG = saving.FundAmountInRTG,
                                FundAmountInUSD = saving.FundAmoutInUSD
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
                        ViewBag.NotRegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You're registered.</span>";
                        ViewBag.RegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are  registered.</span>";
                    }
                    ViewBag.Allstudents = 1;
                    return View(savings);
                }
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }            
        }
        public async Task<IActionResult> AllSavings()
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                    // Admin user can view all transactions
                    var savings = _context.Savings
                        .Where(s => !s.Deleted)
                        .Join(_context.Students,
                            saving => saving.StudentId,
                            student => student.Id,
                            (saving, student) => new SavingViewModel
                            {
                                Id = saving.Id,
                                StudentName = student.FirstName + " " + student.LastName,
                                FundAmountInRTG = saving.FundAmountInRTG,
                                FundAmountInUSD = saving.FundAmoutInUSD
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
                    return View(savings);
                }
                else
                {
                    return RedirectToAction(nameof(Index));
                }            
                
            }else
            {
                return RedirectToAction("login", "account");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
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
        public IActionResult Create(Saving saving)
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (User.Identity.IsAuthenticated)
            {

                // Retrieve the user's student ID from the authenticated user
                var user = _userManager.GetUserAsync(User).Result;
                var studentId = user.StudentId;
                // Create a new Saving object using the provided information
                var newSaving = new Saving
                {
                    StudentId = studentId,
                    FundAmountInRTG = saving.FundAmountInRTG,
                    DateCreated = DateTime.Now,
                    FundAmoutInUSD = saving.FundAmoutInUSD

                };
                // Save the new saving to the database
                _context.Savings.Add(newSaving);               
                _context.SaveChanges();
                // Optionally, perform any additional actions or redirect to a different page
                TempData["success"] = "Data successfully added";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                // Handle the case when the user is not authenticated
                return RedirectToAction("Login", "Student");
            }
        }
        public async Task<IActionResult> ViewSavings()
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                var savings = _context.Savings.Where(s => s.StudentId == user.StudentId && !s.Deleted).ToList();
                decimal totalBalance = savings.Sum(s => s.FundAmountInRTG + (s.FundAmoutInUSD * 1000));
                ViewBag.TotalBalance = totalBalance;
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
                return View(savings);
            }
            return View();
        }
        [AcceptVerbs("Get", "Post")]
        public async Task<IActionResult> TransferAmount()
        {
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated && user != null)
            {
                var savings = _context.Savings.Where(s => s.StudentId == user.StudentId && !s.Deleted).ToList();
                var temporarySavings = _context.TemporarySavings.FirstOrDefault(s => s.StudentId == user.StudentId);
                decimal totalBalance = savings.Sum(s => s.FundAmountInRTG + (s.FundAmoutInUSD * 1000));
                var requiredRegistrationAmount = _context.RequiredRegirationAmounts.FirstOrDefault(r => r.Id == 2 && !r.Deleted);
                decimal requiredAmount = requiredRegistrationAmount?.RequiredRegAmount ?? 0;
                if (totalBalance >= requiredAmount)
                {
                    decimal transferAmount = requiredAmount;
                    decimal remainingBalance = totalBalance - transferAmount;
                    Transaction newTransaction = new Transaction
                    {
                        StudentId = user.StudentId,
                        Amount = transferAmount,
                        TransactionDate = DateTime.Now
                    };
                    TemporarySaving newTemparySavings = new TemporarySaving
                    {
                        StudentId = user.StudentId,
                        Amount = remainingBalance,
                        DateCreated = DateTime.Now
                    };
                    Student update = _context.Students.Find(user.StudentId);
                    update.StudentStatus = true;
                    _context.Transactions.Add(newTransaction);
                    _context.TemporarySavings.Add(newTemparySavings);
                    _context.SaveChanges();
                    var removeRemainingSavings = _context.Savings.FirstOrDefault(s => s.StudentId == user.StudentId);
                     if(removeRemainingSavings != null)
                    {
                        _context.Savings.RemoveRange(savings);
                        _context.SaveChanges();
                    }                   
                   var update2 = _context.TemporarySavings.FirstOrDefault(s => s.StudentId == user.StudentId);
                    Saving newSavings = new Saving
                    {
                        StudentId = user.StudentId,
                        FundAmountInRTG = update2.Amount,
                        FundAmoutInUSD =0,
                        DateCreated = DateTime.Now,
                        UpdatedBy = User.Identity.Name,
                    };
                    _context.Savings.Add(newSavings);
                    _context.TemporarySavings.Remove(update2);                    
                    _context.SaveChanges();
                    TempData["success"] = "Savings successfully transferred";

                }
                else
                {
                    TempData["error"] = "Insufficient balance to meet the required registration amount.";
                }              
            }
            return RedirectToAction("Index", "transaction");
        }
        #region API calls
        [HttpGet]
        public async Task<IActionResult> GetAllSavings()
        {
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                    // Admin user can view all transactions
                    var savings = _context.Savings
                        .Where(s => !s.Deleted)
                        .Join(_context.Students,
                            saving => saving.StudentId,
                            student => student.Id,
                            (saving, student) => new SavingViewModel
                            {
                                Id = saving.Id,
                                StudentName = student.FirstName + " " + student.LastName,
                                FundAmountInRTG = saving.FundAmountInRTG,
                                FundAmountInUSD = saving.FundAmoutInUSD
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
                    return Json(new { data = savings });
                }
                else
                {
                    var redirectUrl = Url.Action(nameof(Index));
                    return Json(new { redirectUrl });
                }

            }
            else
            {
                return RedirectToAction("login", "account");
            }
        }
        public async Task<IActionResult> Getall()
		{
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            var user = await _userManager.GetUserAsync(User);
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                    var redirectUrl = Url.Action(nameof(AllSavings));
                    return Json(new { redirectUrl });                 
                }
                else
                {
                    // Regular user can view transactions based on their own student ID
                    var savings = _context.Savings
                        .Where(s => s.StudentId == user.StudentId && !s.Deleted)
                        .Join(_context.Students,
                          saving => saving.StudentId,
                            student => student.Id,
                            (saving, student) => new SavingViewModel
                            {
                                Id = saving.Id,
                                StudentName = student.FirstName + " " + student.LastName,
                                FundAmountInRTG = saving.FundAmountInRTG,
                                FundAmountInUSD = saving.FundAmoutInUSD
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
                        ViewBag.NotRegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You're registered.</span>";
                        ViewBag.RegisteredCount = "<span style='background-color:green; font-size:smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>You are  registered.</span>";
                    }
                    ViewBag.Allstudents = 1;
                    return Json(new { data = savings });
                }
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }
        }
        [HttpDelete]
        [AcceptVerbs("Get", "Post")]
        public async Task<IActionResult> Delete(int? id)
		{
            if (id == null)
            {
                return NotFound();
            }
            var data = _context.Savings.FirstOrDefault(s => s.Id == id);
            if (data != null)
            {
                data.Deleted = true;
                _context.Savings.Update(data);               
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Data deleted Successfully" });
            }
            return Json(new { success = false, message = "Error while deleting" });
        }
        #endregion
    }
}
