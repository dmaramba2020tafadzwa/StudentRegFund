using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class PaymentRecord :BaseEntity
    {
        public int StudentId { get; set; }
        public int TransactionId { get; set; }
        public decimal Amount { get; set; }
        public bool IsEquivalentToReAmount  { get; set; }
        public string BankAccount { get; set; }
        public int EcocashNumber { get; set; }
        public bool IsActive { get; set; }
        public bool Deleted { get; set; }     
      
    }
}
