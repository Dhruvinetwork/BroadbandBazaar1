using BroadbandBazaar.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BroadbandBazaar.Controllers
{
    public class HomeController : Controller
    {
        private BroadBandBazaarDBEntities db = new BroadBandBazaarDBEntities();
        //private BroadbandBazaarModel db = new BroadbandBazaarModel();

        public ActionResult Index()
        {
            ViewBag.InternetEnquiry = new InternetEnquiryViewModel();
            ViewBag.OttEnquiry = new OttEnquiryViewModel();
            ViewBag.DishTVEnquiry = new DishTVEnquiryViewModel();
            ViewBag.LoginModel = new LoginViewModel();
            return View();
        }

        // ===================== INTERNET ENQUIRY =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> InternetEnquiry(InternetEnquiryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.InternetEnquiry = model;
                ViewBag.OttEnquiry = new OttEnquiryViewModel();
                ViewBag.DishTVEnquiry = new DishTVEnquiryViewModel();
                return View("Index");
            }

            // 1️⃣ Create Enquiry first
            var newEnquiry = new Enquiry();
            db.Enquiries.Add(newEnquiry);
            await db.SaveChangesAsync();

            // 2️⃣ Create Internet Enquiry linked to EnquiryId
            var internetEnquiry = new internet_enquiries
            {
                EnquiryId = newEnquiry.EnquiryId,
                CustomerName = model.CustomerName,
                Mobile = model.Mobile,
                PinCode = model.PinCode,
                Address = model.Address,
                CreatedAt = DateTime.Now
            };
            db.internet_enquiries.Add(internetEnquiry);
            await db.SaveChangesAsync();

            // 3️⃣ Create Lead
            var lead = new Lead
            {
                Name = model.CustomerName,
                Mobile = model.Mobile,
                PinCode = model.PinCode,
                ServiceType = "Internet",
                Status = "New",
                EnquiryId = newEnquiry.EnquiryId
            };
            db.Leads.Add(lead);
            await db.SaveChangesAsync();

            return RedirectToAction("ThankYou");
        }

        // ===================== OTT ENQUIRY =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> OttEnquiry(OttEnquiryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.InternetEnquiry = new InternetEnquiryViewModel();
                ViewBag.OttEnquiry = model;
                ViewBag.DishTVEnquiry = new DishTVEnquiryViewModel();
                return View("Index");
            }

            var newEnquiry = new Enquiry();
            db.Enquiries.Add(newEnquiry);
            await db.SaveChangesAsync();

            var ottEnquiry = new ott_enquiries
            {
                EnquiryId = newEnquiry.EnquiryId,
                OttPlatform = model.OttPlatform,
                TypeOfEnquiry = model.TypeOfEnquiry,
                CustomerName = model.CustomerName,
                Mobile = model.Mobile,
                CreatedAt = DateTime.Now
            };
            db.ott_enquiries.Add(ottEnquiry);
            await db.SaveChangesAsync();

            var lead = new Lead
            {
                Name = model.CustomerName,
                Mobile = model.Mobile,
                ServiceType = "OTT",
                Status = "New",
                EnquiryId = newEnquiry.EnquiryId
            };
            db.Leads.Add(lead);
            await db.SaveChangesAsync();

            return RedirectToAction("ThankYou");
        }

        // ===================== DISHTV ENQUIRY =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DishTVEnquiry(DishTVEnquiryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.InternetEnquiry = new InternetEnquiryViewModel();
                ViewBag.OttEnquiry = new OttEnquiryViewModel();
                ViewBag.DishTVEnquiry = model;
                return View("Index");
            }

            var newEnquiry = new Enquiry();
            db.Enquiries.Add(newEnquiry);
            await db.SaveChangesAsync();

            var dishEnquiry = new dishtv_enquiries
            {
                EnquiryId = newEnquiry.EnquiryId,
                DishOperator = model.DishOperator,
                TypeOfEnquiry = model.TypeOfEnquiry,
                CustomerName = model.CustomerName,
                Mobile = model.Mobile,
                CreatedAt = DateTime.Now
            };
            db.dishtv_enquiries.Add(dishEnquiry);
            await db.SaveChangesAsync();

            var lead = new Lead
            {
                Name = model.CustomerName,
                Mobile = model.Mobile,
                ServiceType = "DishTV",
                Status = "New",
                EnquiryId = newEnquiry.EnquiryId
            };
            db.Leads.Add(lead);
            await db.SaveChangesAsync();

            return RedirectToAction("ThankYou");
        }

        public ActionResult ThankYou()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.LoginModel = model;
                return View("Index");
            }

            if (model.Role == "Admin")
            {
                var admin = db.Admins.FirstOrDefault(a => a.Username == model.Username && a.PasswordHash == model.Password);
                if (admin != null)
                {
                    Session["AdminId"] = admin.AdminId;
                    return RedirectToAction("Dashboard", "Admin");
                }
                ModelState.AddModelError("", "Invalid admin credentials.");
            }
            else if (model.Role == "Operator")
            {
                var op = db.Operators.FirstOrDefault(o => o.Username == model.Username && o.PasswordHash == model.Password);
                if (op != null)
                {
                    Session["OperatorId"] = op.OperatorId;
                    return RedirectToAction("Dashboard", "Operator");
                }
                ModelState.AddModelError("", "Invalid operator credentials.");
            }

            ViewBag.LoginModel = model;
            return View("Index");
        }
        public ActionResult About() { return View(); }
        public ActionResult Contact() { return View(); }
        public ActionResult BecomePartner()
        {
            return View(new OperatorRegistrationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BecomePartner(OperatorRegistrationViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Check for duplicate username/mobile
            if (db.Operators.Any(o => o.Username == model.Username || o.Mobile == model.Mobile))
            {
                ModelState.AddModelError("", "Username or mobile already exists.");
                return View(model);
            }

            var op = new Operator
            {
                Username = model.Username,
                PasswordHash = model.PasswordHash,
                Mobile = model.Mobile,
                Name = model.Name,
                Location = model.Location,
                IsActive = model.IsActive,
                //IsVerified = false,
                //OTP = model.OTP,
                JoinDate = DateTime.Now
                // Add other fields as per your schema
            };
            db.Operators.Add(op);
            db.SaveChanges();

            TempData["Success"] = "Registration successful! Please verify your mobile.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BecomePartnerOTP(OperatorRegistrationViewModel model)
        {
            if (!ModelState.IsValid)
                return View("BecomePartner", model);
            // Simulate OTP verification
            if (model.OTP == "123456") // Replace with actual OTP logic
            {
                var op = db.Operators.FirstOrDefault(o => o.Username == model.Username && o.Mobile == model.Mobile);
                if (op != null)
                {
                    op.IsVerified = true;
                    db.SaveChanges();
                    TempData["Success"] = "Your account has been verified successfully!";
                    return RedirectToAction("Index");
                }
            }
            ModelState.AddModelError("", "Invalid OTP.");
            return View("BecomePartner", model);
        }
        // GET: Contact Page
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitContact(ContactFormModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var smtp = new SmtpClient
                    {
                        Host = "smtp.gmail.com",
                        Port = 587,
                        EnableSsl = true,
                        Credentials = new NetworkCredential("your-email@gmail.com", "your-app-password")
                    };

                    var mail = new MailMessage();
                    mail.From = new MailAddress(model.Email);
                    mail.To.Add("admin@broadbandbazaar.com");
                    mail.Subject = model.Subject;
                    mail.Body = $"Name: {model.Name}\nEmail: {model.Email}\n\nMessage:\n{model.Message}";

                    smtp.Send(mail);

                    TempData["ContactMessage"] = "✅ Thank you! Your message has been sent successfully.";
                }
                catch (Exception ex)
                {
                    TempData["ContactMessage"] = "❌ Error sending message: " + ex.Message;
                }
            }
            else
            {
                TempData["ContactMessage"] = "❌ Please fill all fields correctly.";
            }

            return RedirectToAction("Contact");
        }

        public ActionResult Privacy()
        {
            return View();
        }

        public ActionResult Terms()
        {
            return View();
        }
    }
}
