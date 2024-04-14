using Microsoft.AspNetCore.Authorization;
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
   
    public class StudentController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OnlineApplicationDbContext _context;
        public StudentController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager ,OnlineApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (User.Identity.IsAuthenticated)
            {
                if(user.Email == "admin@gmail.com")
                {
                    var stu = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").ToList();
                    var registered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true).Count();
                    var Unregistered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false).Count();
                    var TotalStudent = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").Count();
                    ViewBag.RegisteredCount = registered;
                    ViewBag.NotRegisteredCount = Unregistered;
                    ViewBag.Allstudents = TotalStudent;
                    return View(stu);
                }
                else
                {
                    var student = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Id == user.StudentId).ToList();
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
                    return View(student);
                }               
            }
            else
            {
                return RedirectToAction("Login", "Student");
            }
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                {
                    
                    TempData["success"] = "Login successfully";
                    return RedirectToAction("index","Home");

                }
                ModelState.AddModelError(string.Empty, "Please check your username and password");
            }
            return View(model);
        }        
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("login");
        }
        [AcceptVerbs("Get", "Post")]
        [AllowAnonymous]
        public async Task<IActionResult> IsEmailInUse(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Json(true);
            }
            else
            {
                return Json($"Email {email} is already in use.");
            }
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult RegisterStudentAndSaveData()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> RegisterStudentAndSaveData(Student student)
        {
            var existingStudent = _context.Students.FirstOrDefault(s => s.StudentRegNo == student.StudentRegNo || s.Email == student.Email);
            var userprofile = _userManager.FindByNameAsync(User.Identity.Name);            
            if (ModelState.IsValid)
            {
                if (existingStudent == null)
                {
                    try
                    {
                        var newStudent = new Student
                        {
                            Active = true,
                            UpdatedBy = User.Identity.Name,
                            Email = student.Email,
                            FirstName = student.FirstName,
                            Password = student.Password,
                            LastName = student.LastName,
                            Level = student.Level,
                            StudentRegNo = student.StudentRegNo,
                            DateCreated = DateTime.Now,
                            Deleted = false,
                            StudentStatus = false,
                            // Assign other properties from the `student` object as needed
                        };
                        // Save the student data in the Student table
                        await _context.Students.AddAsync(newStudent);
                        await _context.SaveChangesAsync();
                        // Mapping data to ApplicationUser
                        ApplicationUser newUser = new ApplicationUser
                        {
                            UserName = student.Email,
                            Email = student.Email,
                            StudentId = newStudent.Id,
                            Active = newStudent.Active,
                            Deleted = newStudent.Deleted,                         
                            FullName = $"{newStudent.FirstName} {newStudent.LastName}"

                        };
                        var result = await _userManager.CreateAsync(newUser, newStudent.Password);
                        if (result.Succeeded)
                        {
                            await _signInManager.SignInAsync(newUser, isPersistent: false);
                            TempData["success"] = "You have successfully registered";
                            return RedirectToAction("login","account");
                        }                     
                    }
                    catch (Exception)
                    {
                       // transaction.Rollback();
                        throw;
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "User reg# or email already exist please enter new details");
                }
            }
            else
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    ModelState.AddModelError(string.Empty, error.ErrorMessage);                    
                }
            }
            return View(student);
        }
       
        public async Task< IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var students = _context.Students.FirstOrDefault(c => c.Id == id);
            if (students == null)
            {
                return NotFound();
            }
            var user = await _userManager.GetUserAsync(User);
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                   
                    var registered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true).Count();
                    var Unregistered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false).Count();
                    var TotalStudent = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").Count();
                    ViewBag.RegisteredCount = registered;
                    ViewBag.NotRegisteredCount = Unregistered;
                    ViewBag.Allstudents = TotalStudent;
                   
                }
                else
                {
                    var student = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Id == user.StudentId).ToList();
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
                }                
            }
            return View(students);
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var student = _context.Students
           .Where(c => c.Id == id)
           .Select(c => new Student
           {
               LastName = c.LastName,
               FirstName = c.FirstName,
               StudentRegNo = c.StudentRegNo,
               Email = c.Email,
               Password =c.Password,
               Active =c.Active
           })
           .FirstOrDefault();
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            bool nameExists = _context.Students.Any(f => f.Email == student.Email || f.StudentRegNo == student.StudentRegNo);
            if (ModelState.IsValid)
            {               
                if (nameExists)
                {
                    ModelState.AddModelError("Details", "User details already exists. Please enter a new details.");
                    return View(student);
                }
                var existingStudent = _context.Students.FirstOrDefault(s => s.Id == student.Id);
                if (existingStudent == null)
                {
                    return NotFound();
                }
                existingStudent.LastName = student.LastName;
                existingStudent.LastName = student.FirstName;
                existingStudent.StudentRegNo = student.StudentRegNo;
                existingStudent.Email = student.Email;
                existingStudent.Active = student.Active;
                //_context.Students.Add(existingStudent);
                _context.SaveChangesAsync();
                var user = _context.Users.FirstOrDefault(u => u.StudentId == existingStudent.Id);
                if (user != null)
                {
                    user.FullName = $"{existingStudent.FirstName} {existingStudent.LastName}";
                    //_context.Users.Update(user);
                    _context.SaveChanges();
                }
                TempData["success"] = "Data successfully updated";                
                return RedirectToAction(nameof(Index));                        
            }           
            return View(student);
        }
		#region API Call
        public async Task<IActionResult> getall()
		{
            var user = await _userManager.GetUserAsync(User);
            var numberOfDaysLeft = DueDateHelper.GetNumberOfDaysLeft(_context);
            ViewBag.NumberOfDaysLeft = numberOfDaysLeft;
            if (User.Identity.IsAuthenticated)
            {
                if (user.Email == "admin@gmail.com")
                {
                    var stu = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").ToList();
                    var registered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == true).Count();
                    var Unregistered = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com" && x.StudentStatus == false).Count();
                    var TotalStudent = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Email != "admin@gmail.com").Count();
                    ViewBag.RegisteredCount = registered;
                    ViewBag.NotRegisteredCount = Unregistered;
                    ViewBag.Allstudents = TotalStudent;
                    return Json(new { data = stu });
                }
                else
                {
                    var student = _context.Students.Where(x => x.Deleted == false && x.Active == true && x.Id == user.StudentId).ToList();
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
                    return Json(new { data = student });
                }
            }
            else
            {
                return RedirectToAction("Login", "Student");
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
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                student.Deleted = true;
                _context.Students.Update(student);               
                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.StudentId == id);
                if (user != null)
                {
                    // Set Deleted property to true for the user in the AspNetUsers table
                    user.Deleted = true;
                    await _userManager.UpdateAsync(user);
                }
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Data deleted Successfully" });
            }
            return Json(new { success = false, message = "Error while deleting" });
        }
		#endregion
	}
}
