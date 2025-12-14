using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameCore.Tag
{
    public static class GameTag
    {
        public const string Untagged = "Untagged";

        public static void SetTag(GameObject go, string tagName)
        {
            go.tag = tagName;
        }

        public static bool CompareTag(GameObject go, string tagName)
        {
            return go.CompareTag(tagName);
        }
    }
}
