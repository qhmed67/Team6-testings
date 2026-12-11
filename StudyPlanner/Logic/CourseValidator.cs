using System;
using System.Collections.Generic;
using StudyPlanner.Models;

namespace StudyPlanner.Logic;

public static class CourseValidator
{
    public static readonly string[] PresetColours =
    {
        "#14213d",
        "#1f7a70",
        "#e07a1f",
        "#d9383a",
        "#3a6ea5",
        "#4c956c"
    };

    public static List<string> Validate(Course course)
    {
        List<string> errors = new List<string>();

        if (string.IsNullOrWhiteSpace(course.Code))
        {
            errors.Add("Course code is required.");
        }

        if (string.IsNullOrWhiteSpace(course.Title))
        {
            errors.Add("Course title is required.");
        }

        if (string.IsNullOrWhiteSpace(course.Instructor))
        {
            errors.Add("Instructor name is required.");
        }

        if (course.CreditHours < 1 || course.CreditHours > 6)
        {
            errors.Add("Credit hours must be between 1 and 6.");
        }

        if (!IsPresetColour(course.Colour))
        {
            errors.Add("Choose a colour from the preset list.");
        }

        return errors;
    }

    private static bool IsPresetColour(string colour)
    {
        if (string.IsNullOrWhiteSpace(colour))
        {
            return false;
        }

        foreach (string preset in PresetColours)
        {
            if (string.Equals(preset, colour.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
