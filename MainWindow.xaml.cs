using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BillCalculatorApp.Models;
using BillCalculatorApp.Services;

namespace BillCalculatorApp
{
    public partial class MainWindow : Window
    {
        private readonly DataService _dataService;
        private List<BillingRecord> _records;
        private BillingRecord _selectedRecord = null;

        public MainWindow()
        {
            InitializeComponent();
            _dataService = new DataService();
            _records = new List<BillingRecord>();
            Loaded += MainWindow_Loaded;
            
            // Set default date
            txtMonthYear.Text = DateTime.Now.ToString("MMMM yyyy");
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            _records = _dataService.LoadRecords();
            RefreshDataGrid();
        }

        private void RefreshDataGrid()
        {
            dgHistory.ItemsSource = null;
            dgHistory.ItemsSource = _records.OrderByDescending(r => r.MonthYear).ToList();
        }

        private void Input_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Auto calculate on the fly for preview
            Calculate(false);
        }

        private bool Calculate(bool showErrors)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTotalBill.Text) || 
                    string.IsNullOrWhiteSpace(txtTotalUnits.Text) ||
                    string.IsNullOrWhiteSpace(txtSubmeterPrev.Text) ||
                    string.IsNullOrWhiteSpace(txtSubmeterCurr.Text))
                {
                    ResetOutputs();
                    return false;
                }

                if (decimal.TryParse(txtTotalBill.Text, out decimal totalBill) &&
                    decimal.TryParse(txtTotalUnits.Text, out decimal totalUnits) &&
                    decimal.TryParse(txtSubmeterPrev.Text, out decimal subPrev) &&
                    decimal.TryParse(txtSubmeterCurr.Text, out decimal subCurr))
                {
                    if (totalUnits <= 0)
                    {
                        if (showErrors) MessageBox.Show("Total units must be greater than zero.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return false;
                    }
                    if (subCurr < subPrev)
                    {
                        if (showErrors) MessageBox.Show("Current reading cannot be less than previous reading.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return false;
                    }

                    decimal actualPrice = totalBill / totalUnits;
                    decimal subUnits = subCurr - subPrev;
                    decimal subBill = subUnits * actualPrice;
                    decimal mainUnits = totalUnits - subUnits;
                    decimal mainBill = mainUnits * actualPrice;

                    lblActualPrice.Text = $"{actualPrice:F2} PKR";
                    lblSubmeterUnits.Text = $"{subUnits:F2} Units";
                    lblSubmeterBill.Text = $"{subBill:F2} PKR";
                    lblMainMeterUnits.Text = $"{mainUnits:F2} Units";
                    lblMainMeterBill.Text = $"{mainBill:F2} PKR";

                    return true;
                }
                else
                {
                    if (showErrors) MessageBox.Show("Please enter valid numerical values.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    ResetOutputs();
                    return false;
                }
            }
            catch (Exception ex)
            {
                if (showErrors) MessageBox.Show($"Calculation error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void ResetOutputs()
        {
            lblActualPrice.Text = "0.00 PKR";
            lblSubmeterUnits.Text = "0 Units";
            lblSubmeterBill.Text = "0.00 PKR";
            lblMainMeterUnits.Text = "0 Units";
            lblMainMeterBill.Text = "0.00 PKR";
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            if (Calculate(true))
            {
                if (string.IsNullOrWhiteSpace(txtMonthYear.Text))
                {
                    MessageBox.Show("Please enter a Month/Year.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                decimal totalBill = decimal.Parse(txtTotalBill.Text);
                decimal totalUnits = decimal.Parse(txtTotalUnits.Text);
                decimal subPrev = decimal.Parse(txtSubmeterPrev.Text);
                decimal subCurr = decimal.Parse(txtSubmeterCurr.Text);

                decimal actualPrice = totalBill / totalUnits;
                decimal subUnits = subCurr - subPrev;
                decimal subBill = subUnits * actualPrice;
                decimal mainUnits = totalUnits - subUnits;
                decimal mainBill = mainUnits * actualPrice;

                var newRecord = new BillingRecord
                {
                    MonthYear = txtMonthYear.Text,
                    TotalBill = totalBill,
                    TotalUnits = totalUnits,
                    SubmeterPrevious = subPrev,
                    SubmeterCurrent = subCurr,
                    ActualPricePerUnit = actualPrice,
                    SubmeterUnitsConsumed = subUnits,
                    SubmeterBill = subBill,
                    MainMeterUnitsConsumed = mainUnits,
                    MainMeterBill = mainBill
                };

                _records.Add(newRecord);
                _dataService.SaveRecords(_records);
                RefreshDataGrid();

                MessageBox.Show("Record saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                ClearInputs();
            }
        }

        private void ClearInputs()
        {
            _selectedRecord = null;
            txtTotalBill.Clear();
            txtTotalUnits.Clear();
            txtSubmeterPrev.Clear();
            txtSubmeterCurr.Clear();
            txtMonthYear.Text = DateTime.Now.ToString("MMMM yyyy");
            dgHistory.SelectedItem = null;
            ResetOutputs();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearInputs();
        }

        private void DgHistory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgHistory.SelectedItem is BillingRecord record)
            {
                _selectedRecord = record;
                txtMonthYear.Text = record.MonthYear;
                txtTotalBill.Text = record.TotalBill.ToString();
                txtTotalUnits.Text = record.TotalUnits.ToString();
                txtSubmeterPrev.Text = record.SubmeterPrevious.ToString();
                txtSubmeterCurr.Text = record.SubmeterCurrent.ToString();
                // Output labels will update automatically via TextChanged event
            }
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedRecord == null)
            {
                MessageBox.Show("Please select a record from the history to update.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (Calculate(true))
            {
                _selectedRecord.MonthYear = txtMonthYear.Text;
                _selectedRecord.TotalBill = decimal.Parse(txtTotalBill.Text);
                _selectedRecord.TotalUnits = decimal.Parse(txtTotalUnits.Text);
                _selectedRecord.SubmeterPrevious = decimal.Parse(txtSubmeterPrev.Text);
                _selectedRecord.SubmeterCurrent = decimal.Parse(txtSubmeterCurr.Text);
                
                _selectedRecord.ActualPricePerUnit = _selectedRecord.TotalBill / _selectedRecord.TotalUnits;
                _selectedRecord.SubmeterUnitsConsumed = _selectedRecord.SubmeterCurrent - _selectedRecord.SubmeterPrevious;
                _selectedRecord.SubmeterBill = _selectedRecord.SubmeterUnitsConsumed * _selectedRecord.ActualPricePerUnit;
                _selectedRecord.MainMeterUnitsConsumed = _selectedRecord.TotalUnits - _selectedRecord.SubmeterUnitsConsumed;
                _selectedRecord.MainMeterBill = _selectedRecord.MainMeterUnitsConsumed * _selectedRecord.ActualPricePerUnit;

                _dataService.SaveRecords(_records);
                RefreshDataGrid();

                MessageBox.Show("Record updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                ClearInputs();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedRecord == null)
            {
                MessageBox.Show("Please select a record to delete.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete the record for {_selectedRecord.MonthYear}?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                _records.Remove(_selectedRecord);
                _dataService.SaveRecords(_records);
                RefreshDataGrid();
                ClearInputs();
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (_records.Count == 0)
            {
                MessageBox.Show("No records to export.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                FileName = "BillingHistory",
                DefaultExt = ".csv",
                Filter = "CSV documents (.csv)|*.csv"
            };

            if (dialog.ShowDialog() == true)
            {
                _dataService.ExportToCsv(_records, dialog.FileName);
                MessageBox.Show("Export successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}