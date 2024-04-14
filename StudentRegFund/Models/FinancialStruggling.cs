using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class FinancialStruggling: BaseEntity
    {
        public int StudentId { get; set; }
        public bool Deleted { get; set; }
        public bool IsFinancialStruggling { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }
    }
}
