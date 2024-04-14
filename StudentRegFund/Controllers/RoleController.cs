using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentRegFund.Data;
using StudentRegFund.Models;
using StudentRegFund.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Controllers
{
    [Area("Admin")]
    public class RoleController : Controller
    {
        RoleManager<IdentityRole> _roleManager;
        UserManager<IdentityUser> _userManager;
        OnlineApplicationDbContext _db;
        public RoleController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager, OnlineApplicationDbContext db)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            db = _db;
        }
        public IActionResult Index()
        {
          
                var roles = _roleManager.Roles;
                return View(roles); 
            //}
            //else
            //{
            //    // Handle the case where _roleManager is null
            //    // You can assign an empty list or display an error message
            //    ViewBag.NoRoles ="No Role Created";
            //}            
        }
        public  IActionResult CreateRole()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateRole(CreateRoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                IdentityRole role = new IdentityRole
                {
                    Name = model.RoleName
               };
                IdentityResult result = await _roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    TempData["save"] = "Role has been saved successfully";
                    return RedirectToAction(nameof(Index));
                }

                foreach (IdentityError error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }       
            
            //var isExist = await _roleManager.RoleExistsAsync(role.Name);
            //if (isExist)
            //{
            //    ViewBag.mgs = "This role is aldeady exist";
            //    ViewBag.name = name;
            //    return View();
            //}
           
            return View(model);
        }
        public async Task<IActionResult> Edit(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            ViewBag.id = role.Id;
            ViewBag.name = role.Name;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Edit(string id, string name)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            role.Name = name;
            var isExist = await _roleManager.RoleExistsAsync(role.Name);
            if (isExist)
            {
                ViewBag.mgs = "This role is aldeady exist";
                ViewBag.name = name;
                return View();
            }
            var result = await _roleManager.UpdateAsync(role);
            if (result.Succeeded)
            {
                TempData["save"] = "Role has been updated successfully";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            ViewBag.id = role.Id;
            ViewBag.name = role.Name;
            return View();
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            var result = await _roleManager.DeleteAsync(role);
            if (result.Succeeded)
            {
                TempData["delete"] = "Role has been deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }
       

        //[HttpPost]
        ////public async Task<IActionResult> Assign(RoleUserVm roleUser)
        //{
        //    var user = _db.ApplicationUsers.FirstOrDefault(c => c.Id == roleUser.UserId);
        //    var isCheckRoleAssign = await _userManager.IsInRoleAsync(user, roleUser.RoleId);
        //    if (isCheckRoleAssign)
        //    {
        //        ViewBag.mgs = "This user already assign this role.";
        //        ViewData["UserId"] = new SelectList(_db.ApplicationUsers.Where(f => f.LockoutEnd < DateTime.Now || f.LockoutEnd == null).ToList(), "Id", "UserName");
        //        ViewData["RoleId"] = new SelectList(_roleManager.Roles.ToList(), "Name", "Name");
        //        return View();
        //    }
        //    var role = await _userManager.AddToRoleAsync(user, roleUser.RoleId);
        //    if (role.Succeeded)
        //    {
        //        TempData["save"] = "User Role assigned.";
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View();
        //}

        //public ActionResult AssignUserRole()
        //{
        //    var result = from ur in _db.UserRoles
        //                 join r in _db.Roles on ur.RoleId equals r.Id
        //                 join a in _db.ApplicationUsers on ur.UserId equals a.Id
        //                 select new UserRoleMaping()
        //                 {
        //                     UserId = ur.UserId,
        //                     RoleId = ur.RoleId,
        //                     UserName = a.UserName,
        //                     RoleName = r.Name
        //                 };
        //    ViewBag.UserRoles = result;
        //    return View();
        //}

    }

}
