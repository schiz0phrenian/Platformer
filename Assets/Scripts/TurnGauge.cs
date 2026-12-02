internal static class TurnGauge
{
    private const float ReadyThreshold = 100f;

    // A turn consumes the whole gauge, including any overshoot in the current frame.
    internal static bool TryAdvance(ref float progress, float speed, float deltaTime)
    {
        if (float.IsNaN(progress) || float.IsInfinity(progress) || progress < 0f)
            progress = 0f;

        if (float.IsNaN(speed) || float.IsInfinity(speed) || speed <= 0f ||
            float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime <= 0f)
            return false;

        double nextProgress = progress + (double)speed * deltaTime;
        if ((float)nextProgress < ReadyThreshold)
        {
            progress = (float)nextProgress;
            return false;
        }

        progress = 0f;
        return true;
    }
}
