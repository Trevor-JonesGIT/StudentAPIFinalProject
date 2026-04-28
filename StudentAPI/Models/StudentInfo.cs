namespace StudentApi.Models
{
    public class StudentInfo
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "Trevor Jones";
        public string CollegeProgram { get; set; } = "Contemporary Programming";
        public string YearInProgram { get; set; } = "2027 Graduation";
        public string FavoriteMajorCourse { get; set; } = "Computer Programming";
        public string FavoriteElectiveCourse { get; set; } = "Interpersonal Communications";
    }
}
