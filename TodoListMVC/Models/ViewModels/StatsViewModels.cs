using System;
using System.Collections.Generic;
using System.Linq;
using TodoListMVC.Helpers;

namespace TodoListMVC.Models.ViewModels
{
    // Thống kê năng suất (gói Pro)
    public class StatsViewModel
    {
        public bool Locked { get; set; }

        public int DoneThisWeek { get; set; }
        public int DoneLastWeek { get; set; }
        public int OverdueCount { get; set; }

        // Việc có hạn đã xong trong 30 ngày gần nhất và số việc xong trước hạn
        public int DoneWithDue30 { get; set; }
        public int OnTime30 { get; set; }

        // Số việc hoàn thành của 8 tuần gần nhất (tuần cuối là tuần này)
        public List<WeekCount> Weeks { get; set; }

        public List<CategorySummary> Categories { get; set; }

        // Việc chưa xong theo mức ưu tiên (Cao, Trung bình, Thấp)
        public List<KeyValuePair<string, int>> OpenByPriority { get; set; }

        public int OnTimePercent
        {
            get { return DisplayHelper.Percent(OnTime30, DoneWithDue30); }
        }

        public int WeekChange
        {
            get { return DoneThisWeek - DoneLastWeek; }
        }

        public double AveragePerWeek
        {
            get { return Weeks == null || Weeks.Count == 0 ? 0 : Math.Round(Weeks.Average(w => w.Count), 1); }
        }

        public int MaxWeek
        {
            get { return Weeks == null || Weeks.Count == 0 ? 0 : Weeks.Max(w => w.Count); }
        }
    }

    public class WeekCount
    {
        public DateTime Start { get; set; }
        public int Count { get; set; }
        public bool IsCurrent { get; set; }

        public string Label
        {
            get { return Start.ToString("dd/MM"); }
        }
    }
}
