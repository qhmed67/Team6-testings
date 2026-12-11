using System;

namespace StudyPlanner.Models;

public class Assignment
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public AssignmentType Type { get; set; } = AssignmentType.Homework;
    public DateTime DueDate { get; set; }
    public AssignmentPriority Priority { get; set; } = AssignmentPriority.Medium;
    public AssignmentStatus Status { get; set; } = AssignmentStatus.Pending;
    public string Notes { get; set; } = string.Empty;
}
