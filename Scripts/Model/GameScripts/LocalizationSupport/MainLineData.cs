using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum PointType
  {
    Normally,
    password,
  }
public class MainLineData : MonoBehaviour
{
    public PointType pointType;
    public List<MainLinePointData> NodePoint;
}
