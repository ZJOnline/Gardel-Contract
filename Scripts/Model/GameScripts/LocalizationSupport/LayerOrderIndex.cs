using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class LayerOrderIndex : MonoBehaviour
{
    public int index;
    private int lastIndex;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (lastIndex != index)
        {
            lastIndex = index;
            transform.SetSiblingIndex(index);
        }
    }
}
