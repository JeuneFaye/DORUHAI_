using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System;

[Serializable]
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
    private float hungerDepletionTime = 0f;
    private float funDepletionTime = 0f;

    //public float needsDamageDepletion = 10f;


    //SLIDERS AND LIST
    [SerializeField] public string Name;
    public List<NeedsContainer> needs;
    [SerializeField] NeedsUIElement hungerSlider;
    //[SerializeField] NeedsUIElement energySlider;
    [SerializeField] NeedsUIElement funSlider;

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
        hungerSlider = FindAnyObjectByType<NeedsUIElement>(); //CALLS THE SLIDER SCRIPT IN ORDER TO UPDATE IT
        funSlider = FindAnyObjectByType<NeedsUIElement>();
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
                    if (hungerDepletionTime >= 20f)
                    {
                        float hungerDamage = container.state -= 10f;
                        hungerDepletionTime = 0f;
                        hungerSlider.SetStatus(container.state);
                    }
                }
                else
                {
                    hungerDepletionTime = 0f; //RESETS TIMER FOR HUNGER
                }

                Food(container);
                break;
            
             //FUN DEPLETION AND REFILL
            case Needs.Fun:
                if (funDepletionTime >= 0f && container.state > 0)
                {
                    //DEPLETES FUN WHEN TIMER REACHES 20 SECS AND REDUCES ITS NUM BY CERTAIN AMOUNT
                    funDepletionTime += Time.deltaTime;
                    if (funDepletionTime >= 10f)
                    {
                        float funDamage = container.state -= 20f;
                        funDepletionTime = 0f;
                        funSlider.SetStatus(container.state);
                    }
                }
                else
                {
                    funDepletionTime = 0f; //RESTARTS TIMER FOR FUN
                }
                Fun(container);
                break;


        }
    }

    //FOOD TO REFILL HUNGER BAR
    public void Food(NeedsContainer container)
    {
        if (Input.GetKeyDown(KeyCode.F) && container.state >= 100)
        {
            container.state = Mathf.Clamp(container.state, 0f, 100f);
            Debug.Log("Your Character is full!");
            return;
        }

        if (Input.GetKeyDown(KeyCode.F)) // To add food everytime to press F until character is full
        {
            int food = 5;
            container.state = Mathf.Clamp(container.state + food, 0f, 100f);
            //Debug.Log($"Got food! + {food}");
            hungerDepletionTime = 0f;
            hungerSlider.SetStatus(container.state);
            return;
        }
    }

    //FUN TO REFILL FUN BAR
    public void Fun(NeedsContainer container)
    {
        if (Input.GetKeyDown(KeyCode.G) && container.state >= 100)
        {
            container.state = Mathf.Clamp(container.state, 0f, 100f);
            Debug.Log("Your Character is already happy!");
            return;
        }

        if (Input.GetKeyDown(KeyCode.G)) // To add fun
        {
            int fun = 10;
            container.state = Mathf.Clamp(container.state + fun, 0f, 100f);
            //Debug.Log($"Got fun! + {fun}");
            funDepletionTime = 0f;
            funSlider.SetStatus(container.state);
            return;
        }
    } // REMEMBER TO ADD FOR HYGIENE AND ENERGY

}


