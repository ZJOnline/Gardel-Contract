using UnityEditor;
using System;

namespace GPCommon
{
    public class NewBuildOptionWizard : ScriptableWizard
    {
        public BuildOptions BuildOption;
        public Action<BuildOptions> OnCreate;

        public static void DisplayWizard(Action<BuildOptions> onCreate)
        {
            // Display wizard
            var wizard =
                ScriptableWizard.DisplayWizard<NewBuildOptionWizard>("New Build Option wizard", "Create");

            // Setup
            wizard.BuildOption = BuildOptions.None;
            wizard.OnCreate = onCreate;
        }

        void OnWizardCreate()
        {
            OnCreate?.Invoke(BuildOption);
        }
    }
}