using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System;

[System.Serializable]
public class NeedsContainer
{
    [Range(0, 100)] 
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
    //TIMERS
    
    [HideInInspector] public float hungerDepletionTime = 0f;
    [HideInInspector] public float energyDepletionTime = 0f;
    [HideInInspector] public float hygieneDepletionTime = 0f;
    [HideInInspector] public float funDepletionTime = 0f;

    //Trial

    private SelectCharacter selectCharacter;

    //SLIDERS AND LIST
    [SerializeField] public string Name;
    public List<NeedsContainer> needs;
    [SerializeField] public NeedsUIElement hungerSlider;
    [SerializeField] public NeedsUIElement energySlider;
    [SerializeField] public NeedsUIElement hygieneSlider;
    [SerializeField] public NeedsUIElement funSlider;

    public const int CharacterNeedsCount = 4;

    [ContextMenu("Initialize Needs List")] // TO SHOW NEEDS LIST IN INSPECTOR
    public void InitNeeds()
    {
        needs = new List<NeedsContainer>();
        for (int i = 0; i < CharacterNeedsCount; i++)
        {
            needs.Add(new NeedsContainer((Needs)i));
        }
    }

    private void Start()
    {
        
        hungerSlider = GameObject.Find("Hunger").GetComponent<NeedsUIElement>(); //CALLS THE SLIDER SCRIPT IN ORDER TO UPDATE IT
        energySlider = GameObject.Find("Energy").GetComponent<NeedsUIElement>();
        hygieneSlider = GameObject.Find("Hygiene").GetComponent<NeedsUIElement>();
        funSlider = GameObject.Find("Fun").GetComponent<NeedsUIElement>();
    }

    private void Update()
    {
        foreach (NeedsContainer container in needs)
        {
            NeedsDamage(container); //TO BE ABLE TO PASS IT TO THE SWITCH STATEMENTS
        }
    }

    public void NeedsDamage(NeedsContainer container)
    {
        switch (container.needType)
        {
            //HUNGER DEPLETION AND REFILL
            case Needs.Hunger:

                if (hungerDepletionTime >= 0f && container.state > 0)
                {
                    //DEPLETES HUNGER REACHES ___ SECS AND REDUCES ITS NUM BY CERTAIN AMOUNT
                    hungerDepletionTime += Time.deltaTime;
                    if (hungerDepletionTime >= 30f)
                    {
                        float hungerDamage = container.state -= 5f;
                        hungerDepletionTime = 0f;
                        hungerSlider.SetStatus(container.state);
                    }
                }
                else
                {
                    hungerDepletionTime = 0f; //RESETS TIMER FOR HUNGER
                }

                /*if (selectCharacter != null)
                {
                    selectCharacter.Food();
                }*/
                break;

            case Needs.Energy:
                if (energyDepletionTime >= 0f && container.state > 0)
                {
                    //DEPLETES HUNGER REACHES ___ SECS AND REDUCES ITS NUM BY CERTAIN AMOUNT
                    energyDepletionTime += Time.deltaTime;
                    if (energyDepletionTime >= 30f)
                    {
                        float energyDamage = container.state -= 5f;
                        energyDepletionTime = 0f;
                        energySlider.SetStatus(container.state);
                    }
                }
                else
                {
                    energyDepletionTime = 0f; //RESETS TIMER FOR HUNGER
                }
                break;

            case Needs.Hygiene:
                if (hygieneDepletionTime >= 0f && container.state > 0)
                {
                    //DEPLETES HUNGER REACHES ___ SECS AND REDUCES ITS NUM BY CERTAIN AMOUNT
                    hygieneDepletionTime += Time.deltaTime;
                    if (hygieneDepletionTime >= 40f)
                    {
                        float hygieneDamage = container.state -= 5f;
                        hygieneDepletionTime = 0f;
                        hygieneSlider.SetStatus(container.state);
                    }
                }
                else
                {
                    hygieneDepletionTime = 0f; //RESETS TIMER FOR HUNGER
                }
                break;


            //FUN DEPLETION AND REFILL
            case Needs.Fun:
                if (funDepletionTime >= 0f && container.state > 0)
                {
                    //DEPLETES FUN WHEN TIMER REACHES 20 SECS AND REDUCES ITS NUM BY CERTAIN AMOUNT
                    funDepletionTime += Time.deltaTime;
                    if (funDepletionTime >= 40f)
                    {
                        float funDamage = container.state -= 10f;
                        funDepletionTime = 0f;
                        funSlider.SetStatus(container.state);
                    }
                }
                else
                {
                    funDepletionTime = 0f; //RESTARTS TIMER FOR FUN
                }
                break;


        }
    }

}


