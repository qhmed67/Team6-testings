using StudyPlanner.Logic;
using StudyPlanner.Models;

namespace StudyPlanner.Tests;

public class AssignmentQueryTests
{
    private List<Assignment> Items()
    {
        return new List<Assignment>
        {
            new Assignment { Id = 1, Title = "Math homework", CourseCode = "MA101", DueDate = new DateTime(2026, 3, 10), Priority = AssignmentPriority.Low, Status = AssignmentStatus.Pending, Notes = "Algebra" },
            new Assignment { Id = 2, Title = "Code task", CourseCode = "CS101", DueDate = new DateTime(2026, 3, 1), Priority = AssignmentPriority.High, Status = AssignmentStatus.Pending, Notes = "Build the timer" },
            new Assignment { Id = 3, Title = "Code report", CourseCode = "CS101", DueDate = new DateTime(2026, 3, 5), Priority = AssignmentPriority.Medium, Status = AssignmentStatus.Completed, Notes = "Write results" }
        };
    }

    [Fact]
    public void Search_FindsTitleText()
    {
        List<Assignment> result = AssignmentQuery.Search(Items(), "math");
        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Fact]
    public void Search_FindsNotesText()
    {
        List<Assignment> result = AssignmentQuery.Search(Items(), "timer");
        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public void FilterByCourse_KeepsOneCourse()
    {
        List<Assignment> result = AssignmentQuery.FilterByCourse(Items(), "CS101");
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void FilterByStatus_KeepsPending()
    {
        List<Assignment> result = AssignmentQuery.FilterByStatus(Items(), AssignmentStatus.Pending);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void FilterByPriority_KeepsHigh()
    {
        List<Assignment> result = AssignmentQuery.FilterByPriority(Items(), AssignmentPriority.High);
        Assert.Single(result);
    }

    [Fact]
    public void FilterByDateRange_KeepsRange()
    {
        List<Assignment> result = AssignmentQuery.FilterByDateRange(Items(), new DateTime(2026, 3, 2), new DateTime(2026, 3, 9));
        Assert.Single(result);
        Assert.Equal(3, result[0].Id);
    }

    [Fact]
    public void SortByDueDate_OrdersOldestFirst()
    {
        List<Assignment> result = AssignmentQuery.SortByDueDate(Items());
        Assert.Equal(2, result[0].Id);
        Assert.Equal(1, result[2].Id);
    }

    [Fact]
    public void SortByPriority_PutsHighFirst()
    {
        List<Assignment> result = AssignmentQuery.SortByPriority(Items());
        Assert.Equal(2, result[0].Id);
        Assert.Equal(1, result[2].Id);
    }

    [Fact]
    public void Query_CombinesFilters()
    {
        List<Assignment> result = AssignmentQuery.Query(Items(), "code", "CS101", AssignmentStatus.Pending, null, null, null, false);
        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }
}
