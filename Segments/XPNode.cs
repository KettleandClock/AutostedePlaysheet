using System.Collections.Generic;
using UnityEngine;

public class XPNode : MonoBehaviour
{
    private Material syncMat;
    private Material neutralMat;
    private Material brokenMat;
    private Renderer rend;
    private SegmentState oldState = SegmentState.none;
    public SegmentState currState = SegmentState.none;
    void Start()
    {
        rend = GetComponentInChildren<MeshRenderer>();
        if (rend == null) Debug.Log("Renderer Not Found");
    }

    internal void SetMaterials(Material[] setMats)
    {
        syncMat = setMats[0];
        neutralMat = setMats[1];
        brokenMat = setMats[2];
    }

    void Update()
    {
        if (rend == null) Debug.Log("No Renderer");
        if (syncMat == null) Debug.Log("No Sync Mat");
        if (neutralMat == null) Debug.Log("No Neutral Mat");
        if (brokenMat == null) Debug.Log("No Broken Mat");
        if (oldState != currState)
        {
            oldState = currState;
            switch (currState)
            {
                case SegmentState.sync:
                    rend.material = syncMat;
                    break;
                case SegmentState.neutral:
                    rend.material = neutralMat;
                    break;
                case SegmentState.broken:
                    rend.material = brokenMat;
                    break;
                case SegmentState.none:
                    gameObject.SetActive(false);
                    break;
            }
        }
    }

    internal void SetState(SegmentState newState)
    {
        currState = newState;
    }

    internal void Reset()
    {
        currState = SegmentState.none;
        gameObject.SetActive(false);
    }
}

public enum SegmentState
{
    sync,
    neutral,
    broken,
    none
}
