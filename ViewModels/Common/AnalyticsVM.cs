using System;
using System.Collections.Generic;

namespace ViewModels.Common
{
    public class AgentPerformanceVM
    {
        public long AgentId { get; set; }
        public string AgentName { get; set; }
        public int TotalConversations { get; set; }
        public int ResolvedConversations { get; set; }
        public int ActiveConversations { get; set; }
        public double AvgFirstResponseMinutes { get; set; }
        public double AvgResolutionMinutes { get; set; }
        public double CsatAverage { get; set; }
        public int CsatCount { get; set; }
    }

    public class ConversationTrendVM
    {
        public string Date { get; set; }
        public int NewConversations { get; set; }
        public int ResolvedConversations { get; set; }
    }

    public class TagReportVM
    {
        public long TagId { get; set; }
        public string TagName { get; set; }
        public string TagColor { get; set; }
        public int Count { get; set; }
    }

    public class ChannelReportVM
    {
        public string Channel { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class DashboardSummaryVM
    {
        public int TotalConversations { get; set; }
        public int ActiveConversations { get; set; }
        public int ResolvedConversations { get; set; }
        public int UnassignedConversations { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalAgents { get; set; }
        public double AvgCsat { get; set; }
        public double AvgResolutionMinutes { get; set; }
        public List<ConversationTrendVM> Last30DaysTrend { get; set; }
        public List<ChannelReportVM> ChannelBreakdown { get; set; }
    }

    public class HourlyVolumeVM
    {
        public int Hour { get; set; }
        public int Count { get; set; }
    }

    public class ExportRequestVM
    {
        public string ReportType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string FileFormat { get; set; }
    }
}
