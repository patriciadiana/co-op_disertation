using Fusion;
using UnityEngine;

public class SceneTransitionInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string sceneToLoad;

    public string GetPrompt() => "enter " + sceneToLoad;

    public void Interact(GameObject interactor)
    {
        var input = interactor.GetComponentInParent<PlayerInputHandler>();
        if (input == null || !input.HasInputAuthority) return;

        if (TransitionController.Instance == null) return;

        var playerObj = interactor.GetComponentInParent<NetworkObject>();
        if (playerObj == null) return;

        bool keepPlayer = sceneToLoad != "BoatPuzzleScene";
        TransitionController.Instance.LoadScene(sceneToLoad, keepPlayer, playerObj);
    }
}