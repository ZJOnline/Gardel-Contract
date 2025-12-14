using System.Collections.Generic;
using UnityEngine;
///<summary>
/// uv贴图闪电链
///</summary>
[RequireComponent(typeof(LineRenderer))]
[ExecuteInEditMode]
public class ChainLightning : MonoBehaviour
{
    //美术资源中进行调整
    public float detail = 0.1f;//增加后，线条数量会减少，每个线条会更长。
    public float displacement = 1f;//位移量，也就是线条数值方向偏移的最大值
    public float power = 1f;
    public int speed = 1;

    public Transform target;//链接目标
    public Transform start;
    public float yOffset = 0;
    private LineRenderer _lineRender;
    private List<Vector3> _linePosList;

    private bool _isSetByScript;
    private Vector3 _startPoint;
    private Vector3 _endPoint;

    private void Awake()
    {
        _lineRender = GetComponent<LineRenderer>();
        _linePosList = new List<Vector3>();
    }

    private void Update()
    {
        if (Time.timeScale != 0)
        {
            if(Time.frameCount % speed == 0)
            {
                UpdatePos();
            }
        }
    }

    private void UpdatePos()
    {
        _linePosList.Clear();
        Vector3 startPos = GetStartPoint() + Vector3.up * yOffset;
        Vector3 endPos = GetEndPoint() + Vector3.up * yOffset;

        CollectLinPos(startPos, endPos, displacement);
        _linePosList.Add(endPos);

        _lineRender.positionCount = _linePosList.Count;
        for (int i = 0, n = _linePosList.Count; i < n; i++)
        {
            _lineRender.SetPosition(i, _linePosList[i]);
        }
    }

    //收集顶点，中点分形法插值抖动
    private void CollectLinPos(Vector3 startPos, Vector3 destPos, float displace)
    {
        if (displace < detail)
        {
            _linePosList.Add(startPos);
        }
        else
        {

            float midX = (startPos.x + destPos.x) / 2;
            float midY = (startPos.y + destPos.y) / 2;
            float midZ = (startPos.z + destPos.z) / 2;

            midX += (float)(UnityEngine.Random.value - 0.5) * displace * power;
            midY += (float)(UnityEngine.Random.value - 0.5) * displace * power;
            midZ += (float)(UnityEngine.Random.value - 0.5) * displace * power;

            Vector3 midPos = new Vector3(midX, midY, midZ);

            CollectLinPos(startPos, midPos, displace / 2);
            CollectLinPos(midPos, destPos, displace / 2);
        }
    }

    private Vector3 GetStartPoint()
    {
        if(_isSetByScript)
        {
            return _startPoint;
        }
        else
        {
            return target == null ? Vector3.zero : target.position;
        }
    }

    private Vector3 GetEndPoint()
    {
        if(_isSetByScript)
        {
            return _endPoint;
        }
        else
        {
            return start == null ? Vector3.zero : start.position;
        }
    }

    public void SetPoint(Vector3 startPoint, Vector3 endPoint)
    {
        _isSetByScript = true;
        _startPoint = startPoint;
        _endPoint = endPoint;
        UpdatePos();
    }
}

