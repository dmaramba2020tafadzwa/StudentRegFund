using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.ViewModel
{
	public class AddCategoryViewmodel
	{
		[Required]
		public string Category { get; set; }
		public string Image { get; set; }
	}
}
