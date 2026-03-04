using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset;
    void Start()
    {
        offset = new Vector3(0, 0, -100);
    }
    void LateUpdate()
    {
        transform.position = player.position + offset;
    }
}
