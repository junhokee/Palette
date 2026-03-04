using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ColorWheel : MonoBehaviour
{
    private  SpriteRenderer wheel;
    const float START_ANGLE = 70.4f;
    public Transform player;
    private Vector3 offset;
    private float smoothSpeed = 20f;

    void Start()
    {
        wheel = GetComponent<SpriteRenderer>();
        offset = new Vector3(-0.1f, 0.5f, 6);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (player == null) return;

        Vector3 targetPos = player.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            targetPos,
            smoothSpeed * Time.deltaTime
        );

    }

    public void rotateWheel(float angle)
    {
        
        transform.eulerAngles = new Vector3(0, 0, START_ANGLE + angle);
    }
}
