using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class AlienPlanetManager : MonoBehaviour
{
    [Header("Planet Spawn")]
    public AlienPlanet alienPlanetPrefab;
    public WaterPlanet waterPlanet;        // 비워두면 Awake에서 자동 탐색
    public LayerMask planetLayerMask = ~0; // AlienPlanet, WaterPlanet 콜라이더 레이어
    public Transform planetContainer;      // 선택: 소환된 AlienPlanet을 묶을 부모
    public bool includeScenePlanetsOnAwake = true;

    [Header("Edit UI (Inspector 연결)")]
    public GameObject editPanel;
    public TMP_InputField massInput;
    public TMP_InputField radiusInput;
    public TMP_Text distanceText;          // 가운데 WaterPlanet과의 거리 표시
    public Button applyButton;
    public Button closeButton;
    public Button removeButton;          // AlienPlanet 선택 시에만 표시/작동

    // 모든 외계행성 리스트 (WaterPlanet은 별도이므로 제외)
    public List<AlienPlanet> alienPlanets = new List<AlienPlanet>();

    private Camera mainCam;
    private Planet selectedPlanet; // AlienPlanet, WaterPlanet 모두 수용

    void Awake()
    {
        mainCam = Camera.main;

        if (waterPlanet == null)
            waterPlanet = FindAnyObjectByType<WaterPlanet>();

        if (includeScenePlanetsOnAwake)
            RefreshAlienPlanetList();

        if (editPanel != null)
            editPanel.SetActive(false);

        if (applyButton != null)
            applyButton.onClick.AddListener(ApplyPlanetStats);

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseEditUI);

        if (removeButton != null)
            removeButton.onClick.AddListener(RemoveSelectedAlienPlanet);
    }

    void OnDestroy()
    {
        if (applyButton != null)
            applyButton.onClick.RemoveListener(ApplyPlanetStats);

        if (closeButton != null)
            closeButton.onClick.RemoveListener(CloseEditUI);

        if (removeButton != null)
            removeButton.onClick.RemoveListener(RemoveSelectedAlienPlanet);
    }

    void Update()
    {
        UpdateDistanceUI();

        if (!Input.GetMouseButtonDown(0))
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (mainCam == null)
            mainCam = Camera.main;
        if (mainCam == null)
            return;

        Vector3 mousePos = Input.mousePosition;
        if (!mainCam.orthographic)
            mousePos.z = Mathf.Abs(mainCam.transform.position.z);

        Vector3 worldPos = mainCam.ScreenToWorldPoint(mousePos);
        Vector2 clickPos2D = new Vector2(worldPos.x, worldPos.y);

        // AlienPlanet이든 WaterPlanet이든 Planet 상속 컴포넌트면 선택 후 수정 UI 오픈
        Collider2D hitCollider = Physics2D.OverlapPoint(clickPos2D, planetLayerMask);
        if (hitCollider != null)
        {
            Planet hitPlanet = hitCollider.GetComponentInParent<Planet>();
            if (hitPlanet != null)
            {
                OpenEditUI(hitPlanet);
                return;
            }
        }

        // 허공 클릭 시 새 AlienPlanet 소환
        CloseEditUI();
        SpawnAlienPlanet(clickPos2D);
    }

    private void UpdateDistanceUI()
    {
        if (distanceText == null)
            return;

        if (editPanel == null || !editPanel.activeSelf || selectedPlanet == null)
            return;

        if (waterPlanet == null)
        {
            distanceText.text = "Distance: ?";
            return;
        }

        if (selectedPlanet == waterPlanet)
        {
            distanceText.text = "Center";
            return;
        }

        Vector3 p1 = waterPlanet.transform.position;
        Vector3 p2 = selectedPlanet.transform.position;
        p1.z = 0f;
        p2.z = 0f;

        double distUnity = Vector3.Distance(p1, p2);
        double distMeters = distUnity * Constants.OneBlockInUniverse;

        distanceText.text = $"Distance: {distMeters}m";
    }
    private void SpawnAlienPlanet(Vector2 spawnPos2D)
    {
        if (alienPlanetPrefab == null)
        {
            Debug.LogWarning("AlienPlanetManager: alienPlanetPrefab이 비어 있습니다.");
            return;
        }

        Vector3 spawnPos = new Vector3(spawnPos2D.x, spawnPos2D.y, 0f);
        AlienPlanet spawned = Instantiate(alienPlanetPrefab, spawnPos, Quaternion.identity, planetContainer);
        spawned.name = $"AlienPlanet_{spawned.GetInstanceID()}";
        spawned.gameObject.SetActive(true);

        RegisterAlienPlanet(spawned);
    }

    public void RegisterAlienPlanet(AlienPlanet planet)
    {
        if (planet != null && !alienPlanets.Contains(planet))
            alienPlanets.Add(planet);
    }

    public void UnregisterAlienPlanet(AlienPlanet planet)
    {
        if (planet != null)
            alienPlanets.Remove(planet);
    }

    public void RefreshAlienPlanetList()
    {
        alienPlanets.Clear();
        AlienPlanet[] found = FindObjectsByType<AlienPlanet>(FindObjectsSortMode.None);
        for (int i = 0; i < found.Length; i++)
        {
            if (found[i] != null)
                alienPlanets.Add(found[i]);
        }
    }

    private void OpenEditUI(Planet planet)
    {
        selectedPlanet = planet;

        if (editPanel == null)
            return;

        if (massInput != null)
            massInput.text = planet.mass.ToString("G", CultureInfo.InvariantCulture);

        if (radiusInput != null)
            radiusInput.text = planet.radius.ToString("G", CultureInfo.InvariantCulture);

        bool isAlien = planet is AlienPlanet;
        if (removeButton != null)
        {
            removeButton.gameObject.SetActive(isAlien);
            removeButton.interactable = isAlien;
        }

        editPanel.SetActive(true);
        UpdateDistanceUI();
    }

    public void RemoveSelectedAlienPlanet()
    {
        if (selectedPlanet is not AlienPlanet alienPlanet)
            return;

        UnregisterAlienPlanet(alienPlanet);
        Destroy(alienPlanet.gameObject);
        CloseEditUI();
    }

    public void ApplyPlanetStats()
    {
        if (selectedPlanet == null)
            return;

        bool massOk = TryParsePositiveDouble(massInput != null ? massInput.text : null, out double newMass);
        bool radiusOk = TryParsePositiveDouble(radiusInput != null ? radiusInput.text : null, out double newRadius);

        if (!massOk || !radiusOk)
        {
            Debug.LogWarning("질량과 반지름은 0보다 큰 숫자로 입력하세요.");
            return;
        }

        // Planet 베이스의 mass, radius를 직접 갱신 (AlienPlanet / WaterPlanet 공통)
        selectedPlanet.mass = newMass;
        selectedPlanet.radius = newRadius;
        selectedPlanet.ApplyScaleFromRadius();

        CloseEditUI();
    }

    public void CloseEditUI()
    {
        selectedPlanet = null;

        if (removeButton != null)
            removeButton.interactable = false;

        if (editPanel != null)
            editPanel.SetActive(false);
    }

    private static bool TryParsePositiveDouble(string raw, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        string normalized = raw.Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
               && !double.IsNaN(value)
               && !double.IsInfinity(value)
               && value > 0.0;
    }
}
