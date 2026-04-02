namespace GeophysicalSEP.Models
{
    public class Equipment
    {
        public int EquipmentId { get; set; }
        public int EquipmentTypeId { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Manufacturer { get; set; }
        public string TypeName { get; set; }

        public Equipment()
        {
            Model = "";
            SerialNumber = "";
            Manufacturer = "";
            TypeName = "";
        }

        public string DisplayName => $"{Model} №{SerialNumber}";
    }
}