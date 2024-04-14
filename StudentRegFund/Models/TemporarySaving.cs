using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class TemporarySaving : BaseEntity
    {
        public int StudentId { get; set; }
        public decimal Amount { get; set; } 
    }
}
