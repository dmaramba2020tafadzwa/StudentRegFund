using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.ViewModel
{
	public class AddBankPaymentViewModel
    {             
        public decimal Amount { get; set; }       
        [Required]
        public string BankAccount { get; set; }      
    
    }
}
