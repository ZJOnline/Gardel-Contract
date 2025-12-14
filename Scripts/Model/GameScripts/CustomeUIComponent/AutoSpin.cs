using UnityEngine;

public class AutoSpin : MonoBehaviour
{
    public Vector3 Speed = new Vector3(0, 0, 10);
    private Transform _trans;
    // Start is called before the first frame update
    void Start()
    {
        _trans = transform;
    }

    // Update is called once per frame
    [ExecuteInEditMode]
    void Update()
    {
        _trans.Rotate(Speed);
    }
}
