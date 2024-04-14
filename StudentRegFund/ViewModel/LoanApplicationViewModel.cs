using StudentRegFund.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.ViewModel
{
    public class LoanApplicationViewModel
    {
        public int Id { get; set; }
        public string RegNumber { get; set; }        
        public string HomeAddress { get; set; }
        public string NextOfKin { get; set; }
        public string Reason { get; set; }
        public decimal Amount { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public FinancialInstitution FinancialInstitutions { get; set; }
    }
}
