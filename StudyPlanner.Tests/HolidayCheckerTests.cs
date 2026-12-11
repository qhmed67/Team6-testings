using StudyPlanner.Logic;
using StudyPlanner.Models;

namespace StudyPlanner.Tests;

public class HolidayCheckerTests
{
    private List<Holiday> Holidays()
    {
        return new List<Holiday>
        {
            new Holiday { Date = new DateTime(2026, 1, 1, 9, 0, 0), Name = "New Year", LocalName = "New Year", CountryCode = "EG" }
        };
    }

    [Fact]
    public void SameDay_IsAHoliday()
    {
        bool result = HolidayChecker.IsHoliday(new DateTime(2026, 1, 1, 18, 30, 0), Holidays());
        Assert.True(result);
    }

    [Fact]
    public void OtherDay_IsNotAHoliday()
    {
        bool result = HolidayChecker.IsHoliday(new DateTime(2026, 1, 2), Holidays());
        Assert.False(result);
    }

    [Fact]
    public void GetHolidayName_ReturnsName()
    {
        string name = HolidayChecker.GetHolidayName(new DateTime(2026, 1, 1), Holidays());
        Assert.Equal("New Year", name);
    }
}
