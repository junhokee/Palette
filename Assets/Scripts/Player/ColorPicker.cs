using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorPicker : MonoBehaviour
{
    private  SpriteRenderer colorPickerSprite;
    [SerializeField] private  Gradient colorGradient;
    private Color colorPickerColor;
    public Transform colorWheel;
    private Vector3 off;
    public Transform player;
    private float smoothSpeed = 20f;
    // Start is called before the first frame update
    void Start()
    {
        colorPickerColor = Color.red;
        colorPickerSprite = GetComponent<SpriteRenderer>();
        off = new Vector3(-0.1f, 1.5f, 6);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
   void LateUpdate()
    {
        Vector3 targetPos = player.position + off;
        transform.position = Vector3.Lerp(
            transform.position,
            targetPos,
            smoothSpeed * Time.deltaTime
        );
    }
    public void setColor(Color color)
    {
        
        colorPickerSprite.color = color;
    }
}
