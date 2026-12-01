using TMPro;
using UnityEngine;
using Fusion;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private TMP_Text promptText;

    private IInteractable currentTarget;

    void OnEnable()
    {
        if (interactor != null)
            interactor.OnTargetChanged += HandleTargetChanged;
    }

    void OnDisable()
    {
        if (interactor != null)
            interactor.OnTargetChanged -= HandleTargetChanged;
    }

    void Start()
    {
        promptRoot.SetActive(false);

        if (interactor == null)
        {
            Invoke(nameof(FindLocalPlayer), 0.5f);
        }
    }

    private void FindLocalPlayer()
    {
        PlayerInteractor[] allInteractors = FindObjectsByType<PlayerInteractor>();

        foreach (var i in allInteractors)
        {
            var netObj = i.GetComponentInParent<NetworkObject>();
            if (netObj != null && netObj.HasInputAuthority)
            {
                interactor = i;
                interactor.OnTargetChanged += HandleTargetChanged;
                break;
            }
        }
    }

    void HandleTargetChanged(IInteractable target)
    {
        currentTarget = target;
        Refresh();
    }

    void Update()
    {
        if (currentTarget != null)
            Refresh();
    }

    private void Refresh()
    {
        if (currentTarget == null)
        {
            Hide();
            return;
        }

        string prompt = currentTarget.GetPrompt();
        if (string.IsNullOrEmpty(prompt))
        {
            Hide();
            return;
        }

        promptText.text = $"Press [E] to {prompt}";
        promptRoot.SetActive(true);
    }

    private void Hide()
    {
        promptText.text = string.Empty;
        promptRoot.SetActive(false);
    }
}