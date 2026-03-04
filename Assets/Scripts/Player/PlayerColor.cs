using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerColor : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    private Color newColor = Color.red;
    [SerializeField] private  Gradient colorGradient;
    Material mat;
    // Start is called before the first frame update
    void Start()
    {
        mat = spriteRenderer.material;
        mat.SetColor("_PlayerColor", newColor);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void setColor(Color color)
    {
        mat.SetColor("_PlayerColor", color);
    }
}
