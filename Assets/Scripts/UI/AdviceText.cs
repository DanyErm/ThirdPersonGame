using UnityEngine;

public class AdviceText : MonoBehaviour
{
    //Transform trans;
    float fontScale;
    float scaleChange = 5f;

    [SerializeField] float minScale = 15;
    [SerializeField] float maxScale = 25;

    void Start()
    {
        fontScale = GetComponent<Font>().fontSize;

        if (fontScale > maxScale)
            fontScale = maxScale;

        if (fontScale < minScale)
            fontScale = minScale;
    }

    void Update()
    {
        if (scaleChange > 0 && fontScale >= maxScale)
        {
            scaleChange = -scaleChange;
            fontScale = maxScale;
        }
        else if (scaleChange < 0 && fontScale <= minScale)
        {
            scaleChange = -scaleChange;
            fontScale = minScale;
        }
        fontScale += scaleChange * Time.deltaTime;
    }
}