using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.ViewModels
{
    public class ChartDataViewModel
    {
        public string? Name { get; set; }

        public double Data { get; set; }

        public string? Label { get; set; }
        public DateTime Date { get; set; }

        public double Value { get; set; }

        public double Value1 { get; set; }

        public double Size { get; set; }

        public double High { get; set; }

        public double Low { get; set; }

        public bool IsSummary { get; set; }

        public string? Department { get; set; }

        public string? Image { get; set; }

        public List<double>? EmployeeAges { get; set; }

        public Brush? Color { get; set; }

        public double Percentage { get; set; }
        public ChartDataViewModel(string department, List<double> employeeAges)
        {
            Department = department;
            EmployeeAges = employeeAges;
        }

        public ChartDataViewModel(string name, double value)
        {
            Name = name;
            Value = value;
        }

        public ChartDataViewModel(string name, double value, Brush color, double percentage)
        {
            Name = name;
            Value = value;
            Color = color;
            Percentage = percentage;
        }

        public ChartDataViewModel(string name, double value, string image)
        {
            Name = name;
            Value = value;
            Image = image;
        }

        public ChartDataViewModel(string name, double value, double horizontalErrorValue, double verticalErrorValue)
        {
            Name = name;
            Value = value;
            High = horizontalErrorValue;
            Low = verticalErrorValue;
        }

        public ChartDataViewModel(string name, double value, double size)
        {
            Name = name;
            Value = value;
            Size = size;
        }

        public ChartDataViewModel()
        {

        }
        public ChartDataViewModel(DateTime date, double value, double size)
        {
            Date = date;
            Value = value;
            Size = size;
        }

        public ChartDataViewModel(double value, double value1, double size)
        {
            Value1 = value;
            Value = value1;
            Size = size;
        }

        public ChartDataViewModel(double value1, double value, double size, string label)
        {
            Value1 = value1;
            Value = value;
            Size = size;
            Label = label;
        }

        public ChartDataViewModel(string name, double high, double low, double open, double close)
        {
            Name = name;
            High = high;
            Low = low;
            Value = open;
            Size = close;
        }

        public ChartDataViewModel(double name, double high, double low, double open, double close)
        {
            Data = name;
            High = high;
            Low = low;
            Value = open;
            Size = close;
        }

        public ChartDataViewModel(DateTime date, double high, double low, double open, double close)
        {
            Date = date;
            High = high;
            Low = low;
            Value = open;
            Size = close;
        }
        public ChartDataViewModel(double value, double size)
        {
            Value = value;
            Size = size;
        }
        public ChartDataViewModel(DateTime dateTime, double value)
        {
            Date = dateTime;
            Value = value;
        }

        public ChartDataViewModel(string name, double value, bool isSummary)
        {
            Name = name;
            Value = value;
            IsSummary = isSummary;
        }
    }
}
