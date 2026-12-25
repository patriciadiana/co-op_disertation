using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Threading.Tasks;

public class PersistentBootstrap : Singleton<PersistentBootstrap>
{
    [SerializeField] private NetworkRunner runnerPrefab;
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string gameplayScene = "MainScene";

    public NetworkRunner Runner { get; private set; }
    public static NetworkRunner ActiveRunner => Instance != null ? Instance.Runner : null;

    private INetworkSceneManager _sceneManager;

    protected override async void Awake()
    {
        base.Awake();

        if (Instance != this) return;

        Runner = Instantiate(runnerPrefab);
        DontDestroyOnLoad(Runner.gameObject);

        _sceneManager = Runner.GetComponents(typeof(MonoBehaviour))
            .OfType<INetworkSceneManager>()
            .FirstOrDefault();

        if (_sceneManager == null)
        {
            _sceneManager = Runner.gameObject.AddComponent<NetworkSceneManagerDefault>();
        }

        await SceneManager.LoadSceneAsync(mainMenuScene);
    }

    public async Task<StartGameResult> StartSession(string sessionName, GameMode mode)
    {
        var args = new StartGameArgs
        {
            GameMode = mode,
            SessionName = sessionName,
            SceneManager = _sceneManager,
            Scene = SceneRef.FromIndex(
                SceneUtility.GetBuildIndexByScenePath(gameplayScene))
        };

        var result = await Runner.StartGame(args);
        if (!result.Ok)
            Debug.LogError($"[Bootstrap] StartGame failed: {result.ShutdownReason}");

        return result;
    }
}