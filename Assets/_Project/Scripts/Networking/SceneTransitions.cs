using Fusion;
using UnityEngine.SceneManagement;

/// <summary>
/// Local-peer handling of a scene change. Every peer runs <see cref="Apply"/> when a player requests a
/// transition, but only the scene authority actually loads the scene.
/// </summary>
public static class SceneTransitions
{
    /// <summary>Seed shared by all peers for the current transition, so procedural content matches.</summary>
    public static int Seed { get; private set; } = System.Environment.TickCount;

    public static void Apply(NetworkRunner runner, string sceneName, int seed)
    {
        Seed = seed;

        if (runner.IsSceneAuthority && !runner.SceneManager.IsBusy)
            runner.LoadScene(sceneName, LoadSceneMode.Single);
    }
}
