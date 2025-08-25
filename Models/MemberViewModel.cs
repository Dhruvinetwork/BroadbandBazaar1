using System;
using System.Collections.Generic;

namespace BroadbandBazaar.Models
{
    // -------------------------
    // Existing ViewModels
    // -------------------------

    public class LeadViewModel
    {
        public int LeadId { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string PinCode { get; set; }
        public string AreaName { get; set; }
        public string Email { get; set; }
        public string Location { get; set; }
        public string ServiceType { get; set; }
        public string Status { get; set; }
        public bool IsVerified { get; set; }
        public int? OperatorId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public List<Lead> Leads { get; set; }
    }

    public class OperatorViewModel
    {
        public int? OperatorId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Location { get; set; }
        //public string Status { get; set; }
        public DateTime? JoinDate { get; set; }
        public bool IsVerified { get; set; }
        public bool IsActive { get; set; }
    }
    public class LocationViewModel
    {
        public int? OperatorId { get; set; }
        public int LocationId { get; set; }
        public string AreaName { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PinCode { get; set; }
        public string Status { get; set; }
    }

    public class BalanceViewModel
    {
        public int? OperatorId { get; set; }
        public int BalanceId { get; set; }
        public decimal Balance { get; set; }
        public DateTime? LastUpdate { get; set; } // could be DateTime if DB supports
    }

    public class ServiceViewModel
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string Status { get; set; }
        public int? OperatorId { get; set; }
        public string ServiceType { get; set; }
        public string Details { get; set; }
        public string Area { get; set; }
        public Nullable<decimal> Rating { get; set; }
    }
    public class ServiceComparisonViewModel
    {
        public int ServiceId { get; set; }
        public int? OperatorId { get; set; }
        public string Speed { get; set; }     // e.g., "100 Mbps"
        public int Price { get; set; }
        public int Validity { get; set; }  // e.g., "30 days"
        public string ServiceName { get; set; }
        // Ratings
        public Nullable<decimal> Rating { get; set; } // e.g., 4.3 out of 5
        public int TotalReviews { get; set; }
    }
    public class ReportViewModel
    {
        public int Id { get; set; }
        public int? OperatorId { get; set; }
        public string Title { get; set; }
        public string GeneratedBy { get; set; }
        public Nullable<System.DateTime> GeneratedOn { get; set; }  
        public string ReportType { get; set; }
        public string Data { get; set; }
    }

    public class MemberViewModel
    {
        public int MemberId { get; set; }
        public int? OperatorId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Area { get; set; }
        public string PinCode { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; }
        public string JoinDate { get; set; }
    }

    public class OperatorReportsViewModel
    {
        public int TotalLeads { get; set; }
        public int ClaimedLeads { get; set; }
        public int Conversions { get; set; }
        public List<InvoiceViewModel> Invoices { get; set; }
        public List<LeadHistoryViewModel> LeadHistory { get; set; }
        public List<OttReportViewModel> OttReports { get; set; }
        public List<DishTvReportViewModel> DishTvReports { get; set; }
    }
    public class DetailViewModel
    {
        public int DetailId { get; set; }
        public int? OperatorId { get; set; }
        public string Address { get; set; }
        public int? NoOfMembers { get; set; }
        public string CompanyName { get; set; }
        public string GSTNumber { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }
        public string Website { get; set; }
        public DateTime? LastUpdate { get; set; }
        public string OperatorName { get; set; }
    }
    public class InvoiceViewModel
    {
        public string InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
    }

    public class LeadHistoryViewModel
    {
        public int LeadId { get; set; }
        public string Status { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class OttReportViewModel
    {
        public string Subscription { get; set; }
        public decimal Recharge { get; set; }
    }

    public class DishTvReportViewModel
    {
        public string Subscription { get; set; }
        public decimal Recharge { get; set; }
    }


}
