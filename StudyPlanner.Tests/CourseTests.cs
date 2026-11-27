using StudyPlanner.Models;

namespace StudyPlanner.Tests;

public class CourseTests
{
    [Fact]
    public void NewCourse_HasEmptyCodeAndTitle()
    {
        var course = new Course();
        Assert.Equal(string.Empty, course.Code);
        Assert.Equal(string.Empty, course.Title);
    }

    [Fact]
    public void NewCourse_HasCreditHoursEqualToZero()
    {
        var course = new Course();
        Assert.Equal(0, course.CreditHours);
    }

    [Fact]
    public void Course_KeepsValuesThatWereSet()
    {
        var course = new Course { Code = "CS101", Title = "Intro", CreditHours = 3 };
        Assert.Equal("CS101", course.Code);
        Assert.Equal("Intro", course.Title);
        Assert.Equal(3, course.CreditHours);
    }
}
