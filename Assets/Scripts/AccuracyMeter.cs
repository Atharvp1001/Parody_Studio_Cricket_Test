using UnityEngine;

public class AccuracyMeter : MonoBehaviour
{
    [Header("UI")]
    public RectTransform marker;        // black bar
    public RectTransform[] bands;       // 0 = top red ... 6 = bottom red

    [Header("Marker movement")]
    public float moveSpeed = 600f;
    public float minY = -300f;
    public float maxY = 300f;

    bool isMoving = false;
    bool hasLocked = false;
    int direction = 1;

    void Update()
    {
        // DO NOT MOVE IF LOCKED
        if (hasLocked)
            return;

        // Only move if isMoving is true
        if (!isMoving)
            return;

        Vector2 pos = marker.anchoredPosition;
        pos.y += direction * moveSpeed * Time.deltaTime;

        if (pos.y > maxY)
        {
            pos.y = maxY;
            direction = -1;
        }
        else if (pos.y < minY)
        {
            pos.y = minY;
            direction = 1;
        }

        marker.anchoredPosition = pos;
    }

    // called when Swing / Spin selected
    public void StartMarker()
    {
        Debug.Log("AccuracyMeter: StartMarker called");
        hasLocked = false;
        isMoving = true;
    }

    // called when Space pressed
    public void LockMarker()
    {
        Debug.Log("AccuracyMeter: LockMarker called - LOCKED");
        hasLocked = true;
        isMoving = false;
    }

    // Reset for next delivery
    public void ResetMarker()
    {
        Debug.Log("AccuracyMeter: ResetMarker called");
        hasLocked = false;
        isMoving = false;
    }

    // which color band is under marker (0..6)
    public int GetBandIndex()
    {
        Vector3[] corners = new Vector3[4];
        Vector3 markerPos = marker.position;

        for (int i = 0; i < bands.Length; i++)
        {
            RectTransform rt = bands[i];
            rt.GetWorldCorners(corners);   // 0=BL,2=TR
            float minX = corners[0].x;
            float maxX = corners[2].x;
            float minY = corners[0].y;
            float maxY = corners[2].y;

            if (markerPos.x >= minX && markerPos.x <= maxX &&
                markerPos.y >= minY && markerPos.y <= maxY)
            {
                return i;
            }
        }
        return -1;
    }

    // map band to swing/spin strength 0..1
    public float GetStrengthFromBand(int band)
    {
        switch (band)
        {
            case 0: return 0.0f;   // red (outer) = no swing/spin
            case 1: return 0.3f;   // yellow
            case 2: return 0.6f;   // green
            case 3: return 1.0f;   // blue center = max strength
            case 4: return 0.6f;   // green
            case 5: return 0.3f;   // yellow
            case 6: return 0.0f;   // red
        }
        return 0f;
    }
}