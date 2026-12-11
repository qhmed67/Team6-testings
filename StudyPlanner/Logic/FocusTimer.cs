namespace StudyPlanner.Logic;

public class FocusTimer
{
    public const int FocusMinutes = 25;
    public const int RestMinutes = 5;

    public FocusPhase Phase { get; private set; } = FocusPhase.Focus;
    public int SecondsRemaining { get; private set; } = FocusMinutes * 60;
    public bool IsRunning { get; private set; }
    public int CompletedFocusSessions { get; private set; }

    public void Start()
    {
        IsRunning = true;
    }

    public void Pause()
    {
        IsRunning = false;
    }

    public void Reset()
    {
        Phase = FocusPhase.Focus;
        SecondsRemaining = FocusMinutes * 60;
        IsRunning = false;
    }

    public void TickSecond()
    {
        if (!IsRunning)
        {
            return;
        }

        SecondsRemaining--;

        if (SecondsRemaining > 0)
        {
            return;
        }

        if (Phase == FocusPhase.Focus)
        {
            Phase = FocusPhase.Rest;
            SecondsRemaining = RestMinutes * 60;
            CompletedFocusSessions++;
        }
        else
        {
            Phase = FocusPhase.Focus;
            SecondsRemaining = FocusMinutes * 60;
        }
    }
}
