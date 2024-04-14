using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Models
{
	public class PaymentCategory : BaseEntity
	{
	 public  string PaymentMethod { get; set; }
	public string Image { get; set; }
	 public bool IsActive { get; set; }
	public bool IsDelete { get; set; }
	}
}
