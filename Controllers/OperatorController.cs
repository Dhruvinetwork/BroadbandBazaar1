using BroadbandBazaar.Models;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BroadbandBazaar.Controllers
{
    public class OperatorController : Controller
    {
        private BroadBandBazaarDBEntities db = new BroadBandBazaarDBEntities();
        //private BroadbandBazaarModel db = new BroadbandBazaarModel();
        private int GetCurrentOperatorId()
        {
            if (Session["OperatorId"] != null)
                return Convert.ToInt32(Session["OperatorId"]);
            throw new Exception("Operator not logged in.");
        }

        public ActionResult Dashboard()
        {
            int operatorId = Convert.ToInt32(Session["OperatorId"]);

            var model = new OperatorDashboardViewModel
            {
                OperatorAssignedLeads = db.Leads
                .Count(l => l.OperatorId == operatorId && l.Status == "Assigned"),
                OperatorCompletedLeads = db.Leads
                .Count(l => l.OperatorId == operatorId && l.Status == "Completed"),
                OperatorTotalLeads = db.Leads.Count(l => l.OperatorId == operatorId),
                OperatorClaimedLeads = db.Leads.Count(l => l.OperatorId == operatorId && l.Status == "Claimed"),
                OperatorConvertedLeads = db.Leads.Count(l => l.OperatorId == operatorId && l.Status == "Converted"),
                OperatorTotalBalance = db.Balances1.Where(b => b.OperatorId == operatorId).Sum(b => b.Balance ?? 0)
            };

            return View(model);
        }
        /*public ActionResult Leads()
        {
            int operatorId = Convert.ToInt32(Session["OperatorId"]);
            var leads = db.Leads
                .Where(l => l.OperatorId == operatorId)
                .Select(l => new LeadViewModel
                {
                    LeadId = l.LeadId,
                    Name = l.Name,
                    Mobile = l.Mobile,
                    PinCode = l.PinCode,
                    ServiceType = l.AreaName,
                    Status = l.Status,
                    OperatorId = l.OperatorId ?? 0
                })
                .ToList();

            return PartialView("_OperatorLeads", leads);
        }*/
        public ActionResult Leads(string serviceType, string pinCode, string status, int page = 1, string sortOrder = "Name")
        {
            int pageSize = 20;
            int operatorId = Convert.ToInt32(Session["OperatorId"]);
            var query = db.Leads.Where(l => l.OperatorId == operatorId);

            if (!string.IsNullOrEmpty(serviceType))
                query = query.Where(l => l.ServiceType == serviceType);
            if (!string.IsNullOrEmpty(pinCode))
                query = query.Where(l => l.PinCode == pinCode);
            if (!string.IsNullOrEmpty(status))
                query = query.Where(l => l.Status == status);

            // Sorting
            switch (sortOrder)
            {
                case "Name_desc":
                    query = query.OrderByDescending(l => l.Name);
                    break;
                case "Mobile":
                    query = query.OrderBy(l => l.Mobile);
                    break;
                case "Mobile_desc":
                    query = query.OrderByDescending(l => l.Mobile);
                    break;
                case "PinCode":
                    query = query.OrderBy(l => l.PinCode);
                    break;
                case "PinCode_desc":
                    query = query.OrderByDescending(l => l.PinCode);
                    break;
                default:
                    query = query.OrderBy(l => l.Name);
                    break;
            }

            int totalCount = query.Count();

            var leads = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LeadViewModel
                {
                    LeadId = l.LeadId,
                    Name = l.Name,
                    Mobile = l.Mobile,
                    PinCode = l.PinCode,
                    ServiceType = l.ServiceType,
                    Status = l.Status
                }).ToList();

            var vm = new OperatorLeadFilterViewModel
            {
                ServiceType = serviceType,
                PinCode = pinCode,
                Status = status,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Leads = leads,
                SortOrder = sortOrder // Add this property to your viewmodel
            };

            return PartialView("_OperatorLeads", leads);
        }
        public ActionResult Members()
        {
            int operatorId = Convert.ToInt32(Session["OperatorId"]);
            var members = db.Members
                .Where(m => m.OperatorId == operatorId)
                .Select(m => new MemberViewModel
                {
                    MemberId = m.MemberId,
                    Name = m.Name,
                    Email = m.Email,
                    Mobile = m.Mobile,
                    IsActive = m.IsActive,
                    OperatorId = m.OperatorId
                })
                .ToList();

            return PartialView("_OperatorMembers", members);
        }

        public ActionResult Locations()
        {
            int operatorId = Convert.ToInt32(Session["OperatorId"]);
            var locations = db.OperatorAreas
                .Where(a => a.OperatorId == operatorId)
                .Select(a => new LocationViewModel
                {
                    AreaName = a.AreaName,
                    PinCode = a.PinCode,
                    City = a.City,
                    State = a.State
                })
                .ToList();

            return PartialView("_OperatorLocations", locations);
        }

        public ActionResult Balances()
        {
            int operatorId = Convert.ToInt32(Session["OperatorId"]);

            var balance = db.Balances1
                .Where(b => b.OperatorId == operatorId)
                .OrderByDescending(b => b.LastUpdate)   // latest first
                .Select(b => new BalanceViewModel
                {
                    BalanceId = b.BalanceId,
                    Balance = b.Balance ?? 0,
                    OperatorId = b.OperatorId ?? 0,
                    LastUpdate = b.LastUpdate
                })
                .FirstOrDefault();   // take only ONE

            return PartialView("_OperatorBalances", balance);
        }

        public ActionResult Services()
        {
            int operatorId = Convert.ToInt32(Session["OperatorId"]);
            var services = db.Services
                .Where(s => s.OperatorId == operatorId)
                .Select(s => new ServiceViewModel
                {
                    ServiceId = s.ServiceId,
                    ServiceName = s.ServiceName,
                    Description = s.Description,
                    Price = (int)(s.Price ?? 0),
                    Status = s.Status,
                    OperatorId = s.OperatorId,
                    ServiceType = s.ServiceType,
                    Details = s.Details,
                    Area = s.Area
                })
                .ToList();

            return PartialView("_OperatorServices", services);
        }

        public ActionResult OperatorServices()
        {
            var services = db.Services
                .Select(s => new ServiceViewModel
                {
                    ServiceType = s.ServiceType,
                    ServiceName = s.ServiceName,
                    Details = s.Details,
                    Area = s.Area
                })
                .ToList();

            return PartialView("_OperatorServices", services);
        }

        // GET: /Operator/AvailableLeads
        public ActionResult AvailableLeads(string pinCode)
        {
            int operatorId = Convert.ToInt32(Session["OperatorId"]);
            var leads = db.Leads
                .Where(l => l.Status == "New" && l.PinCode == pinCode)
                .ToList();
            return View(leads);
        }

        // POST: /Operator/ClaimLead
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClaimLead(int leadId)
        {
            int operatorId = Convert.ToInt32(Session["OperatorId"]);
            var lead = db.Leads.Find(leadId);
            if (lead != null && lead.Status == "New")
            {
                lead.Status = "Claimed";
                lead.OperatorId = operatorId;
                db.SaveChanges();
                TempData["Success"] = "Lead claimed successfully.";
            }
            else
            {
                TempData["Error"] = "Lead not found or already claimed.";
            }
            return RedirectToAction("AvailableLeads");
        }

        // GET: /Operator/MyLeads
        public ActionResult MyLeads()
        {
            int operatorId = Convert.ToInt32(Session["OperatorId"]);
            var leads = db.Leads
                .Where(l => l.OperatorId == operatorId)
                .ToList();
            return View(leads);
        }

        // POST: /Operator/UpdateLeadStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateLeadStatus(int leadId, string status)
        {
            int operatorId = Convert.ToInt32(Session["OperatorId"]);
            var lead = db.Leads.FirstOrDefault(l => l.LeadId == leadId && l.OperatorId == operatorId);
            if (lead != null)
            {
                lead.Status = status;
                db.SaveChanges();
                TempData["Success"] = "Lead status updated.";
            }
            else
            {
                TempData["Error"] = "Lead not found or not assigned to you.";
            }
            return RedirectToAction("MyLeads");
        }

        public ActionResult Reports()
        {
            var operatorId = Convert.ToInt32(Session["OperatorId"]);
            var model = new OperatorReportsViewModel
            {
                TotalLeads = db.Leads.Count(l => l.OperatorId == operatorId),
                ClaimedLeads = db.Leads.Count(l => l.OperatorId == operatorId && l.Status == "Claimed"),
                Conversions = db.Leads.Count(l => l.OperatorId == operatorId && l.Status == "Converted"),
                 Invoices = db.Invoices
                           .Where(i => i.OperatorId == operatorId)
                           .Select(i => new InvoiceViewModel
                           {
                               InvoiceNumber = i.InvoiceId.ToString(), // Or your actual column
                               Date = i.DateIssued ?? DateTime.MinValue,     // If Date is nullable
                               Amount = i.Amount ?? 0m                 // Fixes the decimal? → decimal error
                           }).ToList(),
               LeadHistory = db.LeadClaims
                               .Where(h => h.OperatorId == operatorId)
                               .Select(h => new LeadHistoryViewModel
                               {
                                   LeadId = h.LeadClaimId,
                                   Status = h.Status,
                                   UpdatedOn = h.ClaimedAt ?? DateTime.MinValue
                               }).ToList() 
                
            };

            return PartialView("_OperatorReports", model); // _Reports.cshtml expects OperatorReportsViewModel
        }
        
    }
}
