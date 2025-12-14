using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class IconCalculator
{
    public static void ChooseIconResForPlatform(Texture2D[] sources, BuildTargetGroup targetGroup)
    {
        if (sources == null || sources.Length == 0)
            return;

        var temp = new List<Texture2D>(sources);
        temp = temp.OrderBy((a) => a.width).ToList();

        var iconSizes = PlayerSettings.GetIconSizesForTargetGroup(targetGroup);

        var result = new List<Texture2D>();
        foreach (var size in iconSizes)
        {
            var useDefault = true;

            foreach (var t in temp)
            {
                if (t.width < size) continue;

                result.Add(t);
                useDefault = false;
                break;
            }

            if (useDefault)
                result.Add(temp.Last());
        }

        PlayerSettings.SetIconsForTargetGroup(targetGroup, result.ToArray());
    }
}