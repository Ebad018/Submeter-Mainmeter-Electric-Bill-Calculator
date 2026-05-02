using System;
using System.Text.Json.Serialization;

namespace BillCalculatorApp.Models
{
    public class BillingRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        
        public string MonthYear { get; set; } = DateTime.Now.ToString("MMMM yyyy");

        // Inputs
        public decimal TotalBill { get; set; }
        public decimal TotalUnits { get; set; }
        public decimal SubmeterPrevious { get; set; }
        public decimal SubmeterCurrent { get; set; }

        // Calculations
        public decimal ActualPricePerUnit { get; set; }
        public decimal SubmeterUnitsConsumed { get; set; }
        public decimal SubmeterBill { get; set; }
        public decimal MainMeterUnitsConsumed { get; set; }
        public decimal MainMeterBill { get; set; }
    }
}
