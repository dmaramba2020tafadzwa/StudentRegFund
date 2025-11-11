using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.ViewModel
{
	public class PaymentRecordViewModel
	{
		public int Id { get; set; }
		 public string FullName { get; set; }
		public string regNo { get; set; }
		public decimal Amount { get; set; }
		public DateTime DataeofPyament { get; set; }
		public int EcocashNumber { get; set; }
		public string BankAccount { get; set; }
	}
}
