using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnManager : MonoBehaviour
{
    public Canvas canvas;          // Canvas where sticks are spawned
    public GameObject Stick;       // Stick prefab

    public float lineSpacing = 76.6f;      // Distance between lines
    public float topLineY = 383f;     // Top line y-coordinate
    public float bottomLineY = -383f; // Bottom line y-coordinate

    private RectTransform canvasRect;

    private void Awake()
    {
        canvasRect = canvas.GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ThrowStick();
        }
    }

    void ThrowStick()
    {
        // Random position inside canvas
        Vector2 spawnPos = GetRandomCanvasPosition();
        float zRotation = Random.Range(0f, 360f);

        // Instantiate stick
        GameObject stick = Instantiate(Stick, canvas.transform);
        RectTransform rt = stick.GetComponent<RectTransform>();
        rt.anchoredPosition = spawnPos;
        rt.localEulerAngles = new Vector3(0, 0, zRotation);
        stick.SetActive(true);

        // Check for line hits
        HitChecker(spawnPos.y, rt, zRotation, lineSpacing, topLineY, bottomLineY);
    }

    Vector2 GetRandomCanvasPosition()
    {
        float halfWidth = 100 / 2f;
        float halfHeight = 766 / 2f;

        float x = Random.Range(-halfWidth, halfWidth);
        float y = Random.Range(-halfHeight, halfHeight);

        return new Vector2(x, y);
    }

    void HitChecker(float yCenter, RectTransform rt, float angleDeg, float lineSpacing, float topLineY, float bottomLineY)
    {
        float rad = angleDeg * Mathf.Deg2Rad;

        // Full vertical span after rotation
        float verticalSpan = Mathf.Abs(rt.rect.height * Mathf.Cos(rad)) + Mathf.Abs(rt.rect.width * Mathf.Sin(rad));
        float yTop = yCenter + verticalSpan / 2f;
        float yBottom = yCenter - verticalSpan / 2f;

        // Iterate all lines and check intersection
        for (float lineY = topLineY; lineY >= bottomLineY; lineY -= lineSpacing)
        {
            if (yBottom <= lineY && yTop >= lineY)
            {
                Debug.Log("Hit detected with line at y = " + lineY);
            }
        }
    }
}
