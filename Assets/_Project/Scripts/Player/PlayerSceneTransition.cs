using Fusion;
using UnityEngine;

/// <summary>
/// Lets any player start a scene transition. The request is broadcast to every peer
/// because in Shared mode only the scene authority (master client) can load scenes.
/// </summary>
public class PlayerSceneTransition : NetworkBehaviour
{
    public override void Spawned()
    {
        // Players must survive scene loads; the transition logic decides when to despawn them.
        DontDestroyOnLoad(gameObject);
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
}
