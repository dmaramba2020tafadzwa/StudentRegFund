using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class Alert : BaseEntity
    {
        public int StudentId { get; set; }
        public string Massage { get; set; }
        public bool Active { get; set; }
        public DateTime DateTime { get; set; }
        public bool IsDeleted { get; set; }
    }
}
