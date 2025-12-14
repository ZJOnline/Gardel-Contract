/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/17 17:58:47
* 文件名：CpBattlerLayer
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 副本楼层
    /// </summary>
    public class CpBattlerLayer : UIControllerBase
    {
        [UIFieldInit("list")]
        public UnityEngine.UI.HorizontalLayoutGroup list_HorizontalLayoutGroup;
        [UIFieldInit("list")]
        public ETHotfix.UIControlPool list_UIControlPool;
        [UIFieldInit("LayerNumber")]
        public UnityEngine.UI.Text LayerNumber;
        public System.Action SizeChangeAction;
        protected override void OnAwake()
        {
            list_UIControlPool.gameObject.GetComponent<SimpleUIBehaviour>().SizeChangeAction += SizeChangeAction;
        }

        private void SetFloorData(CpCopyFloor copyFloor)
        {
            list_UIControlPool.UpdateList<CpCopyPoint, CpBattlerItem>(copyFloor.Points, (s) =>
            {
                s.SetFloorData(copyFloor);
                if (s.Data.PointId == GameDocument.Instance.CrossArenaCPManager.LastPassPointId)
                {
                    s.SetNotPass();
                }
            });
            LayerNumber.text = string.Format(GameDocument.Instance.StrLib[80035], copyFloor.Floor.ToString());
        }

        public void SetData(int index)
        {
            if (GameDocument.Instance.CrossArenaCPManager.AllFloors.Count > index && index >= 0)
            {
                CpCopyFloor copyFloor = GameDocument.Instance.CrossArenaCPManager.AllFloors[index];
                SetFloorData(copyFloor);
            }
        }
        public Vector3 GetPointPos(int index)
        {
            var item = list_UIControlPool.GetItemByIndex<CpBattlerItem>(index);
            return item.gameObject.transform.position;
        }
    }
}