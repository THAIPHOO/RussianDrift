// Assets/Scripts/UI/RotatePreview.cs
using UnityEngine;

public class RotatePreview : MonoBehaviour
{
    void Update() => transform.Rotate(0, 30f * Time.deltaTime, 0);
}
