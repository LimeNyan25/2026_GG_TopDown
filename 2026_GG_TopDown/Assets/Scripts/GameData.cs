using UnityEngine;

public static class GameData
{
    public static int keys = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        Reset();
    }

    public static void Reset()
    {
        keys = 0;
    }
}