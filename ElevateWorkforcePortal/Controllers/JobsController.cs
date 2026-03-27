using ElevateWorkforcePortal.Data;
using ElevateWorkforcePortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
using X.PagedList.Extensions;

namespace ElevateWorkforcePortal.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<JobsController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public JobsController(ApplicationDbContext context, ILogger<JobsController> logger, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _logger = logger;
            _userManager = userManager;
        }

        // GET: Jobs - Public
        public async Task<IActionResult> Index(string searchString, string jobType, int? page)
        {
            int pageSize = 5;
            int pageNumber = page ?? 1;

            var jobsQuery = _context.Jobs
                .Where(j => j.IsActive && j.ExpiryDate >= DateTime.Today);

            if (!string.IsNullOrEmpty(searchString))
                jobsQuery = jobsQuery.Where(j => j.Title.Contains(searchString) || j.Location.Contains(searchString));

            if (!string.IsNullOrEmpty(jobType))
                jobsQuery = jobsQuery.Where(j => j.JobType == jobType);

            var jobsList = await jobsQuery
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentJobType"] = jobType;

            return View(jobsList.ToPagedList(pageNumber, pageSize));
        }



        // GET: Jobs/Details/5 - Public
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var job = await _context.Jobs.FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null || !job.IsActive)
                return View("JobExpired");

            if (job.ExpiryDate < DateTime.Today)
                return View("JobExpired");

            return View(job);
        }


        // GET: Jobs/Create - Only logged-in users
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Jobs/Create - Only logged-in users
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Job job)
        {
            ModelState.Remove("Company");
            ModelState.Remove("CompanyId");

            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    _logger.LogWarning(error.ErrorMessage);
                return View(job);
            }
            if (job.ExpiryDate <= DateTime.Today)
            {
                ModelState.AddModelError("ExpiryDate", "Expiry date must be in the future.");
                return View(job);
            }



            // Assign logged-in user as owner
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            job.CompanyId = user.Id; // IMPORTANT: Job.CompanyId must be string
            job.PostedDate = System.DateTime.Now;

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Jobs/Edit/5 - Only logged-in users
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var job = await _context.Jobs.FindAsync(id);
            if (job == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);

            // 🔐 Ownership check
            if (job.CompanyId != user.Id)
                return Forbid();

            return View(job);
        }

        // POST: Jobs/Edit/5 - Only logged-in users
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Job job)
        {
            if (id != job.JobId) return NotFound();

            ModelState.Remove("Company");
            ModelState.Remove("CompanyId");

            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    _logger.LogWarning(error.ErrorMessage);

                return View(job);
            }

            try
            {
                // Preserve original job
                var originalJob = await _context.Jobs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(j => j.JobId == id);

                if (originalJob == null)
                    return NotFound();

                // 🔐 OWNERSHIP SECURITY CHECK
                var user = await _userManager.GetUserAsync(User);
                if (originalJob.CompanyId != user.Id)
                    return Forbid();

                // Preserve fields
                job.PostedDate = originalJob.PostedDate;
                job.CompanyId = originalJob.CompanyId;

                _context.Update(job);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Job '{Title}' edited by {User}",
                    job.Title, User.Identity.Name ?? "Unknown");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Jobs.Any(e => e.JobId == id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }


        // GET: Jobs/Delete/5 - Only logged-in users
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var job = await _context.Jobs.FirstOrDefaultAsync(j => j.JobId == id);

            var user = await _userManager.GetUserAsync(User);

            if (job.CompanyId != user.Id)
                return Forbid();

            if (job == null) return NotFound();

            return View(job);
        }

        // POST: Jobs/Delete/5 - Only logged-in users
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            var user = await _userManager.GetUserAsync(User);

            if (job.CompanyId != user.Id)
                return Forbid();

            if (job != null)
            {
                _context.Jobs.Remove(job);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Job '{Title}' deleted by {User}", job.Title, User.Identity?.Name?? "Unknown");
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Jobs/Dashboard - Only logged-in users
        [Authorize]
        public async Task<IActionResult> Dashboard(int? page, string searchString, string jobType)
        {
            int pageSize = 5;
            int pageNumber = page ?? 1;

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var jobsQuery = _context.Jobs
                .Where(j => j.CompanyId == user.Id);

            if (!string.IsNullOrEmpty(searchString))
            {
                jobsQuery = jobsQuery.Where(j =>
                    j.Title.Contains(searchString) ||
                    j.Location.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(jobType))
            {
                jobsQuery = jobsQuery.Where(j => j.JobType == jobType);
            }

            var jobs = await jobsQuery
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            // 🔹 Dashboard Statistics
            var jobIds = jobs.Select(j => j.JobId).ToList();

            ViewBag.TotalJobs = jobIds.Count;

            ViewBag.TotalApplications = await _context.JobApplications
                .CountAsync(a => jobIds.Contains(a.JobId));

            ViewBag.PendingApplications = await _context.JobApplications
                .CountAsync(a => jobIds.Contains(a.JobId) && a.Status == "Pending");

            ViewBag.ShortlistedApplications = await _context.JobApplications
                .CountAsync(a => jobIds.Contains(a.JobId) && a.Status == "Shortlisted");


            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentJobType"] = jobType;

            return View(jobs.ToPagedList(pageNumber, pageSize));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            var jobs = await _context.Jobs
                .Include(j => j.Company)
                .ToListAsync();

            return View(jobs);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AllApplications()
        {
            var apps = await _context.JobApplications
                .Include(a => a.Job)
                .Include(a => a.Applicant)
                .ToListAsync();

            return View(apps);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DisableJob(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null) return NotFound();

            job.IsActive = false;
            await _context.SaveChangesAsync();

            return RedirectToAction("AdminDashboard");
        }

        [Authorize]
        public async Task<IActionResult> JobApplications(int jobId, string searchString, string status, int? page)
        {
            int pageSize = 5;
            int pageNumber = page ?? 1;

            var job = await _context.Jobs.FindAsync(jobId);
            if (job.ExpiryDate < DateTime.Today)
            {
                ViewBag.Expired = true;
            }

            if (job == null) return NotFound();

            // 🔐 Ownership check
            var user = await _userManager.GetUserAsync(User);
            if (job.CompanyId != user.Id)
                return Forbid();
             
            var applicationsQuery = _context.JobApplications
                .Where(a => a.JobId == jobId)
                .Include(a => a.Applicant)
                .OrderByDescending(a => a.AppliedDate)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                applicationsQuery = applicationsQuery.Where(a =>
                    a.Applicant.FullName.Contains(searchString) ||
                    a.Applicant.Email.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(status))
            {
                applicationsQuery = applicationsQuery.Where(a => a.Status == status);
            }

            var applicationsList = await applicationsQuery.ToListAsync();

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentStatus"] = status;
            ViewBag.JobTitle = job.Title;
            ViewBag.JobId = jobId;   // ⭐ THIS WAS MISSING ⭐

            return View(applicationsList.ToPagedList(pageNumber, pageSize));
        }



        [Authorize]
        public async Task<IActionResult> MyApplications(int? page)
        {
            int pageSize = 5;
            int pageNumber = page ?? 1;

            // Get logged-in user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            // Get all applications of this user, including Job details
            var applicationsQuery = _context.JobApplications
                .Where(a => a.ApplicantId == user.Id)
                .Include(a => a.Job) // Include Job navigation property
                .OrderByDescending(a => a.AppliedDate);

            var applicationsList = await applicationsQuery.ToListAsync();

            var applicationsPaged = applicationsList.ToPagedList(pageNumber, pageSize);

            return View(applicationsPaged);
        }


        [Authorize]
        public async Task<IActionResult> Apply(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job.ExpiryDate < DateTime.Today)
            {
                return View("JobExpired");
            }

            if (job == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);

            ViewBag.JobTitle = job.Title;
            ViewBag.UserName = user?.FullName ?? user?.UserName;   // or user.UserName if you don’t have FullName
            ViewBag.UserEmail = user?.Email;

            return View(new JobApplication { JobId = id });
        }


        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(JobApplication application, IFormFile resumeFile)
        {
            // Remove navigation properties from validation
            ModelState.Remove("Job");
            ModelState.Remove("Applicant");
            ModelState.Remove("ApplicantId");

            if (resumeFile != null && resumeFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(resumeFile.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/resumes", fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await resumeFile.CopyToAsync(stream);

                application.ResumePath = "/resumes/" + fileName;
            }

            var job = await _context.Jobs.FindAsync(application.JobId);
            if (job == null)
            {
                ModelState.AddModelError("", "The job you are trying to apply for does not exist.");
                return View(application);
            }

            if (!job.IsActive || job.ExpiryDate < DateTime.Today)
                return View("JobExpired");

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            application.ApplicantId = user.Id;
            application.AppliedDate = DateTime.Now;

            // Initialize the audits list
            if (application.ApplicationStatusAudits == null)
                application.ApplicationStatusAudits = new List<ApplicationStatusAudit>();

            if (!ModelState.IsValid)
                return View(application);

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Your application has been submitted successfully!";
            TempData["JobTitle"] = job.Title;

            return RedirectToAction("ApplicationConfirmation");

        }


        [Authorize]
        public IActionResult ApplicationConfirmation()
        {
            ViewBag.JobTitle = TempData["JobTitle"];
            return View();
        }




        [Authorize]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var application = await _context.JobApplications
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.JobApplicationId == id);

            if (application == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);

            // Create audit record
            var audit = new ApplicationStatusAudit
            {
                JobApplicationId = application.JobApplicationId,
                OldStatus = application.Status,
                NewStatus = status,
                ChangedByUserId = user.Id,
                ChangedOn = DateTime.Now
            };

            application.Status = status;

            _context.ApplicationStatusAudits.Add(audit);
            _context.JobApplications.Update(application);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Application status updated and logged successfully.";

            return RedirectToAction("JobApplications", new { jobId = application.JobId });
        }


        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, string status)
        {
            // Find the application
            var application = await _context.JobApplications
                .Include(a => a.Job) // Include Job to check ownership
                 .Include(a => a.ApplicationStatusAudits)
                .FirstOrDefaultAsync(a => a.JobApplicationId == id);

            if (application == null)
                return NotFound("Application not found.");

            // Ensure only the company who owns the job can update
            var user = await _userManager.GetUserAsync(User);
            if (application.Job.CompanyId != user.Id)
                return Forbid(); // Not authorized

            // Update status
            var oldStatus = application.Status;
            application.Status = status;

            // Create audit log
            application.ApplicationStatusAudits ??= new List<ApplicationStatusAudit>();
            application.ApplicationStatusAudits.Add(new ApplicationStatusAudit
            {
                JobApplicationId = application.JobApplicationId,
                ChangedByUserId = _userManager.GetUserId(User),
                ChangedOn = DateTime.Now,
                OldStatus = oldStatus,
                NewStatus = status
            });

            _context.Update(application);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Application status updated successfully!";
            return RedirectToAction("ApplicationDetails", new { id = application.JobApplicationId });
        }

        [Authorize]
        public async Task<IActionResult> ApplicationDetails(int id)
        {
            var application = await _context.JobApplications
                .Include(a => a.Job)
                .Include(a => a.Applicant)
                 .Include(a => a.ApplicationStatusAudits)
                    .ThenInclude(a => a.ChangedByUser)
                .FirstOrDefaultAsync(a => a.JobApplicationId == id); // FIXED

            if (application == null)
                return NotFound();

            return View(application);
        }

        [Authorize]
        public async Task<IActionResult> AuditLogs()
        {

            // Get the logged-in user
            var user = await _userManager.GetUserAsync(User);

            // Only Nancy can access
            if (user == null || user.Email != "nancy123@gmail.com") // replace with Nancy's actual email
            {
                return Forbid(); // Access denied for everyone else
            }
            var logs = await _context.ApplicationStatusAudits
            .Include(a => a.ChangedByUser)
            .OrderByDescending(a => a.ChangedOn)
            .ToListAsync();

            return View(logs);
        }
            [Authorize]
            public async Task<IActionResult> ApplicantProfile(string id)
            {
                var user = await _userManager.GetUserAsync(User);

                // Only Nancy (admin) can access applicant profiles
                if (user == null || user.Email != "nancy123@gmail.com") // replace with Nancy's email
                    return Forbid(); // everyone else denied

                if (id == null) return NotFound();

                var applicant = await _context.Users
                    .Include(u => u.JobApplications)
                    .ThenInclude(a => a.Job)
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (applicant == null)
                    return NotFound();

                return View(applicant);
            }
        [Authorize]
        public IActionResult ViewResume(string path)
        {
            if (string.IsNullOrEmpty(path))
                return NotFound();

            if (User.Identity?.Name?.ToLower() != "nancy123@gmail.com")
                return Forbid();

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", path.TrimStart('/'));

            if (!System.IO.File.Exists(fullPath))
                return NotFound("Resume not found");

            var ext = Path.GetExtension(fullPath).ToLower();

            var contentType = ext switch
            {
                ".pdf" => "application/pdf",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
           

            // 🚀 INLINE = browser preview
            Response.Headers["Content-Disposition"] = "inline";

            return PhysicalFile(fullPath, contentType);
        }

        [Authorize]
        public async Task<IActionResult> MyProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(user);
        }

        [Authorize]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(user);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> EditProfile(ApplicationUser model)
        {
            var user = await _userManager.GetUserAsync(User);

            user.PhoneNumber = model.PhoneNumber;
            user.Skills = model.Skills;
            user.Bio = model.Bio;

            await _userManager.UpdateAsync(user);

            return RedirectToAction("MyProfile");
        }

    }
}
