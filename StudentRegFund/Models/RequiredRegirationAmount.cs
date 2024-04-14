using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class RequiredRegirationAmount : BaseEntity
    {
        public int StudentId { get; set; }
        public bool Deleted { get; set; }
        public decimal RequiredRegAmount { get; set; }
        [ForeignKey("StudentId")]
        public virtual Student Student { get; set; }
    }
}
