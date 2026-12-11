using System;

namespace StudyPlanner.Models;

public class StudySession
{
    public string CourseCode { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int Minutes { get; set; }
}
