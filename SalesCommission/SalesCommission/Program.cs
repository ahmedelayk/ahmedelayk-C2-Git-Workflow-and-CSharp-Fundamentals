// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossMonthlySalesRevenue = 210_000m;
decimal returnedProductsValue = 6_000m;
decimal monthlySalesTarget = 120_000m;

// ========== VALIDATION ==========
bool isValid = false;
string errorMessage = "";

if (basicSalary < 0)
{
    errorMessage = "Error: Basic salary cannot be negative.";
}

if (grossMonthlySalesRevenue < 0)
{
    errorMessage = "Error: Gross sales cannot be negative.";
}

if (returnedProductsValue < 0)
{
    errorMessage = "Error: Returned products value cannot be negative.";
}

if (returnedProductsValue > grossMonthlySalesRevenue)
{
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}

if (monthlySalesTarget <= 0)
{
    errorMessage = "Error: Monthly target must be greater than zero.";
}


if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossMonthlySalesRevenue - returnedProductsValue;

    // ========== REPORT ==========
    string Currency = "EGP";
    Console.WriteLine("Employee Name: {0}", employeeName);
    Console.WriteLine("Net Sales: {0:N2} {1}", netSales, Currency);
}
else
{
    Console.WriteLine(errorMessage);
}

