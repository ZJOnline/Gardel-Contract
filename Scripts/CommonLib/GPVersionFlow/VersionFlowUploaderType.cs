using System;

namespace GPCommon
{
    public enum VersionFlowUploaderType
    {
        SFtp,
        TencentCos, // 配置教程 https://cloud.tencent.com/document/product/436/10976
        AliCdn // 推荐使用
    }

    [Serializable]
    public class SFtploaderConfig
    {
        public string host;
        public int port; // ssh 端口，一般是22
        public string user;
        public string pass;
        public string path; //指定远程服务器目录
    }

    [Serializable]
    public class TencentCosUploaderConfig
    {
        public string secret_key;
        public string secret_id;
        public string bucket;
        public string region;
        public string path; //指定cdn目录
    }

    [Serializable]
    public class AliCdnUploaderConfig
    {
        /// Endpoint表示OSS对外服务的访问域名 eg. oss-cn-hangzhou.aliyuncs.com
        public string endPoint;

        public string accessKeyId;
        public string accessKeySecret;
        public string bucketName;

        public string regionId; // eg.cn-beijing
        public string cdnPath; // eg.update-g03.huanyz.com
    }
}