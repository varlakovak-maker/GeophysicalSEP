using System;

namespace GeophysicalSEP.Models
{
    public class Measurement
    {
        public int MeasurementId { get; set; }
        public int PicketId { get; set; }
        public int EmployeeId { get; set; }
        public int? GeneratorId { get; set; }
        public int? MeterId { get; set; }
        public string SetupType { get; set; }
        public decimal? AbDistance { get; set; }
        public decimal? MnDistance { get; set; }
        public decimal? CoefficientK { get; set; }
        public decimal? CurrentI { get; set; }
        public decimal? VoltageDeltaU { get; set; }
        public decimal? ResistanceRoK { get; set; }
        public DateTime MeasurementTime { get; set; }
        public string Notes { get; set; }
        public string DataFileLink { get; set; }

        public string EmployeeName { get; set; }
        public string GeneratorName { get; set; }
        public string MeterName { get; set; }

        public Measurement()
        {
            SetupType = "";
            Notes = "";
            DataFileLink = "";
            EmployeeName = "";
            GeneratorName = "";
            MeterName = "";
        }

        public string TimeString => MeasurementTime.ToString("dd.MM.yyyy HH:mm");
        public string RoDisplay => ResistanceRoK.HasValue ? ResistanceRoK.Value.ToString("F1") : "-";
    }
}