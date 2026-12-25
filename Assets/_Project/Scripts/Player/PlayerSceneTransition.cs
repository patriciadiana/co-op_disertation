using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == SceneNames.Boat && HasStateAuthority)
        {
            Runner.SetPlayerObject(Object.StateAuthority, null);
            Runner.Despawn(Object);
            return;
        }

        if (HasInputAuthority && TryGetComponent<PlayerLook>(out var look))
            look.SetFirstPerson(scene.name == SceneNames.Maze);
    }
}
