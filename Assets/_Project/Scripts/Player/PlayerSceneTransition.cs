using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Lets any player start a scene transition. The request is broadcast to every peer
/// because in Shared mode only the scene authority (master client) can load scenes.
/// Also removes the player avatar while a scene without avatars (the boat) is loaded.
/// </summary>
public class PlayerSceneTransition : NetworkBehaviour
{
    public override void Spawned()
    {
        // Players must survive scene loads; they decide themselves when to despawn.
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void Request(string sceneName)
    {
        if (!HasInputAuthority) return;

        RPC_ChangeScene(sceneName, Random.Range(0, int.MaxValue));
    }

    [Rpc(RpcSources.All, RpcTargets.All)]
    private void RPC_ChangeScene(string sceneName, int seed)
    {
        SceneTransitions.Apply(Runner, sceneName, seed);
    }

    // The boat is driven directly, so players have no avatar there. The spawner recreates them in the main scene.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == SceneNames.Boat && HasStateAuthority)
        {
            Runner.SetPlayerObject(Object.StateAuthority, null);
            Runner.Despawn(Object);
            return;
        }

        // Switching here, as soon as the scene is loaded, avoids a visible third-person frame.
        if (HasInputAuthority && TryGetComponent<PlayerLook>(out var look))
            look.SetFirstPerson(scene.name == SceneNames.Maze);
    }
}
