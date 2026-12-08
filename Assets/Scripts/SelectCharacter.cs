using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class SelectCharacter : MonoBehaviour
{
    public NavMeshAgent selectCharacter;
    [SerializeField] Camera mainCamera;

    [SerializeField] TextMeshProUGUI characterName;
    [SerializeField] NeedPanel needPanel;

    private CharacterNeedsSystem needbar;
 
    //private NeedsContainer needsContainer = new NeedsContainer(Needs.Hunger);


    public void Update()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(ray, out hit))
            {
                NavMeshAgent newAgent = hit.transform.GetComponent<NavMeshAgent>();
                if (newAgent != null)
                {
                    selectCharacter = newAgent;
                    needbar = newAgent.GetComponent<CharacterNeedsSystem>();
                    characterName.text = newAgent.GetComponent<CharacterNeedsSystem>().Name;
                    needPanel.SelectCharacter(selectCharacter.GetComponent<CharacterNeedsSystem>());

                }
            }
        }
        if (needbar != null)
        {
            //Debug.Log("This works for this specific character");
            Food();
            EnergyRefill();
            Soap();
            Fun();
        }
    }


    public void Food()
    {
        //ONLY UPDATES THE SELECTED CHARACTER'S NEED BAR (HUNGER, FUN, HYGIENE, ENERGY)
        if (Input.GetKeyDown(KeyCode.F) && needbar.needs[0].state >= 100) 
        {
            needbar.needs[0].state = Mathf.Clamp(needbar.needs[0].state, 0f, 100f);
            Debug.Log("Your Character is full!");
            return;
        }

        if (Input.GetKeyDown(KeyCode.F)) // To add food everytime to press F until character is full
        {
            int food = 5;
            needbar.needs[0].state = Mathf.Clamp(needbar.needs[0].state + food, 0f, 100f);
            needbar.hungerDepletionTime = 0f;
            return;
        }
    }

    public void EnergyRefill()
    {
        if (Input.GetKeyDown(KeyCode.R) && needbar.needs[1].state >= 100)
        {
            needbar.needs[1].state = Mathf.Clamp(needbar.needs[1].state, 0f, 100f);
            Debug.Log("Your Character is fully energized!");
            return;
        }

        if (Input.GetKeyDown(KeyCode.R)) // To add energy
        {
            needbar.energyDepletionTime = 0f;
            int energy = 3;
            needbar.needs[1].state = Mathf.Clamp(needbar.needs[1].state + energy, 0f, 100f);
            return;
        }
    }

    public void Soap()
    {
        if (Input.GetKeyDown(KeyCode.T) && needbar.needs[2].state >= 100)
        {
            needbar.needs[2].state = Mathf.Clamp(needbar.needs[2].state, 0f, 100f);
            Debug.Log("Your Character is Clean!");
            return;
        }

        if (Input.GetKeyDown(KeyCode.T)) // To add energy
        {
            needbar.hygieneDepletionTime = 0f;
            int soap = 10;
            needbar.needs[2].state = Mathf.Clamp(needbar.needs[2].state + soap, 0f, 100f);
            return;
        }
    }

    public void Fun()
    {
        if (Input.GetKeyDown(KeyCode.G) && needbar.needs[3].state >= 100)
        {
            needbar.needs[3].state = Mathf.Clamp(needbar.needs[3].state, 0f, 100f);
            Debug.Log("Your Character is already happy!");
            return;
        }

        if (Input.GetKeyDown(KeyCode.G)) // To add energy
        {
            needbar.funDepletionTime = 0f;
            int fun = 8;
            needbar.needs[3].state = Mathf.Clamp(needbar.needs[3].state + fun, 0f, 100f);
            return;
        }
    }
}
