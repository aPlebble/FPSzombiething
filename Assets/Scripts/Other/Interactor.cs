using NUnit.Framework.Internal.Execution;
using UnityEngine;

interface IInteractable // Every interactable object will have this
{
    public void Interact();
}
public class Interactor : MonoBehaviour
{
    public Transform InteractorSource;
    public float InteractorRange; // Dictates how close you have to be to interact
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) // Checks if player pressing E
        {
            Debug.Log("pressed E");
            Ray r = new Ray(InteractorSource.position,InteractorSource.forward); // Raycast created with position and direction of InteractorSource
            if (Physics.Raycast(r, out RaycastHit hitinfo, InteractorRange)) // If detects collider
            {
                Debug.Log("Detected collider");
                if (hitinfo.collider.gameObject.TryGetComponent(out IInteractable InteractObject)) // Uses collision information to attempt an interaction
                {
                    Debug.Log("Attempting Interaction...");
                    InteractObject.Interact(); // Calls Interact function
                    Debug.Log("INTERACTOR RAYCAST HAS HIT" + hitinfo.collider.gameObject.name);
                }
                else
                {
                    Debug.Log("INTERACTION FAILED");
                }
            }
        }


    }
}
