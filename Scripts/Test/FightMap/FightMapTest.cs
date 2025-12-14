using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightMapTest : MonoBehaviour
{
    private FightMapMono _fightMapMono;
    private FightCamera _fightCamera;
    void Start()
    {
        _fightMapMono = (FightMapMono)FindObjectOfType(typeof(FightMapMono));
        Camera camera = (Camera)FindObjectOfType(typeof(Camera));
        _fightCamera = new FightCamera(camera.transform.parent);

        _fightMapMono.backLayer.Init(camera.transform, _fightMapMono.battleLayerSpeed, _fightMapMono.backLayerSpeed);
        _fightMapMono.frontLayer.Init(camera.transform, _fightMapMono.battleLayerSpeed, _fightMapMono.frontLayerSpeed);
    }


    private bool _isClickDown = false;
    private void Update()
    {
        if (!_isClickDown)
        {
            _isClickDown = Input.GetMouseButtonDown(0);
        }

        if (_isClickDown)
        {
            _isClickDown = !Input.GetMouseButtonUp(0);
        }

        if (_isClickDown)
        {
            var xOffset = -Input.GetAxis("Mouse X") * _fightMapMono.battleLayerSpeed;
            //_fightCamera.Drag(xOffset);
        }

        _fightMapMono.backLayer.UpdateSpeed(_fightMapMono.battleLayerSpeed, _fightMapMono.backLayerSpeed);
        _fightMapMono.frontLayer.UpdateSpeed(_fightMapMono.battleLayerSpeed, _fightMapMono.frontLayerSpeed);
    }
}
