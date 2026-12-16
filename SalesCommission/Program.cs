using System;

// ========== EMPLOYEE DATA ==========
string employeeName = "Abdelrahman Mohamed";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";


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

    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = (netSales / monthlyTarget) * 100m;
    decimal commissionRate;

    if (targetAchievement < BelowTargetThreshold)
        commissionRate = NoCommissionRate;

    else if (targetAchievement < TargetAchievedThreshold)
        commissionRate = BelowTargetCommissionRate;

    else if (targetAchievement < OutstandingThreshold)
        commissionRate = TargetAchievedCommissionRate;

    else
        commissionRate = OutstandingCommissionRate;

    decimal originalCommission = netSales * commissionRate;


    // ========== REPORT ==========
    Console.WriteLine($"Employee: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales}");
}
else
{
    Console.WriteLine(errorMessage);
}
