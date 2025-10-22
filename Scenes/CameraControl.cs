using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public float moveSpeed;
    public float rotateSpeed;

    public CameraView[] cameraViews;

    bool ready = true;
    public void ToView(int view)
    {
        StartCoroutine(RunSequence(cameraViews[view].cameraActions));
    }

    IEnumerator RunSequence(CameraAction[] sequence)
    {
        Debug.Log("Running Sequence");
        for (int i = 0; i < sequence.Length; i++)
        {
            ready = false;
            Debug.Log(sequence[i].action);
            switch (sequence[i].action)
            {
                case CameraActionList.MoveTo: StartCoroutine(MoveTo(sequence[i].target)); break;
                case CameraActionList.RotateTo: StartCoroutine(RotateTo(sequence[i].target)); break;
            }
            
            while (!ready) { yield return null; }
        }
    }

    [System.Serializable]
    public class CameraView
    {
        public string name;
        public CameraAction[] cameraActions;
    }
    [System.Serializable]
    public class CameraAction
    {
        public CameraActionList action;
        public Vector3 target;
    }

    [System.Serializable]
    public enum CameraActionList
    {
        MoveTo, RotateTo
    }

    IEnumerator MoveTo(Vector3 target)
    {
        Debug.Log("Moving to " + target);
        float timer = 0;
        Vector3 start = transform.position;
        while (transform.position != target)
        {
            timer += Time.smoothDeltaTime * moveSpeed;
            transform.position = Vector3.Slerp(start, target, timer);
            yield return null;
        }
        ready = true;
        yield return null;
    }

    IEnumerator RotateTo(Vector3 euler)
    {
        Debug.Log("Rotating to " + euler);
        float timer = 0f;
        Quaternion start = transform.rotation;
        while (transform.rotation != Quaternion.Euler(euler))
        {
            timer += Time.smoothDeltaTime * rotateSpeed;
            transform.rotation = Quaternion.Slerp(start, Quaternion.Euler(euler), timer);
            yield return null;
        }
        ready = true;
        yield return null;
    }
}
