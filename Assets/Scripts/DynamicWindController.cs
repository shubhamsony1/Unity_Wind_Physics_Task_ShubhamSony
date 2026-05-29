using UnityEngine;

[RequireComponent(typeof(WindZone))]
public class DynamicWindController : MonoBehaviour
{
    [Header("References")]
    public WindZone windZone;
    [Header("Wind Settings")]
    [Range(0f, 3f)]
    public float windMain = 1f;
    [Range(0f, 3f)]
    public float windTurbulence = 0.3f;
    [Range(0f, 2f)]
    public float pulseMagnitude = 0.5f;
    [Range(0f, 2f)]
    public float pulseFrequency = 0.1f;
    [Header("Wind Direction")]
    [Range(0f, 360f)]
    public float windDirectionY = 0f;
    [Header("Smoothness")]
    public float smoothSpeed = 1f;

    [Header("Grass Shader Graph")]
    public Renderer[] grassRenderers;

    private static readonly int SpeedID = Shader.PropertyToID("_speed");
    private static readonly int ScaleID = Shader.PropertyToID("_Scale");
    private static readonly int DirectionID = Shader.PropertyToID("_WindDirection");

    void Start()
    {
        if (windZone == null)
            windZone = GetComponent<WindZone>();
    }

    void Update()
    {
        windZone.windMain = Mathf.Lerp(windZone.windMain, windMain, Time.deltaTime * smoothSpeed);
        windZone.windTurbulence = Mathf.Lerp(windZone.windTurbulence, windTurbulence, Time.deltaTime * smoothSpeed);
        windZone.windPulseMagnitude = Mathf.Lerp(windZone.windPulseMagnitude, pulseMagnitude, Time.deltaTime * smoothSpeed);
        windZone.windPulseFrequency = Mathf.Lerp(windZone.windPulseFrequency, pulseFrequency, Time.deltaTime * smoothSpeed);

        Quaternion targetRotation = Quaternion.Euler(0f, windDirectionY, 0f);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * smoothSpeed);

        Vector3 windDir = windZone.transform.forward;

        //Debug.Log("Wind Dir: " + windDir + " Strength: " + windZone.windMain);

        Shader.SetGlobalVector(
            "_CTI_SRP_Wind",
            new Vector4(windDir.x, windDir.z, windZone.windMain, windZone.windTurbulence)
        );

        // grass shader — reuses existing slider values
        Vector2 dir2D = new Vector2(windDir.x, windDir.z).normalized;
        foreach (var r in grassRenderers)
        {
            if (r == null) continue;
            r.sharedMaterial.SetFloat(SpeedID, windMain);
            r.sharedMaterial.SetFloat(ScaleID, pulseMagnitude);
            r.sharedMaterial.SetVector(DirectionID, new Vector4(dir2D.x, dir2D.y, 0f, 0f));
            Debug.Log($"Renderer: {r.name} | Material: {r.sharedMaterial.name} | Speed: {windMain} | Scale: {pulseMagnitude}");
        }
    }
    void OnDestroy()
    {
        foreach (var r in grassRenderers)
        {
            if (r == null) continue;
            r.sharedMaterial.SetFloat(SpeedID, 1f);
            r.sharedMaterial.SetFloat(ScaleID, 0.1f);
            r.sharedMaterial.SetVector(DirectionID, Vector4.zero);
        }
    }

    public Vector3 GetWindDirection() => transform.forward;
    public float GetWindStrength() => windZone.windMain;
}