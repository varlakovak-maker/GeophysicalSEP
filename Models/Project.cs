using System;

namespace GeophysicalSEP.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public int ContractId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Manager { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public Project()
        {
            Name = "";
            Location = "";
            Manager = "";
        }

        public string DisplayName
        {
            get
            {
                string start = StartDate.HasValue ? StartDate.Value.ToString("dd.MM.yyyy") : "";
                string end = EndDate.HasValue ? EndDate.Value.ToString("dd.MM.yyyy") : "";
                return $"{Name} ({start}-{end})";
            }
        }
    }
}