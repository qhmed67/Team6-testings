using System;
using System.Collections.Generic;
using StudyPlanner.Models;

namespace StudyPlanner.Logic;

public static class StudyLog
{
    public static int TotalMinutes(IEnumerable<StudySession> sessions)
    {
        int total = 0;

        foreach (StudySession session in sessions)
        {
            total += session.Minutes;
        }

        return total;
    }

    public static int TotalMinutesForCourse(IEnumerable<StudySession> sessions, string courseCode)
    {
        int total = 0;

        foreach (StudySession session in sessions)
        {
            if (string.Equals(session.CourseCode, courseCode, StringComparison.OrdinalIgnoreCase))
            {
                total += session.Minutes;
            }
        }

        return total;
    }

    public static Dictionary<string, int> MinutesPerCourse(IEnumerable<StudySession> sessions)
    {
        Dictionary<string, int> totals = new Dictionary<string, int>();

        foreach (StudySession session in sessions)
        {
            string code = session.CourseCode.Trim();
            if (string.IsNullOrEmpty(code))
            {
                code = "General";
            }

            if (!totals.ContainsKey(code))
            {
                totals[code] = 0;
            }

            totals[code] += session.Minutes;
        }

        return totals;
    }
}
