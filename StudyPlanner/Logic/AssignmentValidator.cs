using System;
using System.Collections.Generic;
using StudyPlanner.Models;

namespace StudyPlanner.Logic;

public static class AssignmentValidator
{
    public static List<string> Validate(Assignment assignment, List<Course> courses, bool isNew)
    {
        List<string> errors = new List<string>();

        if (string.IsNullOrWhiteSpace(assignment.Title))
        {
            errors.Add("Assignment title is required.");
        }

        if (string.IsNullOrWhiteSpace(assignment.CourseCode))
        {
            errors.Add("Course is required.");
        }
        else if (!CourseExists(assignment.CourseCode, courses))
        {
            errors.Add("Choose a course that exists.");
        }

        if (!Enum.IsDefined(assignment.Type))
        {
            errors.Add("Choose a valid assignment type.");
        }

        if (assignment.DueDate == DateTime.MinValue)
        {
            errors.Add("Due date is required.");
        }
        else if (isNew && assignment.DueDate.Date < DateTime.Today)
        {
            errors.Add("Due date cannot be in the past for a new assignment.");
        }

        if (!Enum.IsDefined(assignment.Priority))
        {
            errors.Add("Choose a valid priority.");
        }

        if (!Enum.IsDefined(assignment.Status))
        {
            errors.Add("Choose a valid status.");
        }

        if (assignment.Notes != null && assignment.Notes.Length > 500)
        {
            errors.Add("Notes cannot be longer than 500 characters.");
        }

        return errors;
    }

    private static bool CourseExists(string courseCode, List<Course> courses)
    {
        foreach (Course course in courses)
        {
            if (string.Equals(course.Code, courseCode.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
