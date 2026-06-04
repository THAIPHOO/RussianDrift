using System.Collections.Generic;
using UnityEngine;

public static class InputOverride
{
    private static readonly Dictionary<string, float> _axes = new();
    private static bool _handbrake;

    public static void Set(string axis, float value) => _axes[axis] = value;

    public static float Get(string axis) =>
        _axes.TryGetValue(axis, out float v) ? v : Input.GetAxis(axis);

    public static void SetHandbrake(bool v) => _handbrake = v;
    public static bool GetHandbrake() => _handbrake || Input.GetKey(KeyCode.Space);

    public static void Reset()
    {
        _axes.Clear();
        _handbrake = false;
    }
}
