using UnityEngine;

public class ViewBobbing : MonoBehaviour
{
    public Animator CameraAnimator;
    private bool isBobbing = false;

    void Update()
    {
        bool isMoving = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
                        Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);

        if (isMoving && !isBobbing)
        {
            StartBobbing();
        }
        else if (!isMoving && isBobbing)
        {
            StopBobbing();
        }
    }

    void StartBobbing()
    {
        if (CameraAnimator.HasState(0, Animator.StringToHash("HeadBobbing")))
        {
            CameraAnimator.Play("HeadBobbing", 1);
            isBobbing = true;
        }
        else
        {
            Debug.LogWarning("HeadBobbing state not found!");
        }
    }

    void StopBobbing()
    {
        if (CameraAnimator.HasState(0, Animator.StringToHash("Idle")))
        {
            CameraAnimator.Play("Idle", 1);
            isBobbing = false;
        }
        else
        {
            Debug.LogWarning("Idle state not found!");
        }
    }
}