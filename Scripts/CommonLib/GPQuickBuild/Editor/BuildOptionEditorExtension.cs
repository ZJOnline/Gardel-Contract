using System;
using System.Collections.Generic;
using UnityEditor;

namespace GPCommon
{
    public static class BuildOptionEditorExtension
    {
        public static bool IsValid(this BuildOptions buildOption)
        {
            return (int) buildOption != 0;
        }

        public static BuildOptions GetBuildOptions(this BuildConfig buildConfig)
        {
            return (BuildOptions) buildConfig.BuildOptionInt;
        }

        public static List<BuildOptions> GetBuildOptionList(this BuildConfig buildConfig)
        {
            var currentOptions = new List<BuildOptions>();

            var arrays = Enum.GetValues(typeof(BuildOptions));
            for (var i = 0; i < arrays.LongLength; i++)
            {
                var buildOption = (BuildOptions) arrays.GetValue(i);
                if (!buildOption.IsValid()) continue;

                if (buildConfig.HasBuildOption(buildOption))
                    currentOptions.Add(buildOption);
            }

            return currentOptions;
        }

        public static bool HasBuildOption(this BuildConfig buildConfig, BuildOptions buildOption)
        {
            return (buildConfig.GetBuildOptions() & buildOption) != 0;
        }

        public static void DeleteBuildOption(this BuildConfig buildConfig, BuildOptions buildOption)
        {
            buildConfig.SetBuildOption(buildConfig.GetBuildOptions() & ~buildOption);
        }

        public static void AddBuildOption(this BuildConfig buildConfig, BuildOptions buildOption)
        {
            buildConfig.SetBuildOption(buildConfig.GetBuildOptions() | buildOption);
        }

        private static void SetBuildOption(this BuildConfig buildConfig, BuildOptions newValue)
        {
            buildConfig.BuildOptionInt = (int) newValue;
        }
    }
}
