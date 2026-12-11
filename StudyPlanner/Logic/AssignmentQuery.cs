using System;
using System.Collections.Generic;
using System.Linq;
using StudyPlanner.Models;

namespace StudyPlanner.Logic;

public static class AssignmentQuery
{
    public static List<Assignment> Search(IEnumerable<Assignment> assignments, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return assignments.ToList();
        }

        string value = text.Trim();
        return assignments
            .Where(a => a.Title.Contains(value, StringComparison.OrdinalIgnoreCase)
                || a.Notes.Contains(value, StringComparison.OrdinalIgnoreCase)
                || a.CourseCode.Contains(value, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public static List<Assignment> FilterByCourse(IEnumerable<Assignment> assignments, string courseCode)
    {
        if (string.IsNullOrWhiteSpace(courseCode) || courseCode == "All")
        {
            return assignments.ToList();
        }

        return assignments
            .Where(a => string.Equals(a.CourseCode, courseCode, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public static List<Assignment> FilterByStatus(IEnumerable<Assignment> assignments, AssignmentStatus? status)
    {
        if (status == null)
        {
            return assignments.ToList();
        }

        return assignments.Where(a => a.Status == status.Value).ToList();
    }

    public static List<Assignment> FilterByPriority(IEnumerable<Assignment> assignments, AssignmentPriority? priority)
    {
        if (priority == null)
        {
            return assignments.ToList();
        }

        return assignments.Where(a => a.Priority == priority.Value).ToList();
    }

    public static List<Assignment> FilterByDateRange(IEnumerable<Assignment> assignments, DateTime? from, DateTime? to)
    {
        IEnumerable<Assignment> result = assignments;

        if (from != null)
        {
            result = result.Where(a => a.DueDate.Date >= from.Value.Date);
        }

        if (to != null)
        {
            result = result.Where(a => a.DueDate.Date <= to.Value.Date);
        }

        return result.ToList();
    }

    public static List<Assignment> SortByDueDate(IEnumerable<Assignment> assignments)
    {
        return assignments.OrderBy(a => a.DueDate).ToList();
    }

    public static List<Assignment> SortByPriority(IEnumerable<Assignment> assignments)
    {
        return assignments.OrderBy(a => a.Priority).ThenBy(a => a.DueDate).ToList();
    }

    public static List<Assignment> Query(
        IEnumerable<Assignment> assignments,
        string text,
        string courseCode,
        AssignmentStatus? status,
        AssignmentPriority? priority,
        DateTime? from,
        DateTime? to,
        bool sortByPriority)
    {
        List<Assignment> result = Search(assignments, text);
        result = FilterByCourse(result, courseCode);
        result = FilterByStatus(result, status);
        result = FilterByPriority(result, priority);
        result = FilterByDateRange(result, from, to);

        if (sortByPriority)
        {
            return SortByPriority(result);
        }

        return SortByDueDate(result);
    }
}
