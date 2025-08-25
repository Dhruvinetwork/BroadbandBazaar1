using System.Collections.Generic;

namespace BroadbandBazaar.Models
{
    public class OperatorDashboardViewModel
    {
        public int OperatorAssignedLeads { get; set; }
        public int OperatorCompletedLeads { get; set; }
        public long OperatorTotalLeads { get; set; }
        public long OperatorPendingLeads { get; set; }
        public decimal OperatorTotalBalance { get; set; }
        public long OperatorTotalServices { get; set; }
        public long OperatorTotalAreas { get; set; }
        public long OperatorTotalMembers { get; set; }
        public long OperatorClaimedLeads { get; set; }
        public long OperatorConvertedLeads { get; set; }
        
        // Tab data
        public List<LeadViewModel> Leads { get; set; } = new List<LeadViewModel>();
        public List<MemberViewModel> Members { get; set; } = new List<MemberViewModel>();
        public List<LocationViewModel> Locations { get; set; } = new List<LocationViewModel>();
        public List<BalanceViewModel> Balances { get; set; } = new List<BalanceViewModel>();
        public List<ServiceViewModel> Services { get; set; } = new List<ServiceViewModel>();
        public List<ReportViewModel> Reports { get; set; } = new List<ReportViewModel>();
    }

    public class OperatorLeadFilterViewModel
    {
        public string ServiceType { get; set; }
        public string PinCode { get; set; }
        public string Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalCount { get; set; }
        public string SortOrder { get; set; }
        //public List<Lead> Leads { get; set; }
        public List<LeadViewModel> Leads { get; set; } = new List<LeadViewModel>();

    }
    public class OperatorMemberFilterViewModel
    {
        public string Name { get; set; }
        public bool? IsActive { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        public List<MemberViewModel> Members { get; set; }
    }

    public class OperatorLocationFilterViewModel
    {
        // 🔎 Filters
        public string City { get; set; }
        public string State { get; set; }
        public string Status { get; set; }  // "Active" or "Inactive"
        public string PinCode { get; set; }
        public string AreaName { get; set; }

        // 📄 Pagination
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        // 📍 Locations list
        public List<Location> Locations { get; set; }
        // Plan Comparisons
        public List<ServiceComparisonViewModel> ServiceComparisons { get; set; }
    }
    public class OperatorServiceFilterViewModel
    {
        public string ServiceType { get; set; }
        public string PlanName { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        public List<ServiceViewModel> Services { get; set; }
    }

    public class OperatorReportFilterViewModel
    {
        public string ReportType { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        public List<ReportViewModel> Reports { get; set; }
    }
}
