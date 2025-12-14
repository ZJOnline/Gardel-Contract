using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    public class VersionConfigFactory : IVersionFlowConfigFactory
    {

        public IVersionFlowConfig Create(string name)
        {
            name = name.ToLower();
            switch (name)
            {
                case "internal":
                    return new Internal();
                case "external":
                    return new External();
                case "us":
                    return new US();
                case "cn":
                    return new CN();
                default:
                    return new Internal();
            }
        }

        public IVersionFlowConfig CurrentFlowConfigForEditor()
        {
            return Create(VersionManager.BuildConfig.VersionFlowConfig);
        }

        public string CurrentVersionCode()
        {
            return VersionManager.BuildConfig.BundleVersion;
        }

        public string CurrentPkgDownloadUrl()
        {
            return VersionManager.BuildConfig.PkgURL;
        }

        public string CurrentChannelTag()
        {
            return VersionManager.BuildConfig.ChannelTag;
        }

        public class Internal : IVersionFlowConfig
        {
            public string ConfigName => "internal";

            public string VersionFileName => "version.txt";

            public string PendingVersionFileName => "pending_version.txt";

            public string TrialVersionFileName => "trial_version.txt";

            public string VersionUrlPrefix => "https://update-g06.huanyz.com";

            public string ResourceUrlPrefix => "https://update-g06.huanyz.com";

            public VersionFlowUploaderType UploaderType => VersionFlowUploaderType.AliCdn;

            public string UploaderConfigFilePath => "versionFlowConfig/internal.json";

            public string PackageUrlFileName => "pkgurl.txt";
        }

        public class External : IVersionFlowConfig
        {
            public string ConfigName => "external";

            public string VersionFileName => "version.txt";

            public string PendingVersionFileName => "pending_version.txt";

            public string TrialVersionFileName => "trial_version.txt";

            public string VersionUrlPrefix => "https://update-g06.huanyz.com";

            public string ResourceUrlPrefix => "https://update-g06.huanyz.com";

            public VersionFlowUploaderType UploaderType => VersionFlowUploaderType.AliCdn;

            public string UploaderConfigFilePath => "versionFlowConfig/external.json";

            public string PackageUrlFileName => "pkgurl.txt";
        }


        public class US : IVersionFlowConfig
        {
            public string ConfigName => "us";

            public string VersionFileName => "version.txt";

            public string PendingVersionFileName => "pending_version.txt";

            public string TrialVersionFileName => "trial_version.txt";

            public string VersionUrlPrefix => "https://update-g06.huanyz.com";

            public string ResourceUrlPrefix => "https://update-g06.huanyz.com";

            public VersionFlowUploaderType UploaderType => VersionFlowUploaderType.AliCdn;

            public string UploaderConfigFilePath => "versionFlowConfig/us.json";

            public string PackageUrlFileName => "pkgurl.txt";
        }

        public class CN : IVersionFlowConfig
        {
            public string ConfigName => "cn";

            public string VersionFileName => "version.txt";

            public string PendingVersionFileName => "pending_version.txt";

            public string TrialVersionFileName => "trial_version.txt";

            public string VersionUrlPrefix => "https://update-g06.huanyz.com";

            public string ResourceUrlPrefix => "https://update-g06.huanyz.com";

            public VersionFlowUploaderType UploaderType => VersionFlowUploaderType.AliCdn;

            public string UploaderConfigFilePath => "versionFlowConfig/cn.json";

            public string PackageUrlFileName => "pkgurl.txt";
        }
    }
}
