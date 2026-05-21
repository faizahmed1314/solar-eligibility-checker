namespace SolarCalculator.Models
{
    public class SolarResult
    {
        public double MonthlyBill { get; set; }
        public double MonthlyConsumptionKWh { get; set; }
        public double DailyConsumptionKWh { get; set; }
        public double RecommendedSystemKW { get; set; }
        public double InstallationCost { get; set; }
        public double MonthlySavings { get; set; }
        public double YearlySavings { get; set; }
        public double PaybackYears { get; set; }
        public double RoiPercent { get; set; }
        public string Decision { get; set; } = string.Empty;     // "Yes", "Maybe", "No"
        public string SuitabilityColor { get; set; } = string.Empty; // "green", "yellow", "red"
        public string SummaryMessage { get; set; } = string.Empty;
        public string ExplanationMessage { get; set; } = string.Empty;
    }
}
