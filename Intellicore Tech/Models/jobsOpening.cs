namespace Intellicore_Tech.Models
{
    public class jobsOpening
    {
        public int Id { get; set; }
        public string JobTitle { get; set; }
        public string JobDescription { get; set; }
        public string JobLocation { get; set; }
        public string JobType { get; set; }
        public DateTime DatePosted { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }

        // Enum property
        public jobStatus Status { get; set; }
    }

}
