internal static class TurnGauge
{
    private const float ReadyThreshold = 100f;

    internal static bool TryAdvance(ref float progress, float speed, float deltaTime)
    {
        progress += speed * deltaTime;
        if (progress < ReadyThreshold)
            return false;

        progress = 0f;
        return true;
    }
}
