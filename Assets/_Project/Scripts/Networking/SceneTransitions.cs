using Fusion;
using UnityEngine.SceneManagement;

public static class SceneTransitions
{
    public static int Seed { get; private set; } = System.Environment.TickCount;

    public static string SpawnPointId { get; private set; }

    public static void Apply(NetworkRunner runner, string sceneName, int seed, string spawnPointId = null)
    {
        Seed = seed;
        SpawnPointId = spawnPointId;

        if (runner.IsSceneAuthority && !runner.SceneManager.IsBusy)
            runner.LoadScene(sceneName, LoadSceneMode.Single);
    }

    public static void SetSpawnPoint(string spawnPointId) => SpawnPointId = spawnPointId;

    public static void ClearSpawnPoint() => SpawnPointId = null;
}