using SecondApp.MentorApp.Models;

namespace SecondApp.MentorApp.ViewModels
{
    public class HomeVm
    {
        public Hero Hero { get; set; }
        public List<WhyUs> WhyUses { get; set; }
        public List<Feature> Features { get; set; }
    }
}
