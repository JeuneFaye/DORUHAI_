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
        }
    }


    public void Food()
    {
        //ONLY UPDATES THE SELECTED CHARACTER'S NEED BAR (HUNGER, FUN, HYGIENE, ENERGY)
        if (Input.GetKeyDown(KeyCode.F) && needbar.needs[0].state >= 100) 
        {
            needbar.needs[0].state = Mathf.Clamp(needbar.needs[0].state, 0f, 100f);
            Debug.Log("Your Character is full!");
            //break; //
            return;
        }

        if (Input.GetKeyDown(KeyCode.F)) // To add food everytime to press F until character is full
        {
            int food = 5;
            needbar.needs[0].state = Mathf.Clamp(needbar.needs[0].state + food, 0f, 100f);
            //Debug.Log($"Got food! + {food}");
            needbar.hungerDepletionTime = 0f;
            //needbar.hungerSlider.SetStatus(needbar.needs[0].state);
            //break; 
            return;
        }
    }
}
