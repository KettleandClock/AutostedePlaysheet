using UnityEngine;
using UnityEngine.UI;

public class HUDHologram : MonoBehaviour
{
    private Color targetColour = Color.white;
    private RectTransform rect;
    private Vector2 home;
    private Vector2 targetLocation = Vector2.zero;
    private Image rend;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rend = GetComponent<Image>();
        rect = GetComponent<RectTransform>();
        home = rect.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (Segment.CompareColours(rend.color, targetColour) < 0.1f)
        {
            targetColour = Color.HSVToRGB(Random.Range(0.4f, 0.65f), 0.2f, 1f);
            targetColour.a = Random.Range(0.93f, 0.98f);
        }
        if (Vector2.Distance(rect.localPosition, home + targetLocation) < 0.2f)
        {
            targetLocation = new Vector2(Random.Range(-5f, 5f), Random.Range(-5f, 5f));
        }
        rend.color = Color.Lerp(rend.color, targetColour, Time.deltaTime);
        rect.localPosition = Vector2.Lerp(rect.localPosition, home + targetLocation, Time.deltaTime);

    }
}
