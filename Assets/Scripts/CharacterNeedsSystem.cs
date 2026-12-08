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
    [HideInInspector]
    public float hungerDepletionTime = 0f;
    private float energyDepletionTime = 0f;
    private float hygieneDepletionTime = 0f;
    private float funDepletionTime = 0f;

    //Trial

    private SelectCharacter selectCharacter;

    //SLIDERS AND LIST
    [SerializeField] public string Name;
    public List<NeedsContainer> needs;
    [SerializeField] public NeedsUIElement hungerSlider;
    [SerializeField] NeedsUIElement energySlider;
    [SerializeField] NeedsUIElement hygieneSlider;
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
                if (selectCharacter != null) //
                {
                    selectCharacter.Food();
                }
                //Food(container);
                break;

            case Needs.Energy:
                if (energyDepletionTime >= 0f && container.state > 0)
                {
                    //DEPLETES HUNGER REACHES ___ SECS AND REDUCES ITS NUM BY CERTAIN AMOUNT
                    energyDepletionTime += Time.deltaTime;
                    if (energyDepletionTime >= 30f)
                    {
                        float energyDamage = container.state -= 3f;
                        energyDepletionTime = 0f;
                        energySlider.SetStatus(container.state);
                    }
                }
                else
                {
                    energyDepletionTime = 0f; //RESETS TIMER FOR HUNGER
                }
                EnergyRefill(container);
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
                Soap(container);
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
                Fun(container);
                break;


        }
    }

    //FOOD TO REFILL HUNGER BAR
    /*public void Food(NeedsContainer container)
    {
        if (Input.GetKeyDown(KeyCode.F) && container.state >= 100) 
        {
            container.state = Mathf.Clamp(container.state, 0f, 100f);
            Debug.Log("Your Character is full!");
            //break; //
            return;
        }

        if (Input.GetKeyDown(KeyCode.F)) // To add food everytime to press F until character is full
        {
            int food = 5;
            container.state = Mathf.Clamp(container.state + food, 0f, 100f);
            //Debug.Log($"Got food! + {food}");
            hungerDepletionTime = 0f;
            hungerSlider.SetStatus(container.state);
            //break; 
            return;
        }

    }*/

    public void EnergyRefill(NeedsContainer container)
    {
        if (Input.GetKeyDown(KeyCode.R) && container.state >= 100)
        {
            container.state = Mathf.Clamp(container.state, 0f, 100f);
            Debug.Log("Your Character is fully energized!");
            return;
        }

        if (Input.GetKeyDown(KeyCode.R)) // To add energy
        {
            int energy = 5;
            container.state = Mathf.Clamp(container.state + energy, 0f, 100f);
            energyDepletionTime = 0f;
            energySlider.SetStatus(container.state);
            return;
        }
    }

    public void Soap(NeedsContainer container)
    {
        if (Input.GetKeyDown(KeyCode.T) && container.state >= 100)
        {
            container.state = Mathf.Clamp(container.state, 0f, 100f);
            Debug.Log("Your Character is Clean!");
            return;
        }

        if (Input.GetKeyDown(KeyCode.T)) // To add energy
        {
            int soap = 3;
            container.state = Mathf.Clamp(container.state + soap, 0f, 100f);
            hygieneDepletionTime = 0f;
            hygieneSlider.SetStatus(container.state);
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


