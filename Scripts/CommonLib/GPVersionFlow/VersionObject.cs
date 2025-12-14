using System;
using UnityEngine;

namespace GPCommon
{
    public class VersionObject
    {

        public string BaseVersionStr => $"{MainCode}.{SubCode}.0.0"; // 基准版本号
        public bool IsBaseVersion => MainPatchCode == 0 && SubPatchCode == 0;

        public readonly int MainCode;
        public readonly int SubCode;

        public readonly int MainPatchCode; // 需要和服务器同步更新
        public readonly int SubPatchCode; // 一般仅是客户端的小改动，不影响服务器

        private readonly string _versionStr;

        public VersionObject(string versionStr)
        {
            _versionStr = versionStr;

            try
            {
                var t = versionStr.Split('.');
                MainCode = int.Parse(t[0]);
                SubCode = int.Parse(t[1]);
                MainPatchCode = int.Parse(t[2]);
                SubPatchCode = int.Parse(t[3]);
            }
            catch (Exception e)
            {
                Debug.LogError($"VersionDefine:: {versionStr} parse failed");
                throw;
            }
        }

        public bool IsBeyond(VersionObject other)
        {
            if (MainCode > other.MainCode)
            {
                return true;
            }
            else if (SubCode > other.SubCode)
            {
                return true;
            }
            else if (MainPatchCode > other.MainPatchCode)
            {
                return true;
            }
            else if (SubPatchCode > other.SubPatchCode)
            {
                return true;
            }

            return false;
        }

        public override string ToString()
        {
            return _versionStr;
        }
    }
}