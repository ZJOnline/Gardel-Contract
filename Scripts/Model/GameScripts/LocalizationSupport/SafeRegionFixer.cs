using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeRegionFixer : MonoBehaviour
{
    public int width;
    public int height;

    public Transform EffectRoot;

    public List<ParticleSystemRenderer> topBottm = new List<ParticleSystemRenderer>();
    public List<ParticleSystemRenderer> leftRight = new List<ParticleSystemRenderer>();
    [ContextMenu("Test")]
    public void Calc()
    {
        EffectRoot.localScale = new Vector3(width, height, 1);
        foreach (var line in topBottm)
        {
            if (line == null) continue;

            line.transform.localScale = new Vector3(width, 1);
            line.material.mainTextureScale = new Vector2(width * 0.1f, 1);
        }
        foreach (var line in leftRight)
        {
            if (line == null) continue;

            line.transform.localScale = new Vector3(height, 1);
            line.material.mainTextureScale = new Vector2(height * 0.1f, 1);
        }

    }
}
