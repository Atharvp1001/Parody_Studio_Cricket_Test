using UnityEngine;

public enum BallType
{
    None,
    Swing,
    Spin
}

public class BallController : MonoBehaviour
{
    [Header("References")]
    public Transform ball;        // ball object (no gravity)
    public Transform bounceMark;  // WASD target on pitch
    public Transform stumps;      // optional, for spin direction

    [Header("Timings")]
    public float timeToBounce = 0.7f;
    public float timeAfterBounce = 0.6f;

    [Header("Swing settings")]
    public float swingWidthBlue = 2.0f;   // biggest curve (perfect)
    public float swingWidthGreen = 1.5f;  // medium
    public float swingWidthYellow = 0.8f; // small
    public float swingWidthRed = 0.3f;    // almost straight

    [Header("Spin settings")]
    public float spinAngleBlue = 0f;      // blue accuracy spin angle
    public float spinAngleGreen = 30f;    // green accuracy spin angle
    public float spinAngleYellow = 15f;   // yellow accuracy spin angle
    public float spinAngleRed = -30f;     // red accuracy spin angle (negative = opposite direction)

    bool isFlying = false;

    public void Bowl(BallType type, float strength, bool goToStumps)
    {
        if (isFlying) return;

        // Determine side from ball Z: 
        // Negative Z (left side) ⇒ dirSign = -1 (moves right)
        // Positive Z (right side) ⇒ dirSign = 1 (moves left)
        float z = ball.position.z;
        int dirSign = (z < 0f) ? -1 : 1;

        StartCoroutine(BowlSequence(type, Mathf.Clamp01(strength), dirSign, goToStumps));
    }

    System.Collections.IEnumerator BowlSequence(BallType type, float strength, int dirSign, bool goToStumps)
    {
        isFlying = true;

        Vector3 startPos = ball.position;
        Vector3 bouncePos = bounceMark.position;

        Vector3 AB = bouncePos - startPos;
        float L = AB.magnitude;
        Vector3 forward = AB.normalized;

        Vector3 sideAxis = Vector3.Cross(Vector3.up, forward).normalized * dirSign;

        Vector3 lastPos = startPos;

        // ---------- PHASE 1: to bounce ----------

        if (type == BallType.Swing)
        {
            // Choose swing width based on strength band
            float width;
            if (strength >= 0.9f) width = swingWidthBlue;
            else if (strength >= 0.6f) width = swingWidthGreen;
            else if (strength >= 0.3f) width = swingWidthYellow;
            else width = swingWidthRed;

            // Create a control point for Bezier curve
            // Middle point between start and bounce, offset to the side
            Vector3 midPoint = (startPos + bouncePos) * 0.5f;
            Vector3 controlPoint = midPoint + sideAxis * width;

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / timeToBounce;
                float u = Mathf.Clamp01(t);

                // Quadratic Bezier curve: B(t) = (1-t)²P0 + 2(1-t)tP1 + t²P2
                float oneMinusU = 1f - u;
                Vector3 pos = (oneMinusU * oneMinusU * startPos) +
                              (2f * oneMinusU * u * controlPoint) +
                              (u * u * bouncePos);

                lastPos = ball.position;
                ball.position = pos;
                yield return null;
            }
        }
        else // Spin or None: straight to bounce
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / timeToBounce;
                float u = Mathf.Clamp01(t);

                Vector3 pos = Vector3.Lerp(startPos, bouncePos, u);
                lastPos = ball.position;
                ball.position = pos;
                yield return null;
            }
        }

        // Snap exactly to bounce mark
        ball.position = bouncePos;

        // Direction (tangent) at bounce from incoming direction
        Vector3 incomingDir = (bouncePos - lastPos).normalized;
        if (incomingDir == Vector3.zero)
            incomingDir = forward;

        // Make sure the direction is above ground - flatten Y to 0 or slightly upward
        incomingDir.y = 0f;  // keep it horizontal, no diving into ground
        incomingDir.Normalize();

        // ---------- PHASE 2: after bounce ----------

        if (type == BallType.Swing)
        {
            float postDist = 8f;

            // Continue in the natural tangent direction from the curve
            // The ball should keep swinging in the same direction it was moving
            Vector3 swingDir = incomingDir;

            float t2 = 0f;
            while (t2 < 1f)
            {
                t2 += Time.deltaTime / timeAfterBounce;
                float u2 = Mathf.Clamp01(t2);

                Vector3 pos = bouncePos + swingDir * (u2 * postDist);
                ball.position = pos;
                yield return null;
            }

            isFlying = false;
            yield break;
        }

        // Handle Spin ball
        if (type == BallType.Spin)
        {
            float postDist = 8f;

            // Calculate spin angle based on accuracy
            float spinAngle = 0f;
            if (strength >= 0.9f)
            {
                // Blue - perfect accuracy
                spinAngle = spinAngleBlue;
            }
            else if (strength >= 0.6f)
            {
                // Green - good accuracy
                spinAngle = spinAngleGreen;
            }
            else if (strength >= 0.3f)
            {
                // Yellow - medium accuracy
                spinAngle = spinAngleYellow;
            }
            else
            {
                // Red - lowest accuracy
                spinAngle = spinAngleRed;
            }

            // Rotate the incoming direction by the spin angle
            // dirSign determines left or right spin
            Vector3 spinDir = Quaternion.AngleAxis(spinAngle * dirSign, Vector3.up) * incomingDir;

            Debug.Log($"Spin Ball - Strength: {strength}, Spin Angle: {spinAngle}°, Direction: {spinDir}");

            // Small pause at bounce to show it landed
            yield return new WaitForSeconds(0.1f);

            // After bounce, travel in spin direction with upward arc
            float tSpin = 0f;
            float arcHeight = 1.5f;  // height of bounce arc

            while (tSpin < 1f)
            {
                tSpin += Time.deltaTime / timeAfterBounce;
                float uSpin = Mathf.Clamp01(tSpin);

                // Parabolic arc (positive Y)
                float yOffset = Mathf.Sin(uSpin * Mathf.PI) * arcHeight;

                // Ball travels in spin direction with upward curve (no swing correction)
                Vector3 pos = bouncePos + spinDir * (uSpin * postDist) + Vector3.up * yOffset;
                ball.position = pos;
                yield return null;
            }

            isFlying = false;
            yield break;
        }

        // Default case for None type: just stop at bounce
        isFlying = false;
    }
}