internal static class TurnGauge
{
    private const float ReadyThreshold = 100f;

    internal static bool TryAdvance(ref float progress, float speed, float deltaTime)
    {
        if (speed == 0f || deltaTime == 0f)
            return false;

        double nextProgress = progress + (double)speed * deltaTime;
        if (nextProgress < ReadyThreshold)
        {
            progress = (float)nextProgress;
            return false;
        }

        progress = 0f;
        return true;
    }
}
