using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System;

[Serializable]
public class NeedsContainer
{
     [Range(0,100)]
     public float state;
     public Needs needType;
     public NeedsContainer(Needs needs) 
     {
         needType = needs;
     }
}

public enum Needs
{
    Hunger,
    Energy,
    Hygiene,
    Fun
}

public class CharacterNeedsSystem : MonoBehaviour
{

    [SerializeField] public string Name;
    public List<NeedsContainer> needs;

    public const int CharacterNeedsCount = 4;

    [ContextMenu("Initialize Needs List")]
    public void InitNeeds()
    {
        needs = new List<NeedsContainer>();
        for (int i = 0; i < CharacterNeedsCount; i++)
        {
            needs.Add(new NeedsContainer((Needs)i));
        }
    }

}
