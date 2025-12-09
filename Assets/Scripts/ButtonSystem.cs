using UnityEngine;

public class ButtonSystem : MonoBehaviour
{
    public AccuracyMeter accuracyMeter;
    public BallController ballController;
    public BounceMarkMovement bounceMarkMovement;
    public Transform ball;  // Direct reference to ball

    [Header("Ball Spawn Positions")]
    public Vector3 spinBallSpawnPos = new Vector3(-2f, 2f, -3f);    // spawn position for spin ball
    public Vector3 swingBallSpawnPos = new Vector3(-2f, 2f, -3f);   // spawn position for swing ball

    BallType currentType = BallType.None;
    BallType lastBowlType = BallType.None;  // remember what type was last bowled
    Vector3 lastBallPosition;  // store ball position before throwing
    bool accuracyLocked = false;
    int lastBandIndex = -1;
    bool hasBowled = false;

    void Update()
    {
        // Enter key: bowl the ball
        if (accuracyLocked && !hasBowled && Input.GetKeyDown(KeyCode.Return))
        {
            Debug.Log("ENTER PRESSED - BOWLING!");
            BowlWithCurrentSettings();
            return;
        }

        // Space: stop meter once and read strength
        if (!accuracyLocked && currentType != BallType.None &&
            Input.GetKeyDown(KeyCode.Space))
        {
            accuracyLocked = true;
            accuracyMeter.LockMarker();
            lastBandIndex = accuracyMeter.GetBandIndex();
            Debug.Log("SPACE PRESSED - Band = " + lastBandIndex);
        }
    }

    // UI: Spin button OnClick
    public void OnSpinBall()
    {
        // Don't allow re-selecting spin if accuracy phase is active (but allow after bowling)
        if (accuracyLocked && !hasBowled)
        {
            return;
        }

        // Reset states if this is a new delivery after bowling
        if (hasBowled)
        {
            currentType = BallType.None;
            accuracyLocked = false;
            lastBandIndex = -1;
            hasBowled = false;
        }

        // Only spawn at default position on first selection (when no last position exists)
        if (lastBallPosition == Vector3.zero)
        {
            ball.position = spinBallSpawnPos;
        }

        currentType = BallType.Spin;
        bounceMarkMovement.EnableMovement(true);
        StartAccuracyPhase();

        // Deselect button to prevent keyboard input
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
    }

    // UI: Swing button OnClick
    public void OnSwingBall()
    {
        // Don't allow re-selecting swing if accuracy phase is active (but allow after bowling)
        if (accuracyLocked && !hasBowled)
        {
            return;
        }

        // Reset states if this is a new delivery after bowling
        if (hasBowled)
        {
            currentType = BallType.None;
            accuracyLocked = false;
            lastBandIndex = -1;
            hasBowled = false;
        }

        // Only spawn at default position on first selection (when no last position exists)
        if (lastBallPosition == Vector3.zero)
        {
            ball.position = swingBallSpawnPos;
        }

        currentType = BallType.Swing;
        bounceMarkMovement.EnableMovement(true);
        StartAccuracyPhase();

        // Deselect button to prevent keyboard input
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
    }

    void StartAccuracyPhase()
    {
        accuracyLocked = false;
        lastBandIndex = -1;
        hasBowled = false;
        bounceMarkMovement.EnableMovement(true);  // enable WASD to move target
        accuracyMeter.StartMarker();
    }

    // UI: Ball button OnClick
    public void OnBallButton()
    {
        if (accuracyLocked && !hasBowled)
        {
            Debug.Log("BALL BUTTON PRESSED - BOWLING!");
            BowlWithCurrentSettings();
        }
        else
        {
            Debug.Log("Cannot bowl - accuracy not locked yet. Press Space first!");
        }
    }

    void BowlWithCurrentSettings()
    {
        // Store current ball position before throwing
        StoreBallPosition();

        float strength = accuracyMeter.GetStrengthFromBand(lastBandIndex);
        // Only Spin + blue band (index 3) goes near stumps
        bool goToStumps = (currentType == BallType.Spin && lastBandIndex == 3);
        ballController.Bowl(currentType, strength, goToStumps);

        lastBowlType = currentType;  // remember what we just bowled
        hasBowled = true;

        // Reset accuracy meter for next delivery
        accuracyMeter.ResetMarker();
        Debug.Log("BOWL THROWN!");
    }

    // Store ball position before throwing
    void StoreBallPosition()
    {
        lastBallPosition = ball.position;
        Debug.Log("Ball position stored: " + lastBallPosition);
    }

    // Reset ball to last stored position
    void ResetBallPosition()
    {
        ball.position = lastBallPosition;
        Debug.Log("Ball reset to position: " + lastBallPosition);
    }

    // UI: Reset/New Delivery button OnClick
    public void OnNewDelivery()
    {
        // Reset ball to last position before throw
        ResetBallPosition();

        // Reset everything for next bowl
        currentType = BallType.None;
        accuracyLocked = false;
        lastBandIndex = -1;
        hasBowled = false;

        // Reset accuracy meter
        accuracyMeter.ResetMarker();

        // Enable WASD movement for bounce mark again
        bounceMarkMovement.EnableMovement(true);

        Debug.Log("New delivery - Ball reset to last position!");
    }

    // UI: Change Side button OnClick
    public void OnChangeSide()
    {
        if (hasBowled)
        {
            return;
        }

        Vector3 pos = ball.position;
        pos.z = -pos.z;              // mirror on Z axis
        ball.position = pos;
    }
}