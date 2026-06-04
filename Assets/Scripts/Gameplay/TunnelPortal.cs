
using UnityEngine;

// Прикрепить к Trigger-коллайдеру в точке самопересечения бутылки Клейна.
// Два портала: вход и выход туннеля.
//
// Collision Matrix (Edit → Project Settings → Physics):
//   Layer "CarOuter"  ↔ "TrackOuter" : ✅ | "TrackInner" : ❌
//   Layer "CarInner"  ↔ "TrackOuter" : ❌ | "TrackInner" : ✅
public class TunnelPortal : MonoBehaviour
{
    [Header("Слои")]
    public string targetLayer = "CarInner"; // слой после прохода

    [Header("Переход")]
    public float transitionDuration = 1.5f; // длительность переворота камеры

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Переключить физический слой машины
        other.gameObject.layer = LayerMask.NameToLayer(targetLayer);

        // Плавный переворот камеры
        var camRig = FindAnyObjectByType<CameraRig>();
        camRig?.InvertSmooth(transitionDuration);

        Debug.Log($"[Portal] Переход → слой '{targetLayer}'");
    }
}