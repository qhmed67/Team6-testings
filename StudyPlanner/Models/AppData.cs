using System.Collections.Generic;

namespace StudyPlanner.Models;

public class AppData
{
    public List<Course> Courses { get; set; } = new List<Course>();
    public List<Assignment> Assignments { get; set; } = new List<Assignment>();
    public List<StudySession> StudySessions { get; set; } = new List<StudySession>();
    public List<Holiday> ManualHolidays { get; set; } = new List<Holiday>();
}
