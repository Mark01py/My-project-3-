using UnityEngine;

// qualquer objeto que o player possa usar apertando E (portas, alavancas, baus...)
public interface IInteractable
{
    string Prompt { get; }
    bool CanInteract(GameObject interactor);
    void Interact(GameObject interactor);
}
