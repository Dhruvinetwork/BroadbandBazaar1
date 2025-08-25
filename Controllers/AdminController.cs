using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using BroadbandBazaar.Models;

namespace BroadbandBazaar.Controllers
{
    public class AdminController : Controller
    {
        private BroadBandBazaarDBEntities db = new BroadBandBazaarDBEntities();

        // GET: /Admin/Dashboard
        public ActionResult Dashboard()
        {
            var model = new AdminDashboardViewModel
            {
                Leads = db.Leads.Select(l => new LeadViewModel
                {
                    LeadId = l.LeadId,
                    Name = l.Name,
                    Mobile = l.Mobile,
                    PinCode = l.PinCode,
                    ServiceType = l.ServiceType,
                    Status = l.Status,
                    OperatorId = l.OperatorId ?? 0
                }).ToList(),

                Operators = db.Operators.Select(o => new OperatorViewModel
                {
                    OperatorId = o.OperatorId,
                    Name = o.Name,
                    Mobile = o.Mobile,
                    Location = o.Location,
                    JoinDate = o.JoinDate,
                    IsActive = o.IsActive 
                }).ToList(),

                Members = db.Members.Select(m => new MemberViewModel
                {
                    MemberId = m.MemberId,
                    Name = m.Name,
                    Email = m.Email,
                    Mobile = m.Mobile,
                    IsActive = m.IsActive,
                    OperatorId = m.OperatorId
                }).ToList(),

                Locations = db.Locations.Select(a => new LocationViewModel
                {
                    OperatorId = a.OperatorId,
                    LocationId = a.LocationId,
                    AreaName = a.AreaName,
                    City = a.City,
                    State = a.State,
                    PinCode = a.PinCode,
                    Status = a.Status
                }).ToList(),

                Balances = db.Balances1.Select(b => new BalanceViewModel
                {
                    BalanceId = b.BalanceId,
                    Balance = b.Balance ?? 0,
                    OperatorId = b.OperatorId ?? 0,
                    LastUpdate = b.LastUpdate
                }).ToList(),

                Services = db.Services.Select(s => new ServiceViewModel
                {
                    ServiceType = s.ServiceType,
                    ServiceName = s.ServiceName,
                    Details = s.Details,
                    Rating = s.Rating,
                    Area = s.Area
                }).ToList(),

                Reports = db.Reports.Select(r => new ReportViewModel
                {
                    Id = r.Id,
                    Title = r.Title,
                    GeneratedOn = r.GeneratedOn,
                    GeneratedBy = r.GeneratedBy,
                    ReportType = r.ReportType,
                    Data = r.Data,
                    OperatorId = r.OperatorId
                }).ToList()
            };

            // =====================
            // Dashboard Summaries
            // =====================
            ViewBag.TotalLeads = model.Leads.Count();
            ViewBag.TotalOperators = model.Operators.Count();
            ViewBag.TotalMembers = model.Members.Count();
            ViewBag.TotalLocations = model.Locations.Count();
            ViewBag.TotalBalance = model.Balances.Sum(b => b.Balance);
            ViewBag.TotalServices = model.Services.Count();
            ViewBag.TotalReports = model.Reports.Count();

            // Lead Status Breakdown
            ViewBag.ClaimedLeads = model.Leads.Count(l => l.Status == "Claimed");
            ViewBag.UnclaimedLeads = model.Leads.Count(l => l.Status == "Unclaimed");
            ViewBag.OtherLeads = model.Leads.Count(l => l.Status != "Claimed" && l.Status != "Unclaimed");

            // Operator Breakdown
            ViewBag.ActiveOperators = model.Operators.Count(o => o.IsActive);
            ViewBag.InactiveOperators = model.Operators.Count(o => !o.IsActive);

            return View(model);
        }

        // ======================
        //  Individual Sections
        // ======================
        public ActionResult Leads(string serviceType, string pinCode, string status, int page = 1)
        {
            int pageSize = 20;
            var query = db.Leads.AsQueryable();

            if (!string.IsNullOrEmpty(serviceType))
                query = query.Where(l => l.ServiceType == serviceType);
            if (!string.IsNullOrEmpty(pinCode))
                query = query.Where(l => l.PinCode == pinCode);
            if (!string.IsNullOrEmpty(status))
                query = query.Where(l => l.Status == status);

            int totalCount = query.Count();

            var leads = query.OrderByDescending(l => l.CreatedAt)
                             .Skip((page - 1) * pageSize)
                             .Take(pageSize)
                             .Select(l => new LeadViewModel
                             {
                                 LeadId = l.LeadId,
                                 Name = l.Name,
                                 Mobile = l.Mobile,
                                 PinCode = l.PinCode,
                                 AreaName = l.AreaName,
                                 Email = l.Email,
                                 Location = l.Location,
                                 ServiceType = l.ServiceType,
                                 Status = l.Status,
                                 IsVerified = l.IsVerified ?? false,
                                 OperatorId = l.OperatorId,
                                 CreatedAt = l.CreatedAt
                             }).ToList();

            var vm = new AdminLeadFilterViewModel
            {
                ServiceType = serviceType,
                PinCode = pinCode,
                Status = status,
                Page = page,
                PageSize = pageSize,
                Leads = leads,
                TotalCount = totalCount
            };

            return View(vm); // ✅ strongly typed to AdminLeadFilterViewModel
        }



        // ======================
        //  Operators
        // ======================
        public ActionResult Operators(string name = null, string mobile = null, bool? isActive = null, int page = 1, int pageSize = 10)
        {
            var query = db.Operators.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(o => o.Name.Contains(name));

            if (!string.IsNullOrEmpty(mobile))
                query = query.Where(o => o.Mobile.Contains(mobile));

            if (isActive.HasValue)
                query = query.Where(o => o.IsActive == isActive.Value);

            var totalCount = query.Count();

            var operators = query
                .OrderByDescending(o => o.JoinDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OperatorViewModel
                {
                    OperatorId = o.OperatorId,
                    Name = o.Name,
                    Mobile = o.Mobile,
                    Location = o.Location,
                    JoinDate = o.JoinDate,
                    IsActive = o.IsActive
                }).ToList();

            var model = new AdminOperatorFilterViewModel
            {
                Name = name,
                Mobile = mobile,
                IsActive = isActive,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Operators = operators
            };

            return View(model);
        }

        // ======================
        //  Members
        // ======================
        public ActionResult Members(string name = null, bool? isActive = null, int page = 1, int pageSize = 10)
        {
            var query = db.Members.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(m => m.Name.Contains(name));

            if (isActive.HasValue)
                query = query.Where(m => m.IsActive == isActive.Value);

            var totalCount = query.Count();

            var members = query
                .OrderByDescending(m => m.MemberId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new MemberViewModel
                {
                    MemberId = m.MemberId,
                    Name = m.Name,
                    Email = m.Email,
                    Mobile = m.Mobile,
                    IsActive = m.IsActive,
                    OperatorId = m.OperatorId
                }).ToList();

            var model = new AdminMemberFilterViewModel
            {
                Name = name,
                IsActive = isActive ?? false,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Members = members
            };

            return View(model);
        }

        // ======================
        //  Locations
        // ======================
        public ActionResult Locations(string city = null, string state = null, int page = 1, int pageSize = 10)
        {
            var query = db.Locations.AsQueryable();

            if (!string.IsNullOrEmpty(city))
                query = query.Where(l => l.City.Contains(city));

            if (!string.IsNullOrEmpty(state))
                query = query.Where(l => l.State.Contains(state));

            var totalCount = query.Count();

            var locations = query
                .OrderBy(l => l.City)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList(); // <-- Return List<Location> instead of List<LocationViewModel>

            // Replace this block in the Locations action method:

            var ServiceComparisons = db.Services
                .Select(p => new ServiceComparisonViewModel
                {
                    ServiceId = p.ServiceId,
                    OperatorId = p.OperatorId,
                    ServiceName = p.ServiceName,
                    Speed = p.Speed,
                    Price = (int)(p.Price),
                    Validity = p.Validity,
                    // Average rating
                    Rating = p.Rating.HasValue ? (decimal)p.Rating.Value : 0,
                    // Total reviews
                    TotalReviews = p.Rating.HasValue ? 1 : 0
                }).ToList();

            var model = new AdminLocationFilterViewModel
            {
                City = city,
                State = state,
                //Status = Status,
                //PinCode = PinCode,
                //AreaName = AreaName,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Locations = locations,
                ServiceComparisons = ServiceComparisons
            };
            return View(model);
        }

        // ======================
        //  Balances
        // ======================
        public ActionResult Balances(int? operatorId = null, int page = 1, int pageSize = 10)
        {
            var query = db.Balances1.AsQueryable();

            if (operatorId.HasValue)
                query = query.Where(b => b.OperatorId == operatorId.Value);

            var totalCount = query.Count();

            var balances = query
                .OrderByDescending(b => b.LastUpdate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BalanceViewModel
                {
                    BalanceId = b.BalanceId,
                    Balance = b.Balance ?? 0,
                    OperatorId = b.OperatorId ?? 0,
                    LastUpdate = b.LastUpdate       
                }).ToList();

            var model = new AdminBalanceFilterViewModel
            {
                OperatorId = operatorId,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Balances = balances
            };

            return View(model); // Create Views\Admin\Balances.cshtml for this
        }

        // ======================
        //  Services
        // ======================
        public ActionResult Services(string serviceType = null, string planName = null, int page = 1, int pageSize = 10)
        {
            var query = db.Services.AsQueryable();

            if (!string.IsNullOrEmpty(serviceType))
                query = query.Where(s => s.ServiceType.Contains(serviceType));

            if (!string.IsNullOrEmpty(planName))
                query = query.Where(s => s.ServiceName.Contains(planName));

            var totalCount = query.Count();

            var services = query
                .OrderBy(s => s.ServiceName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new ServiceViewModel
                {
                    ServiceId = s.ServiceId,
                    ServiceName = s.ServiceName,
                    Description = s.Description,
                    Price = (int)(s.Price),
                    Status = s.Status,
                    OperatorId = s.OperatorId,
                    ServiceType = s.ServiceType,
                    Rating = s.Rating,
                    Details = s.Details,
                    Area = s.Area
                }).ToList();

            var model = new AdminServiceFilterViewModel
            {
                ServiceType = serviceType,
                PlanName = planName,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Services = services
            };

            return View(model);
        }

        // ======================
        //  Reports
        // ======================
        public ActionResult Reports(string reportType = null, int page = 1, int pageSize = 10)
        {
            var query = db.Reports.AsQueryable();

            if (!string.IsNullOrEmpty(reportType))
                query = query.Where(r => r.ReportType == reportType);

            var totalCount = query.Count();

            var reports = query
                .OrderByDescending(r => r.GeneratedOn)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new ReportViewModel
                {
                    Id = r.Id,
                    Title = r.Title,
                    GeneratedOn = r.GeneratedOn,
                    GeneratedBy = r.GeneratedBy,
                    ReportType = r.ReportType,
                    Data = r.Data,
                    OperatorId = r.OperatorId
                }).ToList();

            var model = new AdminReportFilterViewModel
            {
                ReportType = reportType,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Reports = reports
            };

            return View(model);
        }


        // ======================
        //  Details
        // ======================
        public ActionResult Details(int? operatorId = null, string companyName = null, int page = 1, int pageSize = 10)
        {
            var query = db.Details.AsQueryable();

            if (operatorId.HasValue)
                query = query.Where(d => d.OperatorId == operatorId.Value);

            if (!string.IsNullOrEmpty(companyName))
                query = query.Where(d => d.CompanyName.Contains(companyName));

            var totalCount = query.Count();

            var details = query
                .OrderByDescending(d => d.LastUpdate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new DetailViewModel
                {
                    DetailId = d.DetailId,
                    OperatorId = d.OperatorId,
                    Address = d.Address,
                    NoOfMembers = d.NoOfMembers,
                    CompanyName = d.CompanyName,
                    GSTNumber = d.GSTNumber,
                    ContactEmail = d.ContactEmail,
                    ContactPhone = d.ContactPhone,
                    Website = d.Website,
                    LastUpdate = d.LastUpdate,
                    OperatorName = d.Operator.Name
                }).ToList();

            var model = new AdminDetailFilterViewModel
            {
                OperatorId = operatorId,
                CompanyName = companyName,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Details = details
            };

            return View(model); // Create Views\Admin\Details.cshtml for this
        }
    }
}
