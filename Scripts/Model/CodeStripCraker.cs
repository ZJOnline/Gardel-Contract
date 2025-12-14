using ETHotfix;
using ILRuntime.Runtime.Intepreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETModel
{
    public static class CodeStripCraker
    {
        public static event System.Action<Dictionary<int, Dictionary<int, ILTypeInstance>>> NewBestRuneAction = new Action<Dictionary<int, Dictionary<int, ILTypeInstance>>>(CodeStripCraker_NewBestRuneAction);
        public static Dictionary<int, ILTypeInstance> t = new Dictionary<int, ILTypeInstance>();
        public static Dictionary<int, Dictionary<int, ILTypeInstance>> t2 = new Dictionary<int, Dictionary<int, ILTypeInstance>>();
        public static Dictionary<ILTypeInstance, DateTime> aa = new Dictionary<ILTypeInstance, DateTime>();
        public static Dictionary<ILTypeInstance, List<ILTypeInstance>> bb = new Dictionary<ILTypeInstance, List<ILTypeInstance>>();
        public static void DoCrake()
        {
            System.Action<Dictionary<int, Dictionary<int, ILTypeInstance>>> p1 = null;
            System.Threading.Interlocked.CompareExchange<System.Action<Dictionary<int, Dictionary<int, ILTypeInstance>>>>(ref p1, p1, p1);
            PlayerPrefs.SetFloat("DoCrack", 1);
            PlayerPrefs.GetFloat("DoCrack", 1);
        }

        private static void CodeStripCraker_NewBestRuneAction(Dictionary<int, Dictionary<int, ILTypeInstance>> obj)
        {
            
        }
    }
}
