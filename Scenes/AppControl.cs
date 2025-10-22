using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AppControl : MonoBehaviour
{
    public TMP_Text diceCounter;
    private int diceCount;
    public GameObject DicePrefab;
    public Transform DiceHolder;
    //private DiceController[] allDice;
    private List<DiceController> activeDice = new List<DiceController>();

    public Transform playSheet;
    private Segment[] allSegments;

    public Material[] XPMatLHS;
    public Material[] XPMatRHS;

    public TMP_Text uiText;
    public GameObject brokenButton;
    public GameObject cancelBreakingButton;
    public GameObject repairButton;
    public GameObject cancelRepairingButton;
    public GameObject moveButton;
    public GameObject cancelMovingButton;
    private string altering = "";
    private DiceController movingDice = null;


    public TMP_Text resultField;

    private InputAction click;
    private InputAction pointerPos;
    //private Autostede currAutostede;

    // On Start, Create a Pool of Dice and add them to the array
    void Start()
    {
        allSegments = playSheet.GetComponentsInChildren<Segment>();
        activeDice.AddRange(DiceHolder.GetComponentsInChildren<DiceController>());
        GenerateDice();
        click = InputSystem.actions.FindAction("Click");
        pointerPos = InputSystem.actions.FindAction("Point");

        foreach (Segment seg in allSegments)
        {
            if (seg.transform.parent.name == "Module One" || seg.transform.parent.name == "Frame")
            {
                foreach (XPNode xp in seg.XPNodes)
                {
                    xp.SetMaterials(XPMatLHS);
                    xp.Reset();
                }
            }
            if (seg.transform.parent.name == "Module Two" || seg.transform.parent.name == "Social")
            {
                foreach (XPNode xp in seg.XPNodes)
                {
                    xp.SetMaterials(XPMatRHS);
                    xp.Reset();
                }
            }
        }
        ResetDice();

        // currAutostede = GameObject.Find("Autostede").GetComponent<Autostede>();
    }

    private void GenerateDice()
    {
        diceCount = int.Parse(diceCounter.text);
        int currDice = DiceHolder.childCount;

        if (currDice > diceCount)
        {
            int toKill = currDice - diceCount;
            for (int i = 0; i < toKill; i++)
            {
                GameObject thisOne = DiceHolder.GetChild(i).gameObject;
                activeDice.Remove(thisOne.GetComponent<DiceController>());
                Destroy(thisOne);
            }
            activeDice.TrimExcess();
        }
        else if (currDice < diceCount)
        {
            int toMake = diceCount - currDice;
            GameObject newOne;
            for (int i = 0; i < toMake; i++)
            {
                newOne = Instantiate(DicePrefab, DiceHolder);
                activeDice.Add(newOne.GetComponent<DiceController>());
            }

        }

        

        foreach (DiceController die in activeDice)
        {
            die.allSegments = allSegments;
        }

    }

    void Update()
    {
        if (click.WasReleasedThisFrame())
        {
            RaycastHit checkSegment;
            if (Physics.Raycast(Camera.main.ScreenPointToRay(pointerPos.ReadValue<Vector2>()), out checkSegment, 100, LayerMask.GetMask("Play Sheet"), QueryTriggerInteraction.Collide))
            {
                Segment gotSegment = checkSegment.transform.GetComponent<Segment>();
                if (gotSegment != null)
                {
                    Debug.Log("Clicked on Segment " + gotSegment.transform.name + " on " + gotSegment.transform.parent.name);
                    if (altering == "break") { gotSegment.BreakSegment(); CancelAlteringSegment(); }
                    if (altering == "repair") { gotSegment.RepairSegment(); CancelAlteringSegment(); }

                    if (gotSegment.HasDie)
                    {
                        if (altering == "move")
                        {
                            if (movingDice == null)
                            {
                                movingDice = gotSegment.GetDie();
                                gotSegment.NoDice();
                            }
                        }
                        else
                        {
                            int success = gotSegment.UseSegment();
                            if (success < 1) resultField.text = "Critical Failure";
                            else if (success == 1) resultField.text = "Failure";
                            else if (success == 2) resultField.text = "Partial Success";
                            else if (success == 3) resultField.text = "Full Success!";
                            else if (success > 3) resultField.text = "Critical Success!";
                        }
                    }
                    else
                    {
                        if (altering == "move")
                        {
                            movingDice.transform.SetPositionAndRotation(gotSegment.transform.position, movingDice.transform.rotation);
                            gotSegment.NewDie(movingDice);
                            movingDice.mySegment = gotSegment;
                            movingDice = null;
                        }
                        else Debug.Log("Has No Dice");
                    }
                }
            }
        }
    }
    


    public void ResetDice()
    {
        Debug.Log(activeDice.Count);
        foreach (DiceController die in activeDice)
        {
            if (!die.gameObject.activeSelf) die.gameObject.SetActive(true);
            die.Reset();
        }
    }

    public void StartAlteringSegment(string alter)
    {
        if (altering != "") CancelAlteringSegment();

        altering = alter;

        if (altering == "break")
        {

            brokenButton.SetActive(false);

            cancelBreakingButton.SetActive(true);

            uiText.text = "<<< Breaking Segments >>>";
            uiText.gameObject.SetActive(true);

        }
        else if (altering == "repair")
        {
            repairButton.SetActive(false);

            cancelRepairingButton.SetActive(true);
            uiText.text = "<<< Repairing Segments >>>";
            uiText.gameObject.SetActive(true);
        }
        else if (altering == "move")
        {
            moveButton.SetActive(false);

            cancelMovingButton.SetActive(true);
            uiText.text = "<<< Moving Dice >>>";
            uiText.gameObject.SetActive(true);
        }
    }

    public void CancelAlteringSegment()
    {
        cancelBreakingButton.SetActive(false);
        brokenButton.SetActive(true);

        cancelRepairingButton.SetActive(false);
        repairButton.SetActive(true);

        cancelMovingButton.SetActive(false);
        moveButton.SetActive(true);

        uiText.gameObject.SetActive(false);

        altering = "";
    }

    public void AdjustDice(int adjust)
    {
        int adjustCounter = int.Parse(diceCounter.text);
        adjustCounter += adjust;
        diceCounter.text = adjustCounter.ToString();
        GenerateDice();
    }

}
