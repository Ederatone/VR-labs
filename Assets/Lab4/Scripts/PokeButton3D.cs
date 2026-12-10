using Oculus.Interaction;
using UnityEngine;
using UnityEngine.Events;

public class PokeButton3D : MonoBehaviour
{
    public Transform cap;
    public float pressDepth = 0.015f;
    public UnityEvent onPressed;

    private PokeInteractable poke;
    private Vector3 capStart;

    private void Awake()
    {
        poke = GetComponentInChildren<PokeInteractable>();
        if (cap != null) capStart = cap.position;
        if (poke == null) Debug.LogWarning($"{name}: no PokeInteractable found, add Poke Interaction to this object");
    }

    private void OnEnable()
    {
        if (poke != null) poke.WhenStateChanged += OnStateChanged;
    }

    private void OnDisable()
    {
        if (poke != null) poke.WhenStateChanged -= OnStateChanged;
    }

    private void OnStateChanged(InteractableStateChangeArgs args)
    {
        if (args.NewState == InteractableState.Select)
        {
            if (cap != null) cap.position = capStart + Vector3.down * pressDepth;
            Debug.Log($"{name} pressed");
            onPressed.Invoke();
        }
        else if (args.PreviousState == InteractableState.Select && cap != null)
        {
            cap.position = capStart;
        }
    }
}
