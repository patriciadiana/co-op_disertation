using Fusion;
using UnityEngine.SceneManagement;

/// <summary>
/// Local-peer handling of a scene change. Every peer runs <see cref="Apply"/> when a player requests a
/// transition: each peer prepares its own player, and only the scene authority actually loads the scene.
/// </summary>
public static class SceneTransitions
{
    /// <summary>Seed shared by all peers for the current transition, so procedural content matches.</summary>
    public static int Seed { get; private set; } = System.Environment.TickCount;

    public static void Apply(NetworkRunner runner, string sceneName, int seed)
    {
        Seed = seed;

        if (HidesPlayers(sceneName))
            DespawnLocalPlayer(runner);

        if (runner.IsSceneAuthority && !runner.SceneManager.IsBusy)
            runner.LoadScene(sceneName, LoadSceneMode.Single);
    }

    // The boat is driven directly, so players have no avatar there. The spawner recreates them in the main scene.
    private static bool HidesPlayers(string sceneName) => sceneName == SceneNames.Boat;

    private static void DespawnLocalPlayer(NetworkRunner runner)
    {
        if (!runner.TryGetPlayerObject(runner.LocalPlayer, out var player) || player == null) return;

        runner.SetPlayerObject(runner.LocalPlayer, null);
        runner.Despawn(player);
    }
}
