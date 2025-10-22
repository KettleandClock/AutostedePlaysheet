using System.Xml.Serialization;
using UnityEngine;

public class DiceController : MonoBehaviour
{
    private bool isFalling = true;
    private Rigidbody body;
    private Collider coll;
    internal int side = 0;
    public Segment mySegment;
    internal Segment[] allSegments;
    private float resetTimer;
    void Start()
    {
        body = GetComponent<Rigidbody>();
        coll = GetComponent<Collider>();
        Reset();
    }

    void FixedUpdate()
    {
        if (body.isKinematic)
        {
            body.isKinematic = false;
            body.AddForceAtPosition(new Vector3(Random.Range(-500f, 500f), Random.Range(-500f, 500f), Random.Range(-500f, 500f)), transform.parent.position);
        }
    }

    void Update()
    {
        float x = transform.localEulerAngles.x, z = transform.localEulerAngles.z;
        side = CheckSide(x, z);

        for (int i = 0; i < 6; i++)
        {
            if (i == side - 1)
            {
                transform.GetChild(i).GetComponent<Renderer>().material.color = Color.white;
            }
            else transform.GetChild(i).GetComponent<Renderer>().material.color = Color.grey;
        }

        if (resetTimer < 0)
            {
                if (isFalling)
                {
                    float currSpeed = body.linearVelocity.magnitude;
                    if (currSpeed < 0.01f)
                    {
                        isFalling = false;
                        body.Sleep();
                        body.useGravity = false;
                        coll.enabled = false;
                    }
                }
                else
                {
                    if (mySegment == null)
                    {
                        GetSegment();// Find Closest Segment
                    }
                    else
                    {
                        if (Vector3.Distance(transform.position, mySegment.transform.position) > 0.2f)
                        {
                            MoveTowards(mySegment.transform.position);
                        }
                        else
                        {
                            coll.enabled = true;
                            body.WakeUp();
                            body.useGravity = true;
                        }
                    }
                }
            }
            else resetTimer -= Time.deltaTime;
    }

    private void MoveTowards(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        transform.position += dir * Time.deltaTime;
    }

    internal void Consume()
    {
        ClearSegment();
        gameObject.SetActive(false);
    }

    private void ClearSegment()
    {
        if (mySegment != null)
        {
            mySegment.NoDice();
            mySegment = null;
        }
    }

    internal void Reset()
    {
        if (!gameObject.activeSelf) gameObject.SetActive(true);

        ClearSegment();

        resetTimer = 2f;
        isFalling = true;

        if (coll == null) coll = GetComponent<Collider>();
        coll.enabled = true;

        if (body == null) body = GetComponent<Rigidbody>();

        body.WakeUp();
        body.useGravity = true;


        side = 0;

        body.isKinematic = true;

        transform.localPosition = Vector3.zero + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-1f, 1f));

        
        //body.AddExplosionForce(1000f, transform.parent.position, 10f);
        //body.AddTorque(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
    }

    private int CheckSide(float x, float z)
    {
        if (x > 315 || x < 45)                              // x = 0
        {
            if (z > 315 || z < 45) return 3;                // z = 0    3
            else if (z > 45 && z < 135) return 6;           // z = 90   6
            else if (z > 135 && z < 225) return 4;          // z = 180  4
            else if (z > 225 && z < 315) return 1;          // z = 270  1
        }
        else if (x > 45 && x < 135)                         // x = 90   
        {
            return 5;                                       //          5
        }
        else if (x > 135 && x < 225)                        // x = 180  
        {
            if (z > 315 || z < 45) return 4;                // z = 0    4
            else if (z > 45 && z < 135) return 1;           // z = 90   1
            else if (z > 135 && z < 225) return 3;          // z = 180  3
            else if (z > 225 && z < 315) return 6;          // z = 270  6
        }
        else if (x > 225 && x < 315)                        // x = 270  
        {
            return 2;                                       //          2
        }
        return 0;
    }

    private void GetSegment()
    {
        float bestDistance = 0;
        foreach (Segment check in allSegments)
        {
            float checkDistance = Vector3.Distance(check.transform.position, transform.position);
            if (mySegment == null)
            {
                if (!check.HasDie)
                {
                    mySegment = check;
                    bestDistance = checkDistance;
                    mySegment.NewDie(this);
                }
            }
            else if (!check.HasDie)
            {
                if (checkDistance < bestDistance)
                {
                    mySegment.NoDice();
                    mySegment = check;
                    bestDistance = checkDistance;
                    mySegment.NewDie(this);
                }
            }
        }
        
    }

    void OnTriggerEnter(Collider other)
    {
        Segment checkSegment = other.GetComponent<Segment>();
        if (checkSegment != null)
        {
            if (!checkSegment.HasDie)
            {
                if (mySegment != null)
                {
                    mySegment.NoDice();
                    mySegment = null;
                }
                checkSegment.NewDie(this);
                mySegment = checkSegment;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        Segment checkSegment = other.GetComponent<Segment>();
        if (checkSegment != null)
        {
            if (checkSegment == mySegment) ClearSegment();
        }
    }

}
