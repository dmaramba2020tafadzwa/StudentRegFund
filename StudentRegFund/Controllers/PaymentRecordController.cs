using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Controllers
{
    public class PaymentRecordController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
