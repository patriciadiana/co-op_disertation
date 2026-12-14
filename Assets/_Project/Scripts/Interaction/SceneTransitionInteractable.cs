using UnityEngine;

public class SceneTransitionInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string sceneToLoad;

    public string GetPrompt() => "enter " + sceneToLoad;

    public void Interact(GameObject interactor)
    {
        var transition = interactor.GetComponentInParent<PlayerSceneTransition>();
        if (transition != null)
            transition.Request(sceneToLoad);
    }
}