
using System.Collections.Generic;
using UnityEngine;

// Расставляет конусы/флаги вдоль трассы; объектный пул — без лишнего Instantiate
public class ObjectSpawner : MonoBehaviour
{
    [Header("Трасса")]
    public KleinBottleTrack track;

    [Header("Префабы")]
    public GameObject conePrefab;        // конус-разделитель
    public GameObject startLinePrefab;   // линия старта/финиша
    public int        coneCount = 24;    // количество конусов

    // Объектный пул: переиспользуем объекты вместо повторного Instantiate
    private readonly List<GameObject> _pool = new();

    void Start()
    {
        PlaceCones();
        PlaceStartLine();
    }

    void PlaceCones()
    {
        for (int i = 0; i < coneCount; i++)
        {
            float u = i / (float)coneCount * Mathf.PI * 2f;

            // Конус справа от края дороги
            float   vEdge  = track.data.roadWidth + 0.4f;
            Vector3 pos    = track.KleinPoint(u, vEdge);
            Vector3 normal = track.SurfaceNormal(u, vEdge);
            Vector3 fwd    = track.Tangent(u);

            GameObject cone = GetOrCreate();
            cone.transform.SetPositionAndRotation(pos,
                Quaternion.LookRotation(fwd, normal));
            cone.SetActive(true);
        }
    }

    void PlaceStartLine()
    {
        if (!startLinePrefab) return;
        Vector3 pos    = track.KleinPoint(0f, 0f);
        Vector3 normal = track.SurfaceNormal(0f, 0f);
        Vector3 fwd    = track.Tangent(0f);
        Instantiate(startLinePrefab, pos, Quaternion.LookRotation(fwd, normal));
    }

    // Пул: вернуть неактивный объект или создать новый
    GameObject GetOrCreate()
    {
        foreach (var obj in _pool)
            if (!obj.activeSelf) return obj;

        var newObj = Instantiate(conePrefab, transform);
        newObj.SetActive(false);
        _pool.Add(newObj);
        return newObj;
    }
}