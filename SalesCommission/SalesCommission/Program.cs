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

    // ========== REPORT ==========
    string Currency = "EGP";
    Console.WriteLine("Employee Name: {0}", employeeName);
    Console.WriteLine("Net Sales: {0:N2} {1}", netSales, Currency);
}
else
{

}

