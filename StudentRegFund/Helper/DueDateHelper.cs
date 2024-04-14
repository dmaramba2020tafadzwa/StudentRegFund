using StudentRegFund.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Helper
{
    public static class DueDateHelper
    {
        public static string GetNumberOfDaysLeft(OnlineApplicationDbContext context)
        {
            var userDueDate = context.Duedates
                .Where(d => d.IsDeleted == false && d.Id == 1)
                .Select(d => d.SetDueDate)
                .FirstOrDefault();
            var currentDate = DateTime.Now.Date;
            var dueDate = userDueDate.Date;
            if (dueDate < currentDate)
            {
                return "<span style='background-color: yellow; font-size: smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>Registration closed</span>";
            }
            else
            {
                var daysLeft = (dueDate - currentDate).Days;
              
                return $"<span style='background-color: green; font-size: smaller;border-radius: 10px; padding: 5px; font-family: 'Arial', sans-serif;'>{daysLeft} day{(daysLeft != 1 ? "s" : "")} left</span>";
            }
        }
    }
}
