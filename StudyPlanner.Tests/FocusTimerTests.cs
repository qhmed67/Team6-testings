using StudyPlanner.Logic;

namespace StudyPlanner.Tests;

public class FocusTimerTests
{
    [Fact]
    public void NewTimer_StartsWithFocusPhase()
    {
        FocusTimer timer = new FocusTimer();
        Assert.Equal(FocusPhase.Focus, timer.Phase);
        Assert.Equal(1500, timer.SecondsRemaining);
        Assert.False(timer.IsRunning);
    }

    [Fact]
    public void RunningTimer_CountsDown()
    {
        FocusTimer timer = new FocusTimer();
        timer.Start();
        timer.TickSecond();
        timer.TickSecond();
        Assert.Equal(1498, timer.SecondsRemaining);
    }

    [Fact]
    public void PausedTimer_DoesNotCountDown()
    {
        FocusTimer timer = new FocusTimer();
        timer.Start();
        timer.Pause();
        timer.TickSecond();
        Assert.Equal(1500, timer.SecondsRemaining);
    }

    [Fact]
    public void FinishedFocus_SwitchesToRest()
    {
        FocusTimer timer = new FocusTimer();
        timer.Start();
        for (int i = 0; i < 1500; i++)
        {
            timer.TickSecond();
        }

        Assert.Equal(FocusPhase.Rest, timer.Phase);
        Assert.Equal(300, timer.SecondsRemaining);
        Assert.Equal(1, timer.CompletedFocusSessions);
    }

    [Fact]
    public void FinishedRest_SwitchesBackToFocus()
    {
        FocusTimer timer = new FocusTimer();
        timer.Start();
        for (int i = 0; i < 1800; i++)
        {
            timer.TickSecond();
        }

        Assert.Equal(FocusPhase.Focus, timer.Phase);
        Assert.Equal(1500, timer.SecondsRemaining);
    }
}
