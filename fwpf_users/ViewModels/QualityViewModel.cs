using CommunityToolkit.Mvvm.ComponentModel;
using fwpf_users.Models;
using MH1_HotelCore.Services;
using System.Collections.ObjectModel;
using fwpf_users.Services;

namespace fwpf_users.ViewModels
{
    public partial class QualityViewModel : ObservableObject
    {
        private readonly QualityReportService _service = new();

        public ObservableCollection<QualityRecord> QualityData { get; set; } = new();

        public QualityViewModel()
        {
            LoadQualityTable();
        }

        private void LoadQualityTable()
        {
            QualityData.Clear();

            var dtoList = _service.GetEmployeesQuality();

            foreach (var dto in dtoList)
            {
                QualityData.Add(new QualityRecord
                {
                    EmployeeName = dto.EmpName,
                    Department = dto.Dept,
                    AttendanceRate = dto.Attendance,
                    EvaluationScore = dto.Score,
                    ComplaintsCount = dto.Complaints,
                    LastEvaluationDate = dto.LastEval
                });
            }
        }
    }
}
