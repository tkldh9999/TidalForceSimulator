using UnityEngine;
using UnityEngine.Networking;

public class WaterElement : MonoBehaviour
{
    public AlienPlanetManager AlienPlanetManager;
    Vector3 firstPos;

    public WaterPlanet WaterPlanet;
    double PlanetRadius;
    double PlanetMass;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        firstPos = transform.position;
        PlanetRadius = WaterPlanet.radius;
        PlanetMass = WaterPlanet.mass;
    }

    // Update is called once per frame
    void Update()
    {
        double total_dH = 0;
        foreach (AlienPlanet planet in AlienPlanetManager.alienPlanets)
        {
            Vector3 ToAlienPlanet = (planet.transform.position - WaterPlanet.transform.position).normalized;
            double cos = Vector3.Dot(transform.right, ToAlienPlanet);

            double dH = (((3f * cos * cos - 1f) * (Constants.G * planet.mass * PlanetRadius * PlanetRadius)) / (((Constants.G * PlanetMass) / (PlanetRadius * PlanetRadius)) * 2 * (Vector3.Distance(WaterPlanet.transform.position, planet.transform.position) * Vector3.Distance(WaterPlanet.transform.position, planet.transform.position) * Vector3.Distance(WaterPlanet.transform.position, planet.transform.position) * Constants.OneBlockInUniverse * Constants.OneBlockInUniverse * Constants.OneBlockInUniverse))) / Constants.OneBlockInEarth;
            total_dH += dH;
        }
        transform.position = firstPos + (transform.right * Mathf.Max((float)total_dH, -WaterPlanet.surfaceOffset));
    }
}