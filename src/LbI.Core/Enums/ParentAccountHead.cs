using System.ComponentModel;

namespace LbI.Enums
{
    public enum ParentAccountHead
    {
        [Description("Cylinder Upkeep & Coating")]
        CylinderUpkeepCoating= 1,
        [Description("Vehicle Upkeep & Paper Update")]
        VehicleUpkeepPaperUpdate,
        [Description("Monthly Expense & Bills")]
        MonthlyExpenseBills,
        [Description("Medical Gas")]
        MedicalGas,
        [Description("Major Expense")]
        MajorExpense,
        [Description("Miscellaneous Income")]
        MiscellaneousIncome,
        [Description("Overtime")]
        Overtime, 
        [Description("Vehicle Rent")]
        VehicleRent,
        [Description("Mobile Recharge")]
        MobileRecharge,
        [Description("Miscellaneous Expense")]
        MiscellaneousExpense,
        [Description("Printing & Stationary")]
        PrintingStationary,
        [Description("Conveyance")]
        Conveyance,
        [Description("Food Allowance & Entertainment")]
        FoodAllowanceEntertainment,
        [Description("Tips & Rush Charge")]
        TipsRushCharge,
        [Description("Fuel Expense")]
        FuelExpense,
        [Description("Toll (Flyover & Bridge)")]
        TollFlyoverBridge,
        [Description("Plant Tips")]
        PlantTips,
        [Description("Traffic Rush Charge & Lawsuit")]
        TrafficRushChargeLawsuit

    }
}
