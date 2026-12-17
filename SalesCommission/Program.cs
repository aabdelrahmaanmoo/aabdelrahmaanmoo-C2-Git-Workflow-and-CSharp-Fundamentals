using System;

// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== COMMISSION CONSTANTS ==========
    const decimal BelowTargetThreshold = 50m;
    const decimal TargetAchievedThreshold = 100m;
    const decimal OutstandingThreshold = 150m;

    const decimal NoCommissionRate = 0m;
    const decimal BelowTargetCommissionRate = 0.02m;
    const decimal TargetAchievedCommissionRate = 0.05m;
    const decimal OutstandingCommissionRate = 0.08m;

    const decimal ReturnRateThreshold = 10m;
    const decimal CommissionPenaltyRate = 0.50m;

    const decimal BonusAmount = 2000m;
    const decimal BonusReturnRateThreshold = 5m;

    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = (netSales / monthlyTarget) * 100m;
    decimal commissionRate;

    if (targetAchievement < BelowTargetThreshold)
    {
        commissionRate = NoCommissionRate;
    }
    else if (targetAchievement < TargetAchievedThreshold)
    {
        commissionRate = BelowTargetCommissionRate;
    }
    else if (targetAchievement < OutstandingThreshold)
    {
        commissionRate = TargetAchievedCommissionRate;
    }
    else
    {
        commissionRate = OutstandingCommissionRate;
    }

    decimal originalCommission = netSales * commissionRate;

    decimal returnRate = 0m;

    if (grossSales != 0m)
    {
        returnRate = (returnedProducts / grossSales) * 100m;
    }

    decimal commissionDeduction = 0m;

    if (returnRate > ReturnRateThreshold)
    {
        commissionDeduction = originalCommission * CommissionPenaltyRate;
    }

    decimal finalCommission = originalCommission - commissionDeduction;

    decimal performanceBonus = 0m;

    if (targetAchievement >= OutstandingThreshold && returnRate <= BonusReturnRateThreshold)
    {
        performanceBonus = BonusAmount;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    // ========== REPORT ==========
    Console.WriteLine("============================================");
    Console.WriteLine("     MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("============================================");

    Console.WriteLine($"{"Employee Name:",-24}{employeeName}");
    Console.WriteLine($"{"Basic Salary:",-24}{basicSalary:N2} EGP");

    Console.WriteLine("--------------------------------------------");

    Console.WriteLine($"{"Gross Sales:",-24}{grossSales:N2} EGP");
    Console.WriteLine($"{"Returned Products:",-24}{returnedProducts:N2} EGP");
    Console.WriteLine($"{"Net Sales:",-24}{netSales:N2} EGP");
    Console.WriteLine($"{"Monthly Target:",-24}{monthlyTarget:N2} EGP");
    Console.WriteLine($"{"Target Achievement:",-24}{targetAchievement:F2}%");

    Console.WriteLine("--------------------------------------------");

    Console.WriteLine($"{"Return Rate:",-24}{returnRate:F2}%");
    Console.WriteLine($"{"Commission Rate:",-24}{commissionRate:P2}");
    Console.WriteLine($"{"Original Commission:",-24}{originalCommission:N2} EGP");
    Console.WriteLine($"{"Commission Deduction:",-24}{commissionDeduction:N2} EGP");
    Console.WriteLine($"{"Final Commission:",-24}{finalCommission:N2} EGP");
    Console.WriteLine($"{"Performance Bonus:",-24}{performanceBonus:N2} EGP");

    Console.WriteLine("--------------------------------------------");

    Console.WriteLine($"{"Final Compensation:",-24}{finalCompensation:N2} EGP");

    string performanceStatus;

    if (targetAchievement >= OutstandingThreshold)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= TargetAchievedThreshold)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= BelowTargetThreshold)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    Console.WriteLine($"{"Performance Status:",-24}{performanceStatus}");
    Console.WriteLine("============================================");
}
else
{
    Console.WriteLine(errorMessage);
}
