using System;
using System.Collections.Generic;

namespace BroadbandBazaar.Models
{
    public class AdminDashboardViewModel
    {
        public long TotalLeads { get; set; }
        public long CompletedConnections { get; set; }
        public long PendingConnections { get; set; }
        public long TotalOperators { get; set; }
        public long TotalMembers { get; set; }
        public long TotalAreas { get; set; }
        public decimal TotalBalance { get; set; }
        public long TotalServices { get; set; }
        public long TotalStates { get; set; }
        public long TotalCities { get; set; }

        public IEnumerable<LeadViewModel> Leads { get; set; }
        public IEnumerable<OperatorViewModel> Operators { get; set; }
        public IEnumerable<MemberViewModel> Members { get; set; }
        public IEnumerable<LocationViewModel> Locations { get; set; }
        public IEnumerable<BalanceViewModel> Balances { get; set; }
        public IEnumerable<ServiceViewModel> Services { get; set; }
        public IEnumerable<ReportViewModel> Reports { get; set; }
        public IEnumerable<DetailViewModel> Details { get; set; }
    }

    // -------------------------
    // WRAPPER FILTER VIEWMODELS
    // -------------------------

    public class AdminLeadFilterViewModel
    {
        public string ServiceType { get; set; }
        public string PinCode { get; set; }
        public string Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalCount { get; set; }
        //public List<Lead> Leads { get; set; }
        public List<LeadViewModel> Leads { get; set; } = new List<LeadViewModel>();
        
    }
    public class AdminOperatorFilterViewModel
    {
        public string Name { get; set; }
        public string Mobile { get; set; }
        public bool? IsActive { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        public List<OperatorViewModel> Operators { get; set; }
    }

    public class AdminMemberFilterViewModel
    {
        public string Name { get; set; }
        public bool? IsActive { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        public List<MemberViewModel> Members { get; set; }
    }

    public class AdminLocationFilterViewModel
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

    public class AdminBalanceFilterViewModel
    {
        public int? OperatorId { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public string CompanyName { get; set; }
        public List<DetailViewModel> Details { get; set; }
        public List<BalanceViewModel> Balances { get; set; }
    }

    public class AdminServiceFilterViewModel
    {
        public string ServiceType { get; set; }
        public string PlanName { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        public List<ServiceViewModel> Services { get; set; }
    }

    public class AdminReportFilterViewModel
    {
        public string ReportType { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        public List<ReportViewModel> Reports { get; set; }
    }
    public class AdminDetailFilterViewModel
    {
        public int? OperatorId { get; set; }
        public string CompanyName { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public List<DetailViewModel> Details { get; set; }
    }
}
