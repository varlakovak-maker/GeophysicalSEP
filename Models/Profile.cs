namespace GeophysicalSEP.Models
{
    public class Profile
    {
        public int ProfileId { get; set; }
        public int AreaId { get; set; }
        public string ProfileName { get; set; }
        public string ProfileType { get; set; }

        public Profile()
        {
            ProfileName = "";
            ProfileType = "профиль";
        }
    }
}