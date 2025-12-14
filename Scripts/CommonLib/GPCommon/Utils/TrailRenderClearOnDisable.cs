using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GPCommon
{
    public class TrailRenderClearOnDisable : MonoBehaviour
    {
        private TrailRenderer _trail;

        private void Awake()
        {
            _trail = GetComponent<TrailRenderer>();
        }

        private void OnDisable()
        {
            if (_trail != null)
                _trail.Clear();
        }
    }
}