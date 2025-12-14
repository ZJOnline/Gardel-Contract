using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class OccTileViewAgent
    {
        GameObjectPool gameObjectPool;
        const string displayName = "OccTileViewAgent";
        internal void InitPool()
        {
            if (gameObjectPool == null)
            {
                gameObjectPool = GameObjectPool.CreateSetActivePool(displayName, TheWarMapController.Instance.transform, false);
            }
            else {
                gameObjectPool.ClearAll();
            }
        }
        internal OccTileView GetOccTileView()
        {
            var go = gameObjectPool.Get(TheWarMapController.Instance.OccTileViewTemplate.gameObject, TheWarMapController.Instance.transform);
            var occController = go.GetComponent<OccTileView>();
            return occController;
        }
        internal void RealseOccTitle(OccTileView occController)
        {
            gameObjectPool?.Release(occController.gameObject);
        }
        internal void DisposePool()
        {
            if (gameObjectPool != null)
            {
                gameObjectPool.ClearAll();
            }
            gameObjectPool = null;
        }
    }
}