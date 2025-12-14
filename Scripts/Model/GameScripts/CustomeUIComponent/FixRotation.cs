using UnityEngine;

public class FixRotation : MonoBehaviour
{
    private Transform _trans;
    void Start()
    {
        _trans = transform;
    }

    // Update is called once per frame
    void Update()
    {
        _trans.eulerAngles = Vector3.zero;
    }
}
