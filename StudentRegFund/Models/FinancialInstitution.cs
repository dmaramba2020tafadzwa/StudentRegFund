using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class FinancialInstitution : BaseEntity
    {
       // [Required]
        public string Name { get; set; }
        public bool Deleted { get; set; }
        public bool  FinancialAidCapability { get; set; }
    }
}
