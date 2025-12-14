using System.Collections.Generic;

namespace GPCommon
{
    public class CollectorCodeBuilder : CodeBuilder
    {
        public CollectorCodeBuilder(List<string> configNames)
        {
            // Generic opening code
            AppendFormat("// Auto-generated code, do not edit.");
            AppendFormat("// From: CollectorCodeBuilder.cs");
            AppendLine("using GPCommon;");
            AppendLine("using System;");
            AppendLine("using System.Collections.Generic;");
            AppendLine("using UnityEngine;");

            LineFeed();

            WrapBracket($"public static class AssetContainerCollector",
                () =>
                {
                    AppendLine("[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]");
                    WrapBracket($"public static void Install()",
                        () =>
                        {
                            AppendLine("AssetContainer.GetContainerByName = _GetContainerByName;");
                            AppendLine("AssetContainer.GetAllContainers = _GetAllContainers;");
                            AppendLine("AssetContainer.GetAllContainerTypes = _GetAllContainerTypes;");
                        });

                    WrapBracket($"private static AssetContainer _GetContainerByName(string name)",
                        () =>
                        {
                            WrapBracket(" switch (name)", () =>
                            {
                                foreach (var configName in configNames)
                                {
                                    AppendFormat("case \"{0}\":", configName);
                                    AppendFormat("    return AC_{0}.Container;", configName);
                                }
                            });

                            AppendLine("return null;");
                        });

                    WrapBracket($"private static List<AssetContainer> _GetAllContainers()", () =>
                    {
                        WrapBracket("return new List<AssetContainer>()", () =>
                        {
                            foreach (var configName in configNames)
                            {
                                AppendFormat("AC_{0}.Container,", configName);
                            }
                        });
                        AppendLine(";");
                    });

                    WrapBracket($"private static List<Type> _GetAllContainerTypes()", () =>
                    {
                        WrapBracket("return new List<Type>()", () =>
                        {
                            foreach (var configName in configNames)
                            {
                                AppendFormat("typeof(AC_{0}),", configName);
                            }
                        });
                        AppendLine(";");
                    });
                });
        }
    }
}