using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class Transaction: BaseEntity
    { 
        public int StudentId { get; set; }
        public int MethodOfPaymentId { get; set; }
         public int SavingId { get; set; }
        public decimal Amount { get; set; }
        public bool Deleted { get; set; }
        public decimal TransactionalRate { get; set; }
        public DateTime TransactionDate { get; set; }    
       
    }
}
