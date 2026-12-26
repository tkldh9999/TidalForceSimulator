using UnityEngine;

public abstract class Planet : MonoBehaviour
{
    public double mass;
    public double radius;
    public float UnityRadius;

    protected virtual void Awake()
    {
        ApplyScaleFromRadius();
    }

    private void Update()
    {
        ApplyScaleFromRadius();
    }

    public void ApplyScaleFromRadius()
    {
        float R = (float)(radius * 2 / Constants.OneBlockInPlanet);
        transform.localScale = new Vector3(R, R, R);
        UnityRadius = R / 2;
    }
}
