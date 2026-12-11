using System;
using System.Collections.Generic;
using StudyPlanner.Models;

namespace StudyPlanner.Logic;

public static class HolidayChecker
{
    public static bool IsHoliday(DateTime date, IEnumerable<Holiday> holidays)
    {
        return GetHolidayName(date, holidays).Length > 0;
    }

    public static string GetHolidayName(DateTime date, IEnumerable<Holiday> holidays)
    {
        foreach (Holiday holiday in holidays)
        {
            if (holiday.Date.Date == date.Date)
            {
                if (string.IsNullOrWhiteSpace(holiday.Name))
                {
                    return holiday.LocalName;
                }

                return holiday.Name;
            }
        }

        return string.Empty;
    }
}
