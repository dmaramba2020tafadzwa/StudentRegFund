using Microsoft.AspNetCore.Mvc;
using StudentRegFund.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;


namespace StudentRegFund.Models
{ 
    public class Student : BaseEntity
    {
        [Required]
        [Display(Name ="Reg Number")]
        [RegularExpression(@"^[Rr]\d{6}$", ErrorMessage = "The registration number must start with 'R' or 'r' followed by 6 digits.")]
        public string StudentRegNo { get; set; }
        [Required]      
        [EmailAddress]
        [Remote(action: "IsEmailInUse", controller: "Student")]
        //[ValidEmailDomain(allowedDomain: "students.com",
        //ErrorMessage = "Email domain must be @students.com")]
        public string Email { get; set; }       
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$",
            ErrorMessage = "The password must be at least 6 characters long and contain a mix of letters and digits.")]
        public string Password { get; set; }
        [NotMapped]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password",
            ErrorMessage = "Password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        [Display(Name = "Last Name")]
        public string LastName { get; set; }       
        public string Level { get; set; }
        [Display(Name = "Status")]
        public bool StudentStatus { get; set; }
        public DateTime DateJoined { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
    }
}
