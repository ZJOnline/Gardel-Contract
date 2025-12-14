using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlphaGroup : MonoBehaviour
{
    private SpriteRenderer[] allRenderers;

    [SerializeField]
    float m_alpha = 1;
    public float Alpha
    {
        get { return m_alpha; }
        set
        {
            if (m_alpha == value) return;

            m_alpha = value;

            foreach (var renderer in allRenderers)
            {
                if (renderer == null) continue;

                var temp = renderer.color;
                temp.a = value;
                renderer.color = temp;
            }
        }
    }

    private void OnEnable()
    {
        if (allRenderers == null)
            allRenderers = GetComponentsInChildren<SpriteRenderer>();
    }
}
