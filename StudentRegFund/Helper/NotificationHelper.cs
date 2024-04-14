using Microsoft.AspNetCore.Identity;
using StudentRegFund.Data;
using StudentRegFund.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRegFund.Helper
{
    public static class NotificationHelper
    {
        public static async Task<(int TotalNotification, List<Alert> Notifications)> GetNotifications(UserManager<ApplicationUser> userManager, OnlineApplicationDbContext context, string userEmail)
        {
            var user = await userManager.FindByEmailAsync(userEmail);
            var isRegistered = context.Students.Any(s => s.StudentStatus == false);
            var notifications = context.Alerts.Where(s => !s.IsDeleted && s.Active).ToList();
            if (isRegistered && user.Email != "admin@gmail.com")
            {
                var totalNotification = notifications.Count;
                return (totalNotification, notifications);
            }
            return (0, notifications);
        }
    }
}
