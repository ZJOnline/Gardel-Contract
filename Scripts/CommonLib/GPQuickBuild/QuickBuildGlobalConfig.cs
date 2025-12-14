using System.Collections.Generic;
using UnityEngine;

namespace GPCommon
{
    public class QuickBuildGlobalConfig: ScriptableObject
    {
        public List<BuildConfig.DefineSymbol> DefineList = new List<BuildConfig.DefineSymbol>();
    }
}