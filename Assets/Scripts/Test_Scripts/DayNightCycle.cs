using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Day/Night Settings")]
    [SerializeField] private float cycleDuration = 300f;
    [SerializeField] private float rotationAmount = 180f;

    [Header("Light Settings")]
    [SerializeField] private float dayIntensity = 1f;
    [SerializeField] private float nightIntensity = 0.05f;

    private Light sun;
    private Vector3 startRotation;
    private float elapsedTime = 0f;

    // Cycle duration getter
    public float CycleDuration
    {
        get { return cycleDuration; }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sun = GetComponent<Light>();
        startRotation = transform.eulerAngles;
    }

    // Update is called once per frame
    void Update()
    {
        // Update elapsed time
        elapsedTime += Time.deltaTime;

        // Calculate cycle progress between 0 and 1
        float progress = elapsedTime / cycleDuration;
        if (progress > 1f) progress = 1f; // Avoid miscalculations

        // Rotate the sun
        float currentX = startRotation.x + (rotationAmount * progress);
        transform.rotation = Quaternion.Euler(currentX, startRotation.y, startRotation.z);

        // Reduce light intensity
        float intensityProgress = 0f;
        if (progress > 0.6f) intensityProgress = (progress - 0.6f) / 0.4f;

        sun.intensity = Mathf.Lerp(dayIntensity, nightIntensity, intensityProgress);
    }
}
