using System;
using UnityEngine;
using Random = UnityEngine.Random;

#if UNITY_EDITOR
using UnityEditor;
[ExecuteInEditMode]
#endif
public class ShakeBehaviour : MonoBehaviour
{
    public float duration = 1;
    public float interval = 0.03f;
    public float strengthX = 1;
    public float strengthY = 1;
    public float rotateStrenth = 0;
    public float startDumpTime = -1;

    private Transform _trans;
    private Vector3 _initPos;
    private bool _isShake;
    private float _durationTick;
    private float _intervalTick;
    private Vector3 _strengthVector = Vector3.zero;
    private Vector3 _rotateVector = Vector3.zero;


    private void Awake()
    {
        _trans = transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (_isShake)
        {
            if (_durationTick > duration)
            {
                _isShake = false;
                transform.localPosition = _initPos;
                transform.localEulerAngles = Vector3.zero;
            }
            else
            {
                _durationTick += Time.deltaTime;
                _intervalTick += Time.deltaTime;
                if (_intervalTick >= interval)
                {
                    _intervalTick = 0;
                    DoShake();
                }
            }
        }
    }

    public void Shake()
    {
        Shake(duration, interval, strengthX, strengthY, rotateStrenth, startDumpTime);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="duration"></param>
    /// <param name="interval"></param>
    /// <param name="strengthX"></param>
    /// <param name="strengthY"></param>
    /// <param name="rotateStrenth"></param>
    /// <param name="startDumpTime">开始衰减时间，-1不衰减</param>
    public void Shake(float duration, float interval, float strengthX, float strengthY, float rotateStrenth, float startDumpTime)
    {
        if (!_isShake)
        {
            _initPos = _trans.localPosition;
        }
        this.duration = duration;
        this.interval = interval;
        this.strengthX = strengthX;
        this.strengthY = strengthY;
        this.rotateStrenth = rotateStrenth;
        this.startDumpTime = startDumpTime;
        _durationTick = 0;
        _intervalTick = interval;
        _isShake = true;
    }
    private void OnDisable()
    {
        _isShake = false;
#if UNITY_EDITOR
        EditorApplication.update -= Update;
#endif        
    }

    private void DoShake()
    {
        _strengthVector.x = Random.Range(-strengthX, strengthX);
        _strengthVector.y = Random.Range(-strengthY, strengthY);
        _rotateVector.z = Random.Range(-rotateStrenth, rotateStrenth);
        if (startDumpTime >= 0 && _durationTick >= startDumpTime)
        {
            float t = (_durationTick - startDumpTime) / (duration - startDumpTime);
            _strengthVector.x = Mathf.Lerp(_strengthVector.x, 0, t);
            _strengthVector.y = Mathf.Lerp(_strengthVector.y, 0, t);
            _rotateVector.z = Mathf.Lerp(_rotateVector.z, 0, t);
        }

        _trans.localPosition = _initPos + _strengthVector;
        _trans.localEulerAngles = _rotateVector;
    }
    
#if UNITY_EDITOR
    private void OnEnable()
    {
        EditorApplication.update += Update;
    }
#endif
}
