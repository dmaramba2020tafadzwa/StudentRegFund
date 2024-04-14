using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class LoanApplication : BaseEntity
    {
        public int StudentId { get; set; }
        public int FinancialInstitutionId { get; set; }
        public bool Deleted { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public  string HomeAddress { get; set; }
        public string NextOfKin { get; set; }
        public string Reason { get; set; }
        public decimal Amount { get; set; }
        public FinancialInstitution FinancialInstitutions { get; set; }
    }
}
