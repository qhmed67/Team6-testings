using StudyPlanner.Logic;
using StudyPlanner.Models;

namespace StudyPlanner.Tests;

public class AssignmentValidatorTests
{
    private List<Course> Courses()
    {
        return new List<Course>
        {
            new Course { Code = "CS101", Title = "Programming", Instructor = "Dr Ali", CreditHours = 3, Colour = "#1f7a70" }
        };
    }

    private Assignment ValidAssignment()
    {
        return new Assignment
        {
            Title = "Homework 1",
            CourseCode = "CS101",
            Type = AssignmentType.Homework,
            DueDate = DateTime.Today.AddDays(2),
            Priority = AssignmentPriority.High,
            Status = AssignmentStatus.Pending,
            Notes = "Read chapter 1"
        };
    }

    [Fact]
    public void ValidAssignment_HasNoErrors()
    {
        List<string> errors = AssignmentValidator.Validate(ValidAssignment(), Courses(), true);
        Assert.Empty(errors);
    }

    [Fact]
    public void EmptyTitle_IsAnError()
    {
        Assignment item = ValidAssignment();
        item.Title = string.Empty;
        List<string> errors = AssignmentValidator.Validate(item, Courses(), true);
        Assert.Contains(errors, e => e.Contains("title"));
    }

    [Fact]
    public void UnknownCourse_IsAnError()
    {
        Assignment item = ValidAssignment();
        item.CourseCode = "XX999";
        List<string> errors = AssignmentValidator.Validate(item, Courses(), true);
        Assert.Contains(errors, e => e.Contains("course"));
    }

    [Fact]
    public void PastDueDateForNewAssignment_IsAnError()
    {
        Assignment item = ValidAssignment();
        item.DueDate = DateTime.Today.AddDays(-1);
        List<string> errors = AssignmentValidator.Validate(item, Courses(), true);
        Assert.Contains(errors, e => e.Contains("past"));
    }

    [Fact]
    public void PastDueDateForExistingAssignment_IsAllowed()
    {
        Assignment item = ValidAssignment();
        item.DueDate = DateTime.Today.AddDays(-1);
        List<string> errors = AssignmentValidator.Validate(item, Courses(), false);
        Assert.DoesNotContain(errors, e => e.Contains("past"));
    }

    [Fact]
    public void LongNotes_IsAnError()
    {
        Assignment item = ValidAssignment();
        item.Notes = new string('x', 501);
        List<string> errors = AssignmentValidator.Validate(item, Courses(), true);
        Assert.Contains(errors, e => e.Contains("Notes"));
    }

    [Fact]
    public void InvalidPriority_IsAnError()
    {
        Assignment item = ValidAssignment();
        item.Priority = (AssignmentPriority)99;
        List<string> errors = AssignmentValidator.Validate(item, Courses(), true);
        Assert.Contains(errors, e => e.Contains("priority"));
    }
}
