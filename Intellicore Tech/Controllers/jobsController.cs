using Intellicore_Tech.Data;
using Intellicore_Tech.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Intellicore_Tech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly JobContext _jobContext;
        public JobsController(JobContext jobContext)
        {
            _jobContext = jobContext;
        }

        // Get all jobs
        [HttpGet("all")]
        public async Task<IActionResult> GeAllJobs()
        {
            var jobs = await _jobContext.JobsOpenings
                .OrderByDescending(j => j.DatePosted)
                .ToListAsync();

            return Ok(jobs);  
        }


        // Get Active jobs 
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveJobs()
        {
            var jobs = await _jobContext.JobsOpenings
                .Where(j => j.Status == jobStatus.Active)
                .OrderByDescending(j => j.DatePosted)
                .ToListAsync();

            return Ok(jobs);
        }

        // Get Hired jobs 
        [HttpGet("hired")]
        public async Task<IActionResult> GetHiredJobs()
        {
            var jobs = await _jobContext.JobsOpenings
                .Where(j => j.Status == jobStatus.Hired)
                .OrderByDescending(j => j.DatePosted)
                .ToListAsync();

            return Ok(jobs);
        }

        // Get onHold jobs 
        [HttpGet("onhold")]
        public async Task<IActionResult> GetOnHoldJobs()
        {
            var jobs = await _jobContext.JobsOpenings
                .Where(j => j.Status == jobStatus.OnHold)
                .OrderByDescending(j => j.DatePosted)
                .ToListAsync();

            return Ok(jobs);
        }





        [HttpGet]
        public async Task<ActionResult<IEnumerable<jobsOpening>>> GetJobs(string? search, string? location, string? type)
        {
            var query = _jobContext.JobsOpenings.AsQueryable();

            //Normalize values (make lowercase for case-insensitive comparison)
            search = search?.Trim().ToLower();
            location = location?.Trim().ToLower();
            type = type?.Trim().ToLower();

            //Case 8: No search, no location, and type is null or "any"
            if (string.IsNullOrWhiteSpace(search) &&
                string.IsNullOrWhiteSpace(location) &&
                (string.IsNullOrWhiteSpace(type) || type == "any"))
            {
                return BadRequest("❗ Please enter your requirements (search, location, or type).");
            }

            //Search filter (if provided)
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(j =>
                    j.JobTitle.ToLower().Contains(search) ||
                    j.JobDescription.ToLower().Contains(search));
            }

            //Location filter (if provided)
            if (!string.IsNullOrWhiteSpace(location))
            {
                query = query.Where(j => j.JobLocation.ToLower() == location);
            }

            //Type filter (only if not "any" and not empty)
            if (!string.IsNullOrWhiteSpace(type) && type != "any")
            {
                query = query.Where(j => j.JobType.ToLower() == type);
            }

            //Fetch results
            var jobs = await query.OrderByDescending(j => j.DatePosted).ToListAsync();

            //If filters applied but no jobs found
            if (!jobs.Any())
            {
                return NotFound("❌ No jobs found for the given criteria.");
            }

            return jobs;
        }

        //GET: Job Title Suggestions
        [HttpGet("suggestions")]
        public async Task<ActionResult<IEnumerable<string>>> GetSuggestions(string query)
        {
            return await _jobContext.JobsOpenings
                .Where(j => j.JobTitle.Contains(query))
                .Select(j => j.JobTitle)
                .Distinct()
                .Take(5)
                .ToListAsync();
        }

        //POST: Add New Job (for HR/Admin)
        [HttpPost]
        public async Task<ActionResult<jobsOpening>> AddJob([FromBody] jobsOpening job)
        {
            job.DatePosted = DateTime.UtcNow;
            _jobContext.JobsOpenings.Add(job);
            await _jobContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetJobs), new { id = job.Id }, job);
        }

        // PUT: api/Jobs/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJob(int id, [FromBody] jobsOpening updatedJob)
        {
            if (id != updatedJob.Id)
            {
                return BadRequest("Job ID mismatch.");
            }

            var existingJob = await _jobContext.JobsOpenings.FindAsync(id);
            if (existingJob == null)
            {
                return NotFound("Job not found.");
            }

            // Update fields
            existingJob.JobTitle = updatedJob.JobTitle;
            existingJob.JobDescription = updatedJob.JobDescription;
            existingJob.JobLocation = updatedJob.JobLocation;
            existingJob.JobType = updatedJob.JobType;
            existingJob.MinSalary = updatedJob.MinSalary;
            existingJob.MaxSalary = updatedJob.MaxSalary;
            existingJob.Status = updatedJob.Status;
            // Don't update DatePosted (keep original)

            await _jobContext.SaveChangesAsync();

            return Ok(existingJob);
        }


        //DELETE: Delete a job by ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var job = await _jobContext.JobsOpenings.FindAsync(id);
            if (job == null)
            {
                return NotFound(new { message = "Job not found" });
            }

            _jobContext.JobsOpenings.Remove(job);
            await _jobContext.SaveChangesAsync();
            return NoContent(); // ✅ 204 (no response body needed)
        }


    }
}
