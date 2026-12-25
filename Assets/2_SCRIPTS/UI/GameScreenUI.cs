using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;

//using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class GameScreenUI : MonoBehaviour //NetworkBehaviour
{
    [Header("Interaction UI")]
    //[SerializeField] bool interacted = false;
    [SerializeField] GameObject interactionUI;
    [SerializeField] TextMeshProUGUI interactionHintText;
    [SerializeField] TextMeshProUGUI interactionText;
    [SerializeField] Image interactIndicator;
    //[SerializeField] float targetingTime;
    //[SerializeField] float FillAmount;
    //private GameObject lastInteractedObject = null;
    //private GameObject currentTargetObject = null;
    //private bool shouldShowUI = true;
    //private KeyCode interactionKey = KeyCode.E;
    //private KeyCode interactionBoxKey = KeyCode.Mouse0;

    [Header("Puzzeles")]
    [SerializeField] private GameObject[] puzzles = new GameObject[3];

    [Header("Plot System")]
    [SerializeField] private List<GameObject> _hintObjects;
    [Header("Death System")]
    [SerializeField] private GameObject blackScreen;
    [SerializeField] private GameObject blackLogoScreen;

    public GameObject GetPuzzleWindow(int index)
    {
        return puzzles[index];
    }

    public GameObject GetBlackScreen()
    {
        return blackScreen;
    }

    public GameObject GetBlackLogoScreen()
    {
        return blackLogoScreen;
    }

    /// <summary>
    /// Server request to change interaction description
    /// </summary>
    /// <param name="newText"></param>
    public void RequestChangeInteractDescription(string newText)
    {
        interactionText.text = newText;
    }

    /// <summary>
    /// Server request to change interaction hint
    /// </summary>
    /// <param name="newText"></param>
    public void RequestChangeInteractHint(string newText)
    {
        interactionHintText.text = newText;
    }

    /// <summary>
    /// Server request to change interact Indicator state
    /// </summary>
    /// <param name="newText"></param>
    public void RequestChangeInteractIndicatorState(bool newState)
    {
        interactIndicator.gameObject.SetActive(newState);
    }

    ///// <summary>
    ///// Server request to change interact Indicator Fill Amount
    ///// </summary>
    ///// <param name="newText"></param>
    //public void RequestChangeInteractIndicatorFill(float target, float delta)
    //{
    //    interactIndicator.fillAmount = Mathf.MoveTowards(interactIndicator.fillAmount, target, delta);
    //}

    /// <summary>
    /// Server request to change interact Indicator value
    /// </summary>
    /// <param name="newValue"></param>
    public void RequestChangeInteractIndicatorValue(float newValue)
    {
        interactIndicator.fillAmount = newValue;
    }

    public void GetInteractIndicator(out GameObject indicator)
    {
        indicator = interactIndicator.gameObject;
        //return interactIndicator.gameObject;
    }

    /// <summary>
    /// Server request to change interactionUI object state
    /// </summary>
    /// <param name="newText"></param>
    public void RequestChangeInteractUI(bool hitSomething)
    {
        interactionUI.SetActive(hitSomething);
    }

    public bool InteractionFillIsOne()
    {
        return interactIndicator.fillAmount == 1;
    }

    public List<GameObject> GetHintObjects() => _hintObjects;
}
