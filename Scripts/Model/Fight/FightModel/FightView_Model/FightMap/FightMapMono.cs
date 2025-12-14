using UnityEngine;

public class FightMapMono : MonoBehaviour
{
    public BoxCollider2D bound;
    public FightMapLayer backLayer;
    public FightMapLayer frontLayer;

    public float backLayerSpeed;
    public float battleLayerSpeed;
    public float frontLayerSpeed;

    public float mapBoundXMin;
    public float mapBoundXMax;
    public float battleLineX1;
    public float battleLineX2Min;
    public float battleLineX2Max;
    public float basementX1;
    public float basementY1;
    public float bamementX2;
    public float basementY2;

    public void ResetMapLayerPos()
    {
        backLayer.ResetPos();
        frontLayer.ResetPos();
    }
}
