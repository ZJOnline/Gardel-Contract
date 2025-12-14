using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public static class CoroutineManger
    {
        private static CoroutineGameObjet gameObjetIns;
        public static CoroutineGameObjet GameObjetIns
        {
            get
            {
                if (gameObjetIns == null)
                    gameObjetIns = new GameObject("[CoroutineGameObjet]").AddComponent<CoroutineGameObjet>();
                return gameObjetIns;
            }
        }
        public static Coroutine StartCoroutine(IEnumerator enumerator)
        {
            return GameObjetIns.StartCoroutine(enumerator);
        }
        public static void StopCoroutine(Coroutine enumerator)
        {
            GameObjetIns.StopCoroutine(enumerator);
        }

    }
}