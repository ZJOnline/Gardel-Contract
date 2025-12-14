using UnityEngine;
using System.Collections;

namespace GPCommon
{
    public interface IDragActionHandler
    {
        void OnActionMouseDown(GameObject go);
        void OnActionMouseUp(GameObject go);
    }
}