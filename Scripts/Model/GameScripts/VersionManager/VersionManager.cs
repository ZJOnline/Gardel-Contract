using ETModel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public static class VersionManager
    {
        private static BuildConfig s_buildConfig;
        public static BuildConfig BuildConfig
        {
            get
            {
                if (s_buildConfig == null)
                    s_buildConfig = BuildConfig.LoadCurrentBuildConfig();

                return s_buildConfig;
            }
        }

        public static string PatchVersion { get; private set; }
        public static string BaseVersion { get; private set; }

        private static string s_finalVersion;
        public static string FinalVersion
        {
            get => OverrideFinalVersion.IsNullOrEmpty() ? s_finalVersion : OverrideFinalVersion;
            private set => s_finalVersion = value;
        }
        public static string OverrideFinalVersion { get; set; }

        public static bool IsPendingRelease
        {
            get
            {
                var value = PlayerPrefs.GetInt("EnablePendingRelease", 0);
                return value == 1;
            }
            set
            {
                PlayerPrefs.SetInt("EnablePendingRelease", value ? 1 : 0);
            }
        }

        public static string VersionPlatformKeyword => VersionFlow.PlatformKeyword;

        public static async ETTask<bool> Start(IVersionFlowView view, Action<string, long> newuserreportCall = null)
        {
            VersionConfigFactory factor = new VersionConfigFactory();
            var vfConf = factor.Create(BuildConfig.VersionFlowConfig);

            bool result = await VersionFlow.Start(vfConf, BuildConfig.ChannelTag, view, IsPendingRelease, new VersionTranslator(), newuserreportCall);
            UpdatePatchVersion();

            return result;
        }

        public static async Task<bool> CheckNewVersionArrived()
        {
#if SkipVersionFlow
            return false;
#else
            var result = await VersionFlow.CheckVersionStatusInGame();
            if (
                result != VersionCompareResult.Success &&
                result != VersionCompareResult.OptionalPatch
                )
            {
                return true;
            }
            else
            {
                return false;
            }
#endif
        }

        public static void UpdatePatchVersion()
        {
            var version = VersionFlow.GetLocalVersion();
            if (version.IsFromPatch)
            {
                PatchVersion = version.Obj.ToString();
                FinalVersion = PatchVersion;
            }
            else
            {
                PatchVersion = "n/a";
                FinalVersion = version.Obj.ToString();
            }

        }
    }
}
