using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.Rendering;


public static class OKLAB
{

    public static Color OK(Color c, float hue)
    {
        Vector3 lab = RTO(c);
           
        float a = lab.y;
        float b = lab.z;

        float C = 0.26f;

        float h = hue * Mathf.Deg2Rad;
        float L = 0.2f * Mathf.Sin(h-0.32f) + 0.65f;

        float newA = C * Mathf.Cos(h);
        float newB = C * Mathf.Sin(h);

        Vector3 newLab = new Vector3(L, newA, newB);

        Color finalColor = OTR(newLab);

        return finalColor;
    }
    public static Vector3 RTO(Color c)
    {
        // Convert to linear RGB
        float r = Mathf.GammaToLinearSpace(c.r);
        float g = Mathf.GammaToLinearSpace(c.g);
        float b = Mathf.GammaToLinearSpace(c.b);

        // RGB → LMS
        float l = 0.4122214708f * r + 0.5363325363f * g + 0.0514459929f * b;
        float m = 0.2119034982f * r + 0.6806995451f * g + 0.1073969566f * b;
        float s = 0.0883024619f * r + 0.2817188376f * g + 0.6299787005f * b;

        l = Mathf.Pow(l, 1f / 3f);
        m = Mathf.Pow(m, 1f / 3f);
        s = Mathf.Pow(s, 1f / 3f);

        return new Vector3(
            0.2104542553f * l + 0.7936177850f * m - 0.0040720468f * s,
            1.9779984951f * l - 2.4285922050f * m + 0.4505937099f * s,
            0.0259040371f * l + 0.7827717662f * m - 0.8086757660f * s
        );
    }

    public static Color OTR(Vector3 lab)
    {
        float l = lab.x + 0.3963377774f * lab.y + 0.2158037573f * lab.z;
        float m = lab.x - 0.1055613458f * lab.y - 0.0638541728f * lab.z;
        float s = lab.x - 0.0894841775f * lab.y - 1.2914855480f * lab.z;

        l = l * l * l;
        m = m * m * m;
        s = s * s * s;

        float r = 4.0767416621f * l - 3.3077115913f * m + 0.2309699292f * s;
        float g = -1.2684380046f * l + 2.6097574011f * m - 0.3413193965f * s;
        float b = -0.0041960863f * l - 0.7034186147f * m + 1.7076147010f * s;

        return new Color(
            Mathf.LinearToGammaSpace(r),
            Mathf.LinearToGammaSpace(g),
            Mathf.LinearToGammaSpace(b),
            1f
        );
    }

    public static Color Mix(Color c1, Color c2)
    {
        Vector3 lab1 = RTO(c1);
        float a1 = lab1.y;
        float b1 = lab1.z;
        float h1 = Mathf.Atan2(b1 ,a1);
        float C1 = Mathf.Sqrt(a1 * a1 + b1 * b1);
        Vector3 lab2 = RTO(c2);
        float a2 = lab2.y;
        float b2 = lab2.z;
        float h2 = Mathf.Atan2(b2 ,a2);
        float C2 = Mathf.Sqrt(a2 * a2 + b2 * b2);

        float dh = h2 - h1;
        if(Mathf.Abs(dh) > Mathf.PI)
        {
            dh -= Mathf.Sign(dh) * 2 * Mathf.PI;
        }
        float h = h1 + 0.5f * dh;
        float l = 0.5f * lab1.x + 0.5f * lab2.x;
        float C = 0.5f * C1 + 0.5f * C2;
        float newA = C * Mathf.Cos(h);
        float newB = C * Mathf.Sin(h);
        Vector3 returnColor = new Vector3(l, newA, newB);
        return OTR(returnColor);
    }

    public static float Dif(Color c1, Color c2)
    {
Vector3 lab1 = RTO(c1);
        float a1 = lab1.y;
        float b1 = lab1.z;
        float h1 = Mathf.Atan2(b1 ,a1);
        float C1 = Mathf.Sqrt(a1 * a1 + b1 * b1);
        Vector3 lab2 = RTO(c2);
        float a2 = lab2.y;
        float b2 = lab2.z;
        float h2 = Mathf.Atan2(b2 ,a2);
        float C2 = Mathf.Sqrt(a2 * a2 + b2 * b2);

        float dh = h2 - h1;
        if(Mathf.Abs(dh) > Mathf.PI)
        {
            dh -= 2*Mathf.PI*Mathf.Sign(dh);
        }
        return dh/(Mathf.PI/2f);
    }

    
}
