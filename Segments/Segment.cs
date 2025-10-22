
using UnityEngine;

public class Segment : MonoBehaviour
{
    public XPNode[] XPNodes;
    private DiceController myDie = null;
    private bool hasDie;
    private SegmentState currState = SegmentState.none;
    private int nextNode;
    private int mySuccess = -1;
    private Material mat;
    private Color targetColor = Color.grey;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        mat = GetComponentInChildren<MeshRenderer>().material;

        ResetNodes();
    }

    void Update()
    {
        if (hasDie)
        {
            transform.localRotation = Quaternion.Euler(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
            targetColor = Color.white;
        }
        else
        {
            transform.localRotation = Quaternion.identity;
            if (CompareColours(targetColor, mat.color) < 0.1) targetColor = Color.HSVToRGB(Random.Range(0.4f, 0.65f), 0.5f, 0.5f);

        }

        mat.color = Color.Lerp(mat.color, targetColor, Time.deltaTime);
        
        
    }
    public static float CompareColours(Color colorA, Color colorB)
    {
        float ar = colorA.r, ab = colorA.b, ag = colorA.g;
        float br = colorB.r, bb = colorB.b, bg = colorB.g;
        float red = Mathf.Max(ar, br) - Mathf.Min(ar, br);
        float blue = Mathf.Max(ab, bb) - Mathf.Min(ab, bb);
        float green = Mathf.Max(ag, bg) - Mathf.Min(ag, bg);
        float combined = red + green + blue;
        return combined;
    }

    internal SegmentState GetState()
    {
        return currState;
    }

    internal void ResetNodes(SegmentState incState = SegmentState.none)
    {
        // ADD: Drover Level Up
        foreach (XPNode xp in XPNodes)
        {
            xp.Reset();
        }
        nextNode = 0;
        if (incState != SegmentState.none) SetNextNode(incState);
    }

    internal bool NewDie(DiceController die)
    {
        if (!hasDie)
        {
            myDie = die;
            hasDie = true;
            return true;
        }
        else return false;
    }

    internal bool HasDie { get { return hasDie; } }
    internal void NoDice()
    {
        myDie = null;
        hasDie = false;
        mySuccess = -1;
    }
    internal DiceController GetDie()
    {
        if (myDie != null) return myDie;
        else return null;
    }

    private int CheckSuccess()
    {
        int side = myDie.side;

        int finalSuccess = 0;

        // Get the default success of the roll
        if (side < 3) finalSuccess = 1;
        else if (side < 6) finalSuccess = 2;
        else finalSuccess = 3;

        // If the segment is broken or synced, adjust the success of the roll
        if (currState == SegmentState.sync) finalSuccess++;
        else if (currState == SegmentState.broken) finalSuccess--;

        return finalSuccess;
    }

    internal void BreakSegment()
    {
        if (currState == SegmentState.sync) SetNextNode(SegmentState.neutral);
        else SetNextNode(SegmentState.broken);
    }

    internal void RepairSegment()
    {
        if (currState == SegmentState.broken) SetNextNode(SegmentState.neutral);
    }

    internal void SyncSegment()
    {
        if (currState == SegmentState.broken) SetNextNode(SegmentState.neutral);
        else SetNextNode(SegmentState.sync);
    }

    private void SetNextNode(SegmentState newState)
    {
        Debug.Log("Setting " + newState + " on " + nextNode);
        if (nextNode >= XPNodes.Length) ResetNodes(newState);
        else
        {
            XPNodes[nextNode].SetState(newState);
            XPNodes[nextNode].gameObject.SetActive(true);
            currState = newState;
            nextNode++;
        }
    }

    internal int UseSegment()
    {
        int success = CheckSuccess();

        if (myDie.side == 6) // If the roll was a natural 6, repair a broken segment or sync it
        {
            if (currState == SegmentState.broken) SetNextNode(SegmentState.neutral);
            else SetNextNode(SegmentState.sync);
        }

        // If the final success was a failure, break the segment
        
        if (success < 2) SetNextNode(SegmentState.broken);

        // Consume the die to reset the segment
        myDie.Consume();

        return success;
    }
}

