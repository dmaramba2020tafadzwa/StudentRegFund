using StudentRegFund.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.ViewModel
{
    public class TransctionSavingsViews
    {
        public Saving  Savings { get; set; }
        public Transaction Transction { get; set; }
        public RequiredRegirationAmount RequiredRegirationAmount { get; set; }
    }
}
