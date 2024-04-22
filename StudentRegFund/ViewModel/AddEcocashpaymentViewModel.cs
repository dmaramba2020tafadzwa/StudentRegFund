using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.ViewModel
{
	public class AddEcocashpaymentViewModel
	{    
       
        public decimal Amount { get; set; }
        public bool IsEquivalentToReAmount { get; set; }     
        public int EcocashNumber { get; set; }
        public bool IsActive { get; set; }
        public bool Deleted { get; set; }
    }
}
