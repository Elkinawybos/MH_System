using System;
using System.Collections.ObjectModel;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;

namespace fwpf_users.ViewModels
{
    public class HotelDashboardControlViewModel
    {
        // KPIs
        public int AttendanceToday { get; private set; }
        public int ConfirmedAbsence { get; private set; }
        public decimal SalesToday { get; private set; }
        public int ComplaintsToday { get; private set; }

        // Charts (قيم افتراضية لتجنب CS8618)
        public PlotModel AttendancePieModel { get; private set; } = new();
        public PlotModel SalesLineModel { get; private set; } = new();
        public PlotModel ComplaintsBarModel { get; private set; } = new();
        public PlotModel EfficiencyBarModel { get; private set; } = new();

        // Sales details
        public ObservableCollection<SalesDetailItem> SalesDetails { get; private set; } = new();

        public HotelDashboardControlViewModel()
        {
            LoadKPIs();
            LoadAttendanceChart();
            LoadSalesChart();
            LoadComplaintsChart();
            LoadEfficiencyChart();
            LoadSalesDetails();
        }

        private void LoadKPIs()
        {
            AttendanceToday = 120;
            ConfirmedAbsence = 15;
            SalesToday = 5400.75m;
            ComplaintsToday = 3;
        }

        private void LoadAttendanceChart()
        {
            AttendancePieModel = new PlotModel { Title = "توزيع الحضور" };
            var pie = new PieSeries
            {
                Slices =
                {
                    new PieSlice("حاضر", AttendanceToday) { Fill = OxyColors.Lime },
                    new PieSlice("غائب", ConfirmedAbsence) { Fill = OxyColors.OrangeRed }
                }
            };
            AttendancePieModel.Series.Add(pie);
        }

        private void LoadSalesChart()
        {
            SalesLineModel = new PlotModel { Title = "المبيعات اليومية" };

            var today = new LineSeries { Title = "اليوم", Color = OxyColors.SkyBlue };
            today.Points.Add(new DataPoint(0, (double)SalesToday));

            var yesterday = new LineSeries { Title = "الأمس", Color = OxyColors.Gray };
            yesterday.Points.Add(new DataPoint(0, 4800));

            SalesLineModel.Series.Add(today);
            SalesLineModel.Series.Add(yesterday);
        }

        private void LoadComplaintsChart()
        {
            ComplaintsBarModel = new PlotModel { Title = "الشكاوى" };

            var catAxis = new CategoryAxis { Position = AxisPosition.Left };
            catAxis.Labels.Add("جديدة");
            catAxis.Labels.Add("قيد المعالجة");
            catAxis.Labels.Add("مغلقة");

            var valAxis = new LinearAxis { Position = AxisPosition.Bottom, Minimum = 0 };

            var barSeries = new BarSeries
            {
                Items =
                {
                    new BarItem(1),
                    new BarItem(1),
                    new BarItem(1)
                }
            };

            ComplaintsBarModel.Axes.Add(catAxis);
            ComplaintsBarModel.Axes.Add(valAxis);
            ComplaintsBarModel.Series.Add(barSeries);
        }

        private void LoadEfficiencyChart()
        {
            EfficiencyBarModel = new PlotModel { Title = "فعالية الأقسام" };

            var catAxis = new CategoryAxis { Position = AxisPosition.Left };
            var valAxis = new LinearAxis { Position = AxisPosition.Bottom, Minimum = 0 };

            var barSeries = new BarSeries();

            catAxis.Labels.Add("الاستقبال");
            barSeries.Items.Add(new BarItem(85));

            catAxis.Labels.Add("الهاوس كيبنج");
            barSeries.Items.Add(new BarItem(78));

            catAxis.Labels.Add("الصيانة");
            barSeries.Items.Add(new BarItem(92));

            EfficiencyBarModel.Axes.Add(catAxis);
            EfficiencyBarModel.Axes.Add(valAxis);
            EfficiencyBarModel.Series.Add(barSeries);
        }

        private void LoadSalesDetails()
        {
            SalesDetails.Clear();

            SalesDetails.Add(new() { ProductName = "وجبة إفطار", PaymentMethod = "كاش", TotalRevenue = 1500, TotalUnitsSold = 30 });
            SalesDetails.Add(new() { ProductName = "غداء", PaymentMethod = "فيزا", TotalRevenue = 2200, TotalUnitsSold = 25 });
            SalesDetails.Add(new() { ProductName = "مشروبات", PaymentMethod = "كاش", TotalRevenue = 800, TotalUnitsSold = 40 });
        }
    }

    public class SalesDetailItem
    {
        public string ProductName { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal TotalRevenue { get; set; }
        public int TotalUnitsSold { get; set; }
    }
}
