// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossMonthlySalesRevenue = 210_000m;
decimal returnedProductsValue = 6_000m;
decimal monthlySalesTarget = 120_000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossMonthlySalesRevenue < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProductsValue < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProductsValue > grossMonthlySalesRevenue)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlySalesTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}


if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossMonthlySalesRevenue - returnedProductsValue;
    decimal achievementPercentage = netSales / monthlySalesTarget * 100;
    decimal commissionRate = 0m;

    if (achievementPercentage < 50)
    {
        commissionRate = 0m;
    }
    else if (achievementPercentage >= 50 && achievementPercentage < 100)
    {
        commissionRate = 0.02m;
    }
    else if (achievementPercentage >= 100 && achievementPercentage < 150)
    {
        commissionRate = 0.05m;
    }
    else if (achievementPercentage >= 150)
    {
        commissionRate = 0.08m;
    }

    decimal originalCommission = netSales * commissionRate;

    decimal returnRate;
    if (grossMonthlySalesRevenue == 0)
    {
        returnRate = 0m;
    }
    else
    {
        returnRate = returnedProductsValue / grossMonthlySalesRevenue * 100;
    }

    decimal returnPenalty = 0m;

    if (returnRate > 10)
    {
        returnPenalty = originalCommission * 0.5m;
    }

    decimal finalCommission = originalCommission - returnPenalty;

    decimal performanceBonus = 0m;

    if (achievementPercentage >= 150 && returnRate <= 5)
    {
        performanceBonus = 2000m;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    string performanceStatus = "";

    if (achievementPercentage >= 150)
    {
        performanceStatus = "Outstanding";

    }
    else if (achievementPercentage >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (achievementPercentage >= 50)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    // ========== REPORT ==========
    string Currency = "EGP";
    Console.WriteLine("==================================================");
    Console.WriteLine("        MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine("Employee Name: {0}", employeeName);
    Console.WriteLine("Basic Salary: {0:N2} {1}", basicSalary, Currency);
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine("Gross Sales: {0:N2} {1}", grossMonthlySalesRevenue, Currency);
    Console.WriteLine("Returned Products: {0:N2} {1}", returnedProductsValue, Currency);
    Console.WriteLine("Net Sales: {0:N2} {1}", netSales, Currency);
    Console.WriteLine("Monthly Target: {0:N2} {1}", monthlySalesTarget, Currency);
    Console.WriteLine("Target Achievement: {0:F2}%", achievementPercentage);
    Console.WriteLine("Return Rate: {0:F2}%", returnRate);
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine("Commission Rate: {0:F2}%", commissionRate * 100);
    Console.WriteLine("Original Commission: {0:N2} {1}", originalCommission, Currency);
    Console.WriteLine("Commission Deduction: {0:N2} {1}", returnPenalty, Currency);
    Console.WriteLine("Final Commission: {0:N2} {1}", finalCommission, Currency);
    Console.WriteLine("Performance Bonus: {0:N2} {1}", performanceBonus, Currency);
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine("Final Compensation: {0:N2} {1}", finalCompensation, Currency);
    Console.WriteLine("Performance Status: {0}", performanceStatus);

}
else
{
    Console.WriteLine(errorMessage);
}

