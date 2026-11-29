using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class NeedPanel : MonoBehaviour
{
    [SerializeField] List<NeedsUIElement> children;
    [SerializeField] CharacterNeedsSystem character;

    // Update is called once per frame
    void Update()
    {
        UpdatePanel(character);
    }

    public void UpdatePanel(CharacterNeedsSystem character)
    {
        for (int i = 0; i < children.Count; i++)
        {
            children[i].SetStatus(character.needs[i].state);
        }
    }
}
