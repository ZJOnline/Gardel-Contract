using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EditorImagePointScript : MonoBehaviour
{
    public Color rayColor = Color.white;
    public float padding = 100;
    public GameObject go;
    private int x = 0;
    private int y = 0;
    public List<Vector3> path_objs = new List<Vector3>();
    void OnDrawGizmos()
    {
        Gizmos.color = rayColor;
        if (go==null)
        {
            return;
        }
        var widht = (go.transform as RectTransform).rect.width;
        var height = (go.transform as RectTransform).rect.height;
        path_objs.Clear();
        x = 0;
        if (padding<30)
        {
            return;
        }
        while (x * padding <= widht)
        {
            y = 0;
            while (y * padding <= height)
            {
                path_objs.Add(new Vector3(x * padding - widht / 2, y * padding - height / 2));
                y++;
                if (y > 100)
                {
                    break;
                }
            }
            x++;
            if (x > 100)
            {
                break;
            }
        }
       var m= go.transform.localToWorldMatrix;
        for (int i = 0; i < path_objs.Count; i++)
        {
            Vector3 position = path_objs[i];
            if (i > 0)
            {
                Gizmos.DrawWireSphere(m.MultiplyPoint3x4(position), 0.1f);
            }
        }
    }
}
