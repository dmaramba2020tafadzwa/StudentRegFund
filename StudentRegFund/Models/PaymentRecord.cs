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
        public bool Deleted { get; set; }      
        public virtual Student Student { get; set; }  
        public virtual Transaction Transaction { get; set; }
    }
}
