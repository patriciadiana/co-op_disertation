using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button createRoomButton;
    [SerializeField] private Button joinRoomButton;
    [SerializeField] private Button quitButton;

    [SerializeField] private TMP_InputField roomNameInput;

    [SerializeField] private string defaultRoomName = "PrototypeRoom";

    private bool _isStarting;

    private void Start()
    {
        createRoomButton.onClick.AddListener(() => StartSession(GameMode.Host));
        joinRoomButton.onClick.AddListener(() => StartSession(GameMode.Client));
        quitButton.onClick.AddListener(QuitGame);

        if (roomNameInput != null && string.IsNullOrWhiteSpace(roomNameInput.text))
        {
            roomNameInput.text = defaultRoomName;
        }
    }

    private async void StartSession(GameMode mode)
    {
        if (_isStarting) return;
        _isStarting = true;

        SetButtonsInteractable(false);

        string sessionName = defaultRoomName;
        if (roomNameInput != null && !string.IsNullOrWhiteSpace(roomNameInput.text))
        {
            sessionName = roomNameInput.text.Trim();
        }

        var result = await PersistentBootstrap.Instance.StartSession(sessionName, mode);

        if (!result.Ok)
        {
            _isStarting = false;
            SetButtonsInteractable(true);
            Debug.LogError($"[MainMenu] StartSession failed: {result.ShutdownReason}");
            return;
        }
    }

    private void SetButtonsInteractable(bool interactable)
    {
        if (createRoomButton != null) createRoomButton.interactable = interactable;
        if (joinRoomButton != null) joinRoomButton.interactable = interactable;
        if (quitButton != null) quitButton.interactable = interactable;
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}