using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScreenFocusInteractor : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public CamMovement cameraLookScript;
    public GameObject crosshair;

    [Header("Focus Settings")]
    public float focusMoveTime = 0.5f;
    public float zoomDistance = 2f;
    public LayerMask focusLayer; // Should be "ScreenFocus"

    [Header("Camera Sway (while focused)")]
    public float swayAmount = 1f;
    public float swaySpeed = 1f;

    [Header("Terminal")]
    public TerminalInputHandler defaultTerminal; // fallback if no terminal found

    private bool isFocused = false;
    private Transform currentFocusPoint;
    private TerminalInputHandler currentTerminal;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private Coroutine moveRoutine;
    private Coroutine swayRoutine;

    void Update()
    {
        HandleFocusInput();
        //HandleTyping();
    }

    #region Focus System
    private void HandleFocusInput()
    {
        if (Mouse.current == null) return;

        // Right-click toggles focus
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (isFocused)
                ExitFocus();
            else
                TryEnterFocus();
        }
    }

    private void TryEnterFocus()
    {
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f);
        Ray ray = playerCamera.ScreenPointToRay(screenCenter);

        if (Physics.Raycast(ray, out RaycastHit hit, 10f, focusLayer))
        {
            currentFocusPoint = hit.transform;

            // Determine parent monitor object (on Screen layer)
            Transform monitorTransform = currentFocusPoint.parent ?? currentFocusPoint;

            // Find terminal input handler in monitor
            currentTerminal = monitorTransform.GetComponentInChildren<TerminalInputHandler>() ?? defaultTerminal;
            currentTerminal?.ActivateTerminal();

            originalPosition = playerCamera.transform.position;
            originalRotation = playerCamera.transform.rotation;

            if (moveRoutine != null) StopCoroutine(moveRoutine);
            if (swayRoutine != null) StopCoroutine(swayRoutine);

            // Compute focus center
            Vector3 focusCenter = currentFocusPoint.position;
            Collider col = currentFocusPoint.GetComponent<Collider>();
            if (col != null) focusCenter = col.bounds.center;

            // Target camera position
            Vector3 dirToCamera = (playerCamera.transform.position - focusCenter).normalized;
            Vector3 targetPosition = focusCenter + dirToCamera * zoomDistance;

            // Prevent clipping
            if (Physics.Linecast(focusCenter, targetPosition, out RaycastHit hitObstacle))
                targetPosition = hitObstacle.point + hitObstacle.normal * 0.1f;

            moveRoutine = StartCoroutine(MoveCamera(originalPosition, originalRotation, targetPosition, focusCenter, true));
        }
    }

    private void ExitFocus()
    {
        if (!isFocused) return;

        if (moveRoutine != null) StopCoroutine(moveRoutine);
        if (swayRoutine != null) StopCoroutine(swayRoutine);

        // Disable terminal input
        currentTerminal?.DeactivateTerminal();

        Vector3 dummyLookAt = playerCamera.transform.position + originalRotation * Vector3.forward;

        moveRoutine = StartCoroutine(MoveCamera(playerCamera.transform.position, playerCamera.transform.rotation, originalPosition, dummyLookAt, false));
    }

    private IEnumerator MoveCamera(Vector3 fromPos, Quaternion fromRot, Vector3 toPos, Vector3 lookAtPos, bool enteringFocus)
    {
        if (enteringFocus)
        {
            isFocused = true;
            if (cameraLookScript != null) cameraLookScript.enabled = false;
            if (crosshair) crosshair.SetActive(false);
        }

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / focusMoveTime;
            playerCamera.transform.position = Vector3.Lerp(fromPos, toPos, t);
            playerCamera.transform.LookAt(lookAtPos);
            yield return null;
        }

        playerCamera.transform.position = toPos;
        playerCamera.transform.LookAt(lookAtPos);

        if (enteringFocus)
            swayRoutine = StartCoroutine(FocusSway());
        else
        {
            playerCamera.transform.rotation = fromRot;
            isFocused = false;
            if (cameraLookScript != null) cameraLookScript.enabled = true;
            if (crosshair) crosshair.SetActive(true);
        }
    }

    private IEnumerator FocusSway()
    {
        while (isFocused)
        {
            if (currentFocusPoint == null)
            {
                ExitFocus();
                yield break;
            }

            Vector3 focusCenter = currentFocusPoint.position;
            Collider col = currentFocusPoint.GetComponent<Collider>();
            if (col != null) focusCenter = col.bounds.center;

            Quaternion baseRotation = Quaternion.LookRotation(focusCenter - playerCamera.transform.position);
            float swayX = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
            float swayY = Mathf.Cos(Time.time * swaySpeed * 0.7f) * swayAmount;

            playerCamera.transform.rotation = baseRotation * Quaternion.Euler(swayX, swayY, 0);

            yield return null;
        }
    }
    #endregion

    #region Terminal Typing
    /*
    private void HandleTyping()
    {
        if (!isFocused || currentTerminal == null || currentTerminal.terminalInput == null)
            return;

        if (Keyboard.current == null) return;

        TMP_InputField inputField = currentTerminal.terminalInput;

        foreach (var key in Keyboard.current.allKeys)
        {
            if (key.wasPressedThisFrame)
            {
                if (key == Keyboard.current.enterKey)
                {
                    Debug.Log("User entered: " + inputField.text);
                    inputField.text = "";
                }
                else if (key == Keyboard.current.backspaceKey)
                {
                    if (inputField.text.Length > 0)
                        inputField.text = inputField.text.Substring(0, inputField.text.Length - 1);
                }
                else
                {
                    string keyName = key.displayName;
                    if (keyName.Length == 1) // only characters
                        inputField.text += keyName;
                }

                inputField.caretPosition = inputField.text.Length;
            }
        }
    }
    */
    #endregion
}
