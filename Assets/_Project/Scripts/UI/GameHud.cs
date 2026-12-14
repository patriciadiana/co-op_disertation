using UnityEngine;

/// <summary>
/// Minimal on-screen feedback: short messages ("Key inserted") and a marker while carrying a key.
/// Creates itself, so it needs no scene or prefab setup.
/// </summary>
public class GameHud : MonoBehaviour
{
    private static GameHud _instance;

    private string _message;
    private float _messageEndTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        var go = new GameObject(nameof(GameHud));
        DontDestroyOnLoad(go);
        _instance = go.AddComponent<GameHud>();
    }

    public static void Toast(string message, float seconds = 3f)
    {
        if (_instance == null) return;

        _instance._message = message;
        _instance._messageEndTime = Time.time + seconds;
    }

    private void OnGUI()
    {
        var label = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter };
        label.normal.textColor = Color.yellow;

        if (Time.time < _messageEndTime)
            GUI.Label(new Rect(Screen.width / 2 - 300, Screen.height - 140, 600, 40), _message, label);

        var inventory = PlayerInventory.Local;
        if (inventory != null && inventory.Object.IsValid && inventory.HasKey)
        {
            label.alignment = TextAnchor.MiddleLeft;
            GUI.Label(new Rect(20, 20, 400, 40), "Carrying a key", label);
        }
    }
}
