using Microsoft.ML.Data;

namespace PayrollManagementSystem.Services.MLModels
{
    public class AttritionData
    {
        [LoadColumn(0)] public float TenureMonths { get; set; }
        [LoadColumn(1)] public float AttendanceRate { get; set; }
        [LoadColumn(2)] public float AbsentDaysLast3Months { get; set; }
        [LoadColumn(3)] public float HalfDaysLast3Months { get; set; }
        [LoadColumn(4)] public float LeaveFrequency { get; set; }
        [LoadColumn(5)] public float SalaryRatioToDeptAvg { get; set; }
        [LoadColumn(6)] public float RejectedLeaveCount { get; set; }
        [LoadColumn(7)] public bool WillLeave { get; set; }
    }

    public class AttritionPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool WillLeave { get; set; }

        public float Probability { get; set; }
        public float Score { get; set; }
    }
}