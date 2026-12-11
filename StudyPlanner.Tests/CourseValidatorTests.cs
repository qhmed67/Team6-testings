using StudyPlanner.Logic;
using StudyPlanner.Models;

namespace StudyPlanner.Tests;

public class CourseValidatorTests
{
    private Course ValidCourse()
    {
        return new Course
        {
            Code = "CS101",
            Title = "Programming",
            Instructor = "Dr Ali",
            CreditHours = 3,
            Colour = "#1f7a70"
        };
    }

    [Fact]
    public void ValidCourse_HasNoErrors()
    {
        List<string> errors = CourseValidator.Validate(ValidCourse());
        Assert.Empty(errors);
    }

    [Fact]
    public void EmptyCode_IsAnError()
    {
        Course course = ValidCourse();
        course.Code = " ";
        List<string> errors = CourseValidator.Validate(course);
        Assert.Contains(errors, e => e.Contains("code"));
    }

    [Fact]
    public void EmptyTitle_IsAnError()
    {
        Course course = ValidCourse();
        course.Title = string.Empty;
        List<string> errors = CourseValidator.Validate(course);
        Assert.Contains(errors, e => e.Contains("title"));
    }

    [Fact]
    public void EmptyInstructor_IsAnError()
    {
        Course course = ValidCourse();
        course.Instructor = string.Empty;
        List<string> errors = CourseValidator.Validate(course);
        Assert.Contains(errors, e => e.Contains("Instructor"));
    }

    [Fact]
    public void CreditHoursBelowRange_IsAnError()
    {
        Course course = ValidCourse();
        course.CreditHours = 0;
        List<string> errors = CourseValidator.Validate(course);
        Assert.Contains(errors, e => e.Contains("Credit hours"));
    }

    [Fact]
    public void CreditHoursAboveRange_IsAnError()
    {
        Course course = ValidCourse();
        course.CreditHours = 7;
        List<string> errors = CourseValidator.Validate(course);
        Assert.Contains(errors, e => e.Contains("Credit hours"));
    }

    [Fact]
    public void ColourOutsidePresetList_IsAnError()
    {
        Course course = ValidCourse();
        course.Colour = "#000000";
        List<string> errors = CourseValidator.Validate(course);
        Assert.Contains(errors, e => e.Contains("colour"));
    }

    [Fact]
    public void ManyProblems_ReturnManyErrors()
    {
        Course course = new Course();
        List<string> errors = CourseValidator.Validate(course);
        Assert.True(errors.Count >= 4);
    }
}
