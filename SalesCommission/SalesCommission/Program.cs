// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossMonthlySalesRevenue = 210_000m;
decimal returnedProductsValue = 6_000m;
decimal monthlySalesTarget = 120_000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if(isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossMonthlySalesRevenue - returnedProductsValue;
    decimal achievementPercentage = netSales / monthlySalesTarget * 100;
    decimal commisionRate = 0m;

    if (achievementPercentage < 50)
    {
        commisionRate = 0m;
    }
    else if (achievementPercentage >= 50 && achievementPercentage < 100)
    {
        commisionRate = 0.02m;
    }
    else if (achievementPercentage >= 100 && achievementPercentage < 150)
    {
        commisionRate = 0.05m;
    }
    else if (achievementPercentage >= 150)
    {
        commisionRate = 0.08m;
    }

    decimal originalCommission = netSales * commisionRate;

    // ========== REPORT ==========
    string Currency = "EGP";
    Console.WriteLine("Employee Name: {0}", employeeName);
    Console.WriteLine("Net Sales: {0:N2} {1}", netSales, Currency);
}
else
{

}

