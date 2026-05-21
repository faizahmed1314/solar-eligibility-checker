using SolarCalculator.Models;

namespace SolarCalculator.Services
{
    public class SolarCalculatorService
    {
        // Bangladesh-context assumptions
        private const double ElectricityCostPerKWh     = 10.0;       // BDT
        private const double SolarGenerationPerKWPerDay = 4.0;        // kWh / kW / day
        private const double InstallationCostPerKW     = 100_000.0;   // BDT
        private const double SystemLifespanYears       = 22.0;
        private const double SolarCoverageRatio        = 0.70;        // solar covers ~70% of usage

        public SolarResult Calculate(double monthlyBill)
        {
            // Consumption estimates
            double monthlyKWh = monthlyBill / ElectricityCostPerKWh;
            double dailyKWh   = monthlyKWh / 30.0;

            // System sizing
            double requiredKW = dailyKWh / SolarGenerationPerKWPerDay;
            double systemKW   = Math.Ceiling(requiredKW);

            // Financials
            double installationCost    = systemKW * InstallationCostPerKW;
            double monthlySavings      = monthlyBill * SolarCoverageRatio;
            double yearlySavings       = monthlySavings * 12;
            double paybackYears        = installationCost / yearlySavings;
            double totalSavingsOverLife = yearlySavings * SystemLifespanYears;
            double roiPercent          = ((totalSavingsOverLife - installationCost) / installationCost) * 100;

            // Decision logic ? plain ASCII keys only; all Bangla display text lives in Index.razor
            string decision, color;

            if      (paybackYears <= 5)  { decision = "yes";   color = "green";  }
            else if (paybackYears <= 10) { decision = "maybe"; color = "yellow"; }
            else                         { decision = "no";    color = "red";    }

            return new SolarResult
            {
                MonthlyBill            = monthlyBill,
                MonthlyConsumptionKWh  = Math.Round(monthlyKWh, 1),
                DailyConsumptionKWh    = Math.Round(dailyKWh, 2),
                RecommendedSystemKW    = systemKW,
                InstallationCost       = installationCost,
                MonthlySavings         = Math.Round(monthlySavings, 0),
                YearlySavings          = Math.Round(yearlySavings, 0),
                PaybackYears           = Math.Round(paybackYears, 1),
                RoiPercent             = Math.Round(roiPercent, 1),
                Decision               = decision,
                SuitabilityColor       = color,
                SummaryMessage         = string.Empty,
                ExplanationMessage     = string.Empty
            };
        }
    }
}
