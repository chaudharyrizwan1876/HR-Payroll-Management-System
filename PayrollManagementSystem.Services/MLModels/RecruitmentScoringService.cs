using Microsoft.EntityFrameworkCore;
using PayrollManagementSystem.Data;
using PayrollManagementSystem.Models;

namespace PayrollManagementSystem.Services
{
    public class CandidateScore
    {
        public int CandidateId { get; set; }
        public string CandidateName { get; set; } = "";
        public string JobTitle { get; set; } = "";
        public string Department { get; set; } = "";
        public float FitScore { get; set; }
        public string FitLevel { get; set; } = "";
        public List<string> Strengths { get; set; } = new();
        public List<string> Concerns { get; set; } = new();
        public string Recommendation { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Stage { get; set; } = "";
    }

    public class RecruitmentScoringService
    {
        public List<CandidateScore> ScoreAllCandidates()
        {
            using var db = new AppDbContext();

            var candidates = db.Candidates
                .Include(c => c.Recruitment)
                .ThenInclude(r => r!.Department)
                .ToList();

            if (!candidates.Any())
                return new List<CandidateScore>();

            // Department mein existing employees ka data
            var employees = db.Employees
                .Include(e => e.SalaryStructure)
                .Include(e => e.Appraisals)
                .ToList();

            var deptEmpCount = employees
                .GroupBy(e => e.DepartmentId)
                .ToDictionary(g => g.Key, g => g.Count());

            var deptAvgAppraisal = employees
                .Where(e => e.Appraisals.Any())
                .GroupBy(e => e.DepartmentId)
                .ToDictionary(g => g.Key,
                    g => g.SelectMany(e => e.Appraisals)
                          .Average(a => (double)a.OverallScore));

            var results = new List<CandidateScore>();
            var rand = new Random(42);

            foreach (var candidate in candidates)
            {
                var recruitment = candidate.Recruitment;
                if (recruitment == null) continue;

                int deptId = recruitment.DepartmentId;

                // Score factors calculate karo
                float fitScore = 60; // Base score

                var strengths = new List<string>();
                var concerns = new List<string>();

                // 1. Application timing score
                var daysBeforeDeadline = (recruitment.Deadline - candidate.AppliedOn).TotalDays;
                if (daysBeforeDeadline > 14)
                {
                    fitScore += 8;
                    strengths.Add("Applied early — shows high interest");
                }
                else if (daysBeforeDeadline < 3)
                {
                    fitScore -= 5;
                    concerns.Add("Last minute application");
                }

                // 2. Stage progress score
                float stageScore = candidate.Stage switch
                {
                    CandidateStage.Hired => 25,
                    CandidateStage.Interview => 15,
                    CandidateStage.Shortlisted => 8,
                    CandidateStage.Applied => 0,
                    CandidateStage.Rejected => -20,
                    _ => 0
                };
                fitScore += stageScore;

                if (candidate.Stage == CandidateStage.Hired ||
                    candidate.Stage == CandidateStage.Interview)
                    strengths.Add($"Reached {candidate.Stage} stage — validated by HR");

                if (candidate.Stage == CandidateStage.Rejected)
                    concerns.Add("Previously rejected in this pipeline");

                // 3. Department demand score
                deptEmpCount.TryGetValue(deptId, out int empCount);
                if (empCount < 5)
                {
                    fitScore += 10;
                    strengths.Add("High demand department — urgent hiring need");
                }
                else if (empCount > 20)
                {
                    fitScore -= 3;
                    concerns.Add("Department already well-staffed");
                }

                // 4. Department performance baseline
                if (deptAvgAppraisal.TryGetValue(deptId, out double avgAppraisal))
                {
                    if (avgAppraisal > 75)
                    {
                        fitScore += 5;
                        strengths.Add("Joining high-performing department");
                    }
                }

                // 5. Contact info completeness
                if (!string.IsNullOrEmpty(candidate.Email) &&
                    !string.IsNullOrEmpty(candidate.Phone))
                {
                    fitScore += 5;
                    strengths.Add("Complete contact information provided");
                }
                else
                {
                    concerns.Add("Incomplete contact information");
                }

                // 6. Notes quality
                if (!string.IsNullOrEmpty(candidate.Notes) &&
                    candidate.Notes.Length > 20)
                {
                    fitScore += 5;
                    strengths.Add("Detailed notes available for review");
                }

                // 7. Job deadline proximity — urgency factor
                var daysToDeadline = (recruitment.Deadline - DateTime.Now).TotalDays;
                if (daysToDeadline < 7 && daysToDeadline > 0)
                {
                    fitScore += 8;
                    strengths.Add("Position closing soon — priority candidate");
                }
                else if (daysToDeadline < 0)
                {
                    concerns.Add("Job posting has expired");
                    fitScore -= 10;
                }

                // Clamp score
                fitScore = Math.Clamp(fitScore, 0, 100);

                string fitLevel = fitScore >= 75 ? "Excellent" :
                                  fitScore >= 55 ? "Good" :
                                  fitScore >= 35 ? "Average" : "Poor";

                string recommendation = fitLevel switch
                {
                    "Excellent" => "Highly recommended — fast-track interview process",
                    "Good" => "Good candidate — proceed with standard interview",
                    "Average" => "Average fit — consider with other candidates",
                    _ => "Low fit score — review carefully before proceeding"
                };

                if (!strengths.Any()) strengths.Add("Standard candidate profile");
                if (!concerns.Any()) concerns.Add("No major concerns detected");

                results.Add(new CandidateScore
                {
                    CandidateId = candidate.Id,
                    CandidateName = candidate.FullName,
                    JobTitle = recruitment.JobTitle,
                    Department = recruitment.Department?.Name ?? "",
                    FitScore = fitScore,
                    FitLevel = fitLevel,
                    Strengths = strengths,
                    Concerns = concerns,
                    Recommendation = recommendation,
                    Phone = candidate.Phone,
                    Email = candidate.Email,
                    Stage = candidate.Stage.ToString()
                });
            }

            return results
                .OrderByDescending(r => r.FitScore)
                .ToList();
        }
    }
}