namespace StudentApi.Models
{
    public class Hobbies
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public int YearsDoing { get; set; }
        public int WeeklyHours { get; set; }
        public string SkillLevel { get; set; } = "";
    }
}

