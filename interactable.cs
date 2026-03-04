using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using UnityEditor;
using UnityEngine;

public abstract class Interactable : Monobehaviour
{
    public bool useEvents;
    [SerializeField]
    public string promptMessage;

    public virtual string Onlook()
    {
        return promptMessage;
    }

    public void BaseInteract()
    {
        if(useEvents)
            GetComponent<InteractionEvent>().OnInteract.Invoke();
        Interact();
    }

    protected virtual void Interact()
    {
        
    }
}
