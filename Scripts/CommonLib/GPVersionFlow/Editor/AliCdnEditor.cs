using System;
using System.IO;
using Aliyun.Acs.Cdn.Model.V20141111;
using Aliyun.Acs.Core;
using Aliyun.Acs.Core.Profile;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace GPCommon
{
    public static class AliCdnEditor
    {
        [MenuItem("VersionFlow/AliCdn/DescribeRefreshQuota(预热次数查询)")]
        public static void DescribeRefreshQuota()
        {
            var client = CreateAcsClient();
            var request = new DescribeRefreshQuotaRequest();
            var response = client.Item2.GetAcsResponse(request);

            EditorHelper.SimpleTipsDialog(new PropertyStr("请求ID", response.RequestId)
                .And("当天url刷新数量上限", response.UrlQuota)
                .And("当天路径刷新数量上限", response.DirQuota).And("当天剩余url刷新数量", response.UrlRemain)
                .And("当天剩余目录刷新数量", response.DirRemain)
                .And("当天预热数量上限", response.PreloadQuota).And("当天剩余预热数量", response.PreloadRemain).ToString());
        }

        [MenuItem("VersionFlow/AliCdn/DescribeRefreshTasks(Refresh进度查询)")]
        public static void DescribeRefreshTasks()
        {
            var client = CreateAcsClient();
            var request = new DescribeRefreshTasksRequest();
            var response = client.Item2.GetAcsResponse(request);

            Debug.Log("--------DescribeRefreshTasks-----".Colored("yellow"));
            response.Tasks.ForEach(x =>
            {
                Debug.Log($"{x.TaskId} {x.ObjectPath.Colored()} {x.Status.Colored()} {x.Process} {x.CreationTime} {x.Description}");
            });
        }

        /// <summary>
        /// https://help.aliyun.com/document_detail/91164.html?spm=a2c4g.11186623.6.716.12566eb42NlMfy
        /// 当isDirectory时，ObjectPath结尾需加符号/。
        /// </summary>
        public static string Refresh(string objectPath, bool isDirectory = false)
        {
            var client = CreateAcsClient();

            try
            {
                var objType = isDirectory ? "Directory" : "File";
                var request = new RefreshObjectCachesRequest {ObjectPath = objectPath, ObjectType = objType};
                var response = client.Item2.GetAcsResponse(request);

                Debug.Log($"Refresh {objectPath.Colored()} success, task id: {response.RefreshTaskId.Colored()}");
                return response.RefreshTaskId;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            return null;
        }

        private static Tuple<AliCdnUploaderConfig, DefaultAcsClient> CreateAcsClient()
        {
            var flowConf = VersionFlowEditor.GetCurrentFlowConfig();
            if (flowConf.UploaderType != VersionFlowUploaderType.AliCdn)
            {
                EditorHelper.SimpleTipsDialog(
                    "当前使用的不是AliCdn");
                throw new Exception("");
            }

            var contentStr = File.ReadAllText(flowConf.UploaderConfigFilePath);
            var conf = JsonConvert.DeserializeObject<AliCdnUploaderConfig>(contentStr);

            var acsClient =
                new DefaultAcsClient(DefaultProfile.GetProfile(conf.regionId, conf.accessKeyId, conf.accessKeySecret));

            return new Tuple<AliCdnUploaderConfig, DefaultAcsClient>(conf, acsClient);
        }
    }
}