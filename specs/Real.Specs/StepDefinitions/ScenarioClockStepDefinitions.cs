using Real.Support;

namespace Real.StepDefinitions;

[Binding]
public class ScenarioClockStepDefinitions
{
    private readonly ScenarioClock _clock;

    public ScenarioClockStepDefinitions(ScenarioClock clock)
    {
        _clock = clock;
    }

    [Given("que hoje é {DateTime}")]
    public void GivenToday(DateTime today)
    {
        _clock.Today = today;
    }
}
