using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.ViewModel
{
    public class TransactionViewModel
    {
        public int Id { get; set; }
        public string Regnumber { get; set; }
        public string FullName { get; set; }
        public string Level { get; set; }
        public string Email { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

    }
}
