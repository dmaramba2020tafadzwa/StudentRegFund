using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class Duedate: BaseEntity
    {      
        public int NumberOfDayLeft { get; set; }
        public DateTime SetDueDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
