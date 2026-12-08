using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class MoveCharacterInput : MonoBehaviour
{
    [SerializeField] Camera mainCamera;
    [SerializeField] SelectCharacter selectCharacter;

    private void Update()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Input.GetMouseButtonDown(1))
        {
            Physics.Raycast(ray, out hit);

            selectCharacter.selectCharacter.destination = hit.point;
        }
    }
}
