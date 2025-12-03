using BjornCoffee.Entities;
using Org.BouncyCastle.Utilities.IO;

namespace BjornCoffee.Models
{
    public static class DataRequestModel
    {
        public static SiteSetting SiteSetting { get; set; } = new SiteSetting();
        public static List<Branches> Branches { get; set; } = new List<Branches>();
        public static List<Slider> Sliders { get; set; } = new List<Slider>();
        public static About About { get; set; } = new About();
        public static List<Blog> Blogs { get; set; } = new List<Blog>();    
        public static void ClearData()
        {
            SiteSetting = null;
            Branches = new List<Branches>();
            Sliders = new List<Slider>();
            About = null;
            Blogs = new List<Blog>();


        }
    }
}
