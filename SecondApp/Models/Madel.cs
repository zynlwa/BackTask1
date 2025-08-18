namespace SecondApp.Models
{
    public class Madel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int MarkaId { get; set; }
        public Marka? marka {  get; set; }
    }
}
