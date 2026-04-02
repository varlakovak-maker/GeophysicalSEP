using System;

namespace GeophysicalSEP.Models
{
    public class Measurement
    {
        public int MeasurementId { get; set; }
        public int PicketId { get; set; }
        public int EmployeeId { get; set; }
        public string SetupType { get; set; }
        public decimal? AbDistance { get; set; }
        public decimal? MnDistance { get; set; }
        public decimal? CurrentI { get; set; }
        public decimal? VoltageDeltaU { get; set; }
        public decimal? ResistanceRoK { get; set; }
        public DateTime MeasurementTime { get; set; }
        public string Notes { get; set; }
        public string EmployeeName { get; set; }

        public Measurement()
        {
            SetupType = "";
            Notes = "";
            EmployeeName = "";
        }

        public string TimeString
        {
            get { return MeasurementTime.ToString("dd.MM.yyyy HH:mm"); }
        }

        public string RoDisplay
        {
            get { return ResistanceRoK.HasValue ? ResistanceRoK.Value.ToString("F1") : "-"; }
        }
    }
}