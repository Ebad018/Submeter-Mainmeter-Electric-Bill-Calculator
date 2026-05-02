using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using BillCalculatorApp.Models;

namespace BillCalculatorApp.Services
{
    public class DataService
    {
        private readonly string _filePath;

        public DataService()
        {
            // Store data in the same directory as the executable
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "records.json");
        }

        public List<BillingRecord> LoadRecords()
        {
            if (!File.Exists(_filePath))
            {
                return new List<BillingRecord>();
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<BillingRecord>>(json) ?? new List<BillingRecord>();
            }
            catch (Exception ex)
            {
                // In a more robust app, log this error
                Console.WriteLine($"Error loading records: {ex.Message}");
                return new List<BillingRecord>();
            }
        }

        public void SaveRecords(List<BillingRecord> records)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(records, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving records: {ex.Message}");
                throw;
            }
        }

        public void ExportToCsv(List<BillingRecord> records, string exportPath)
        {
            try
            {
                using var writer = new StreamWriter(exportPath);
                // Write Header
                writer.WriteLine("MonthYear,TotalBill,TotalUnits,SubmeterPrevious,SubmeterCurrent,ActualPricePerUnit,SubmeterUnits,SubmeterBill,MainMeterUnits,MainMeterBill");

                foreach (var r in records)
                {
                    writer.WriteLine($"{Escape(r.MonthYear)},{r.TotalBill},{r.TotalUnits},{r.SubmeterPrevious},{r.SubmeterCurrent},{r.ActualPricePerUnit},{r.SubmeterUnitsConsumed},{r.SubmeterBill},{r.MainMeterUnitsConsumed},{r.MainMeterBill}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error exporting records: {ex.Message}");
                throw;
            }
        }

        private string Escape(string s)
        {
            if (s.Contains(",") || s.Contains("\""))
            {
                return $"\"{s.Replace("\"", "\"\"")}\"";
            }
            return s;
        }
    }
}
