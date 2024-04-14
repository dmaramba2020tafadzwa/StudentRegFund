using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.ViewModel
{
    public class SavingViewModel 
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public decimal FundAmountInRTG { get; set; }
        public decimal FundAmountInUSD
        {
            get; set;
        }
        [DisplayName("Total Balance")]
        public decimal TotalBalance => (FundAmountInUSD * 1000) + FundAmountInRTG;

    }
}
