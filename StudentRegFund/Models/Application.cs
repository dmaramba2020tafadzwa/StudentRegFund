using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
    public class Application :BaseEntity
    {
        public int StudentId { get; set; }
        public int InstitutionId { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime RegistrationDeadline { get; set; }
        public bool TimelineDetection { get; set; }
        [ForeignKey("InstitutionId")]
        public virtual FinancialInstitution Institution { get; set; }
        [ForeignKey("StudentId")]
        public virtual Student Student { get; set; }
    }
}
