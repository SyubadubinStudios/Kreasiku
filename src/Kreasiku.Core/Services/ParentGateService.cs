namespace Kreasiku.Core.Services;

public sealed record ParentGateChallenge(string Question, int ExpectedAnswer);

/// <summary>
/// Child-safe Parent Gate protecting external exports, playtime limits, and age configuration.
/// </summary>
public sealed class ParentGateService
{
    private readonly Random _rng = new();

    public ParentGateChallenge CreateChallenge()
    {
        int a = _rng.Next(4, 10);
        int b = _rng.Next(3, 9);
        return new ParentGateChallenge($"{a} × {b} = ?", a * b);
    }

    public static bool Verify(ParentGateChallenge challenge, string? userInput)
    {
        if (string.IsNullOrWhiteSpace(userInput)) return false;
        return int.TryParse(userInput.Trim(), out int parsed) && parsed == challenge.ExpectedAnswer;
    }
}
