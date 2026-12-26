using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class WaterPlanet : Planet
{
    [Header("2D Water Particle Spawn")]
    public WaterElement waterElementPrefab;
    [Min(3)] public int particleCount = 24;
    public float surfaceOffset = 0.05f; // UnityRadius + 이 값만큼 떨어진 원형 반경
    public bool parentToPlanet = false;

    [Header("Water Contour Line")]
    public float lineWidth = 0.04f;
    public Material lineMaterial; // 비워두면 기본 Sprites/Default 사용

    private readonly List<WaterElement> spawnedParticles = new List<WaterElement>();
    private LineRenderer lineRenderer;

    protected override void Awake()
    {
        base.Awake();
        SetupLineRenderer();
        SpawnWaterParticles2D();
    }

    private void SetupLineRenderer()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = true;
        lineRenderer.positionCount = 0;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;

        if (lineMaterial != null)
        {
            lineRenderer.sharedMaterial = lineMaterial;
        }
        else if (lineRenderer.sharedMaterial == null)
        {
            Shader defaultShader = Shader.Find("Sprites/Default");
            if (defaultShader != null)
                lineRenderer.sharedMaterial = new Material(defaultShader);
        }
    }

    public void SpawnWaterParticles2D()
    {
        if (waterElementPrefab == null || particleCount < 3) return;

        ClearSpawnedParticles();

        float spawnRadius = UnityRadius + surfaceOffset;
        Vector3 center = new Vector3(transform.position.x, transform.position.y, 0f);

        for (int i = 0; i < particleCount; i++)
        {
            float angle = (Mathf.PI * 2f * i) / particleCount;

            // 중심에서 입자로 향하는 2D 단위벡터 (= 중심 방향의 반대)
            Vector3 outwardDir = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
            Vector3 pos = center + outwardDir * spawnRadius;

            // 프리팹의 +X(right)가 바깥쪽을 향하도록 Z축 회전
            float angleDeg = angle * Mathf.Rad2Deg;
            Quaternion rot = Quaternion.Euler(0f, 0f, angleDeg);

            Transform parent = parentToPlanet ? transform : null;
            WaterElement particle = Instantiate(waterElementPrefab, pos, rot, parent);
            particle.name = $"WaterElement_{i}";
            particle.gameObject.SetActive(true);

            spawnedParticles.Add(particle);
        }

        UpdateLinePositions();
    }

    private void LateUpdate()
    {
        UpdateLinePositions();
    }

    public void UpdateLinePositions()
    {
        if (lineRenderer == null) return;

        // null이 섞여 있을 경우를 대비해 유효한 입자만 집계
        int validCount = 0;
        for (int i = 0; i < spawnedParticles.Count; i++)
        {
            if (spawnedParticles[i] != null)
                validCount++;
        }

        if (validCount < 2)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.positionCount = validCount;

        int index = 0;
        for (int i = 0; i < spawnedParticles.Count; i++)
        {
            if (spawnedParticles[i] == null) continue;

            Vector3 p = spawnedParticles[i].transform.position;
            p.z = 0f;
            lineRenderer.SetPosition(index++, p);
        }
    }

    public void ClearSpawnedParticles()
    {
        for (int i = 0; i < spawnedParticles.Count; i++)
        {
            if (spawnedParticles[i] != null)
            {
                Destroy(spawnedParticles[i].gameObject);
            }
        }
        spawnedParticles.Clear();

        if (lineRenderer != null)
            lineRenderer.positionCount = 0;
    }
}
