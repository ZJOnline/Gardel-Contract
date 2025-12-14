using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QueryObject : MonoBehaviour
{
    [SerializeField]
    private string Name;
    [SerializeField]
    private int content;
    public int Content
    {
        get => content;
    }
}
