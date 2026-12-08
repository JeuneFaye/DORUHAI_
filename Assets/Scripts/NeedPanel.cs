using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class NeedPanel : MonoBehaviour
{
    [SerializeField] List<NeedsUIElement> children;
    CharacterNeedsSystem character;

    void Update()
    {
        if (character == null)
        {
            return;
        }
        UpdatePanel(character);
    }

    public void SelectCharacter(CharacterNeedsSystem character)
    {
        this.character = character;
    }

    public void UpdatePanel(CharacterNeedsSystem charactershown)
    {
        for (int i = 0; i < children.Count; i++)
        {
            children[i].SetStatus(charactershown.needs[i].state);
        }
    }
}
