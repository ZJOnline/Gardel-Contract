using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    public static class UIManagerUtils
    {
        /// <summary>
        /// 获得指定GameObject上的UIControllerBase对象,如果没有,则创建一个
        /// </summary>
        /// <typeparam name="Controller"></typeparam>
        /// <param name="go"></param>
        /// <param name="uiHost"></param>
        /// <returns></returns>
        public static Controller GetController<Controller>(this GameObject go, UIObject uiHost)
            where Controller : UIControllerBase, new()
        {
            return uiHost.AddMissingController<Controller>(go);
        }
    }
}
