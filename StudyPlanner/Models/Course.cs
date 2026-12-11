namespace StudyPlanner.Models;

public class Course
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public int CreditHours { get; set; }
    public string Colour { get; set; } = "#1f7a70";
}
