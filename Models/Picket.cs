namespace GeophysicalSEP.Models
{
    public class Picket
    {
        public int PicketId { get; set; }
        public int ProfileId { get; set; }
        public string PicketNumber { get; set; }
        public decimal X { get; set; }
        public decimal Y { get; set; }
        public decimal? Z { get; set; }
        public decimal? DistanceFromStart { get; set; }

        public Picket()
        {
            PicketNumber = "";
        }
    }
}