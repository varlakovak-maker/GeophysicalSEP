namespace GeophysicalSEP.Models
{
    public class Area
    {
        public int AreaId { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public Area()
        {
            Name = "";
            Description = "";
        }
    }
}