using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class Saving : BaseEntity
    { 
        public int StudentId { get; set; }
        public bool Deleted { get; set; }
        [DisplayName("Amount RTG")]
        public decimal FundAmountInRTG { get; set; }
        [DisplayName("Amount USD")]
        public decimal FundAmoutInUSD { get; set; }       

    }
}
