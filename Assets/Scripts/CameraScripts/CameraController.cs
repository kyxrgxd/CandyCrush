using UnityEngine;
using UnityEngine.EventSystems;

public class MobileCameraController : MonoBehaviour
{
    private BuildSystem buildSystem;

    private readonly float zoomSpeed = 0.1f;
    private readonly float baseZoom = 5f;
    private readonly float minZoom = 5f;
    private readonly float maxZoom = 10f;
    private readonly float basePanSpeed = 3f;
    private readonly float pcPanSpeedMultiplier = 20f;
    private readonly float smoothSpeed = 5f;

    public Vector2 panLimitMin;
    public Vector2 panLimitMax;

    private Vector3 targetPosition;
    private float targetZoom;

    private float sensitivityScale;

    private Vector2 initialTouchPosition = Vector2.zero;
    private float touchStartTime;
    private bool isSwipe;
    private bool isZooming;
    private bool isDoubleTouch;

    private const float swipeThreshold = 5f;
    private const float longPressThreshold = 0.5f;

    void Start()
    {
        SetBuildSystem();
        targetZoom = Mathf.Clamp(baseZoom, minZoom, maxZoom);
        Camera.main.orthographicSize = targetZoom;
        targetPosition = transform.position;

        sensitivityScale = CalculateSensitivityScale();
    }

    void Update()
    {
        HandleInput();
        SmoothMove();
    }

    private void SetBuildSystem()
    {
        GameObject buildSystemObject = GameObject.Find("BuildSystem");
        if (buildSystemObject == null)
        {
            Debug.LogError("BuildSystem not found!");
            return;
        }

        buildSystem = buildSystemObject.GetComponent<BuildSystem>();
        if (buildSystem == null)
        {
            Debug.LogError("BuildSystem component not found!");
        }
    }

    private void HandleInput()
    {
        if (Application.isMobilePlatform)
        {
            if (Input.touchCount == 2)
            {
                HandlePinchZoom();
            }
            else if (Input.touchCount == 1)
            {
                HandleSingleTouch();
            }
            else
            {
                isZooming = false;
                isDoubleTouch = false;
            }
            
            return;
        }

        if (Input.GetMouseButton(1))
        {
            HandleMousePan();
        }
        else if (Mathf.Abs(Input.GetAxis("Mouse ScrollWheel")) > 0.01f)
        {
            HandleMouseZoom();
        }
        else if (Input.GetMouseButtonDown(0))
        {
            HandleMouseClick();
        }
    }

    private void HandleMousePan()
    {
        float adjustedPanSpeed = basePanSpeed * pcPanSpeedMultiplier;

        float moveX = -Input.GetAxis("Mouse X") * adjustedPanSpeed * sensitivityScale * Time.deltaTime;
        float moveZ = -Input.GetAxis("Mouse Y") * adjustedPanSpeed * sensitivityScale * Time.deltaTime;

        targetPosition += new Vector3(moveX, 0, moveZ);
        ClampCameraPosition();
    }

    private void HandleMouseClick()
    {
        if (IsPointerOverUI())
        {
            return;
        }

        Vector3 mousePosition = Input.mousePosition;
        Vector3 worldPosition =
            Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, Camera.main.nearClipPlane));
        buildSystem.HandleClick(worldPosition);
    }

    private void HandleMouseZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        targetZoom -= scroll * (zoomSpeed * 100f) * sensitivityScale;
        targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
    }

    private void HandleSingleTouch()
    {
        Touch touch = Input.GetTouch(0);

        if (IsPointerOverUI())
        {
            return;
        }

        switch (touch.phase)
        {
            case TouchPhase.Began:
                if (Input.touchCount > 1) return;
                initialTouchPosition = touch.position;
                touchStartTime = Time.time;
                isSwipe = false;
                isDoubleTouch = false;
                break;

            case TouchPhase.Moved:
                if (isZooming) return;
                if (Vector2.Distance(initialTouchPosition, touch.position) > swipeThreshold)
                {
                    isSwipe = true;
                    Vector2 delta = touch.deltaPosition;
                    targetPosition -= new Vector3(delta.x * sensitivityScale * Time.deltaTime, 0,
                        delta.y * sensitivityScale * Time.deltaTime);
                    ClampCameraPosition();
                }

                break;

            case TouchPhase.Ended:
                if (isSwipe || isZooming || isDoubleTouch) return;

                float touchDuration = Time.time - touchStartTime;
                if (touchDuration < longPressThreshold)
                {
                    Vector3 worldPosition = Camera.main.ScreenToWorldPoint(
                        new Vector3(touch.position.x, touch.position.y, Camera.main.nearClipPlane));
                    buildSystem.HandleClick(worldPosition);
                }

                break;
        }
    }

    private void HandlePinchZoom()
    {
        Touch touchZero = Input.GetTouch(0);
        Touch touchOne = Input.GetTouch(1);

        if (!isZooming)
        {
            isZooming = true;
            isDoubleTouch = true;
        }

        Vector2 touchZeroPrev = touchZero.position - touchZero.deltaPosition;
        Vector2 touchOnePrev = touchOne.position - touchOne.deltaPosition;

        float prevMagnitude = (touchZeroPrev - touchOnePrev).magnitude;
        float currentMagnitude = (touchZero.position - touchOne.position).magnitude;

        float difference = currentMagnitude - prevMagnitude;

        targetZoom -= difference * zoomSpeed * sensitivityScale;
        targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
    }

    private void SmoothMove()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothSpeed);
        Camera.main.orthographicSize =
            Mathf.Lerp(Camera.main.orthographicSize, targetZoom, Time.deltaTime * smoothSpeed);
    }

    private void ClampCameraPosition()
    {
        targetPosition.x = Mathf.Clamp(targetPosition.x, panLimitMin.x, panLimitMax.x);
        targetPosition.z = Mathf.Clamp(targetPosition.z, panLimitMin.y, panLimitMax.y);
    }

    private static float CalculateSensitivityScale()
    {
        float baseResolution = 1920f;
        float currentResolution = Mathf.Min(Screen.width, Screen.height);

        return (currentResolution / baseResolution) * 2f;
    }

    private static bool IsPointerOverUI()
    {
        if (Input.touchCount > 0)
        {
            foreach (Touch touch in Input.touches)
            {
                if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                {
                    return true;
                }
            }
        }
        else if (Input.GetMouseButton(0) && EventSystem.current.IsPointerOverGameObject())
        {
            return true;
        }

        return false;
    }
}