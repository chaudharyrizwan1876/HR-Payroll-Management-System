namespace PayrollManagementSystem.Models
{
    public class Recruitment
    {
        public int Id { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime PostedOn { get; set; } = DateTime.Now;
        public DateTime Deadline { get; set; }
        public RecruitmentStatus Status { get; set; } = RecruitmentStatus.Open;
        public ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
    }

    public class Candidate
    {
        public int Id { get; set; }
        public int RecruitmentId { get; set; }
        public Recruitment? Recruitment { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string CVPath { get; set; } = string.Empty;
        public CandidateStage Stage { get; set; } = CandidateStage.Applied;
        public DateTime AppliedOn { get; set; } = DateTime.Now;
        public string Notes { get; set; } = string.Empty;
    }

    public enum RecruitmentStatus { Open, Closed, OnHold }
    public enum CandidateStage { Applied, Shortlisted, Interview, Hired, Rejected }
}