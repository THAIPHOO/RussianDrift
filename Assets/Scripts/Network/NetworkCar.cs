using Mirror;
using UnityEngine;

public class NetworkCar : NetworkBehaviour
{
    [SyncVar] public float NetU;
    [SyncVar] public float NetV;
    [SyncVar] public float NetSpeed;

    public float sendRate = 20f;

    private float            _timer;
    private CarOnSurface     _car;
    private KleinBottleTrack _track;

    void Start()
    {
        _car   = GetComponent<CarOnSurface>();
        _track = FindAnyObjectByType<KleinBottleTrack>();
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        _timer += Time.deltaTime;
        if (_timer < 1f / sendRate) return;
        _timer = 0f;

        if (_car != null)
            CmdSendState(_car.U, _car.V, _car.SpeedKph);
    }

    [Command]
    void CmdSendState(float u, float v, float speed)
    {
        NetU     = u;
        NetV     = v;
        NetSpeed = speed;
    }
}