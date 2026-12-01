using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionController : MonoBehaviour
{
    public static TransitionController Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void LoadScene(string sceneName, bool keepPlayer, NetworkObject playerObj = null)
    {
        var runner = PersistentBootstrap.ActiveRunner;
        if (runner == null || !runner.IsSceneAuthority) return;

        if (playerObj == null)
            runner.TryGetPlayerObject(runner.LocalPlayer, out playerObj);

        if (playerObj == null)
        {
            runner.LoadScene(sceneName, LoadSceneMode.Single);
            return;
        }

        if (keepPlayer)
        {
            DontDestroyOnLoad(playerObj.gameObject);
        }
        else
        {
            runner.SetPlayerObject(runner.LocalPlayer, null);
            runner.Despawn(playerObj);
            Debug.Log($"[Transition] Despawned player → {sceneName}");
        }

        runner.LoadScene(sceneName, LoadSceneMode.Single);
    }

    public void EnterPuzzle(string sceneName)
    {
        LoadScene(sceneName, sceneName != "BoatPuzzleScene");
    }

    public void ExitPuzzle(string sceneName = "MainScene")
    {
        LoadScene(sceneName, true);
    }
}