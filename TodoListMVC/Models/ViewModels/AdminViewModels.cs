using System;
using System.Collections.Generic;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalAccounts { get; set; }
        public int AdminAccounts { get; set; }
        public int LockedAccounts { get; set; }
        public int NewAccounts7Days { get; set; }
        public int TotalTodos { get; set; }
        public int DoneTodos { get; set; }
        public int OverdueTodos { get; set; }
        public List<Account> NewestAccounts { get; set; }

        // Cửa hàng
        public int PendingOrders { get; set; }
        public int ShippingOrders { get; set; }
        public decimal Revenue { get; set; }
        public int DeliveredOrders { get; set; }
        public int ActiveProducts { get; set; }
        public int OutOfStockProducts { get; set; }
        public List<ShopOrder> NewestOrders { get; set; }

        // Dịch vụ
        public int ProAccounts { get; set; }
        public int PendingSubscriptions { get; set; }
        public decimal ServiceRevenue { get; set; }
        public int WaitingTickets { get; set; }
        public int PriorityTickets { get; set; }

        // Số công việc được tạo / hoàn thành trong 7 ngày gần nhất
        public List<DailyActivity> Activity { get; set; }

        public int DonePercent
        {
            get { return DisplayHelper.Percent(DoneTodos, TotalTodos); }
        }
    }

    public class DailyActivity
    {
        public DateTime Date { get; set; }
        public int Created { get; set; }
        public int Completed { get; set; }
    }

    public class AccountRow
    {
        public int AccountId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsLocked { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CategoryCount { get; set; }
        public int TodoCount { get; set; }
        public int DoneCount { get; set; }
    }

    public class AdminAccountListViewModel
    {
        public PagedList<AccountRow> Accounts { get; set; }
        public string Keyword { get; set; }

        public string Filter { get; set; }
        public int TotalCount { get; set; }
        public int LockedCount { get; set; }
        public int AdminCount { get; set; }
    }
}
