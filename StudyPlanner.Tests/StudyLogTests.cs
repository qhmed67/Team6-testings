using StudyPlanner.Logic;
using StudyPlanner.Models;

namespace StudyPlanner.Tests;

public class StudyLogTests
{
    private List<StudySession> Sessions()
    {
        return new List<StudySession>
        {
            new StudySession { CourseCode = "CS101", Date = new DateTime(2026, 3, 1), Minutes = 25 },
            new StudySession { CourseCode = "CS101", Date = new DateTime(2026, 3, 2), Minutes = 25 },
            new StudySession { CourseCode = "MA101", Date = new DateTime(2026, 3, 2), Minutes = 50 }
        };
    }

    [Fact]
    public void TotalMinutes_AddsAllSessions()
    {
        int total = StudyLog.TotalMinutes(Sessions());
        Assert.Equal(100, total);
    }

    [Fact]
    public void TotalMinutesForCourse_AddsOneCourse()
    {
        int total = StudyLog.TotalMinutesForCourse(Sessions(), "CS101");
        Assert.Equal(50, total);
    }

    [Fact]
    public void MinutesPerCourse_GroupsByCourse()
    {
        Dictionary<string, int> totals = StudyLog.MinutesPerCourse(Sessions());
        Assert.Equal(50, totals["CS101"]);
        Assert.Equal(50, totals["MA101"]);
    }
}
