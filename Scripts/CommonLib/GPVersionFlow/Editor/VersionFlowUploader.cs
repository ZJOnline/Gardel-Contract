using System;
using System.Collections.Generic;
using System.IO;
using Aliyun.Acs.Cdn.Model.V20141111;
using Aliyun.Acs.Core;
using Aliyun.Acs.Core.Profile;
using Aliyun.OSS;
using Newtonsoft.Json;
using Renci.SshNet;
using UnityEditor;
using UnityEngine;

namespace GPCommon
{
    public static class VersionFlowUploader
    {
        public static bool Upload(IVersionFlowConfig conf, string localPath, bool showDialog = false, string directName = null)
        {
            var contentStr = File.ReadAllText(conf.UploaderConfigFilePath);

            var isSuccess = false;
            if (conf.UploaderType == VersionFlowUploaderType.SFtp)
            {
                var t = JsonConvert.DeserializeObject<SFtploaderConfig>(contentStr);
                isSuccess = SFtpUpload(t, localPath, conf.ConfigName, VersionFlow.PlatformKeyword, directName);
            }
            else if (conf.UploaderType == VersionFlowUploaderType.TencentCos)
            {
                var t = JsonConvert.DeserializeObject<TencentCosUploaderConfig>(contentStr);
                isSuccess = TencentCosUpload(t, localPath, conf.ConfigName, VersionFlow.PlatformKeyword, directName);
            }
            else if (conf.UploaderType == VersionFlowUploaderType.AliCdn)
            {
                var t = JsonConvert.DeserializeObject<AliCdnUploaderConfig>(contentStr);
                isSuccess = AliCdnCosUpload(t, localPath, conf.ConfigName, VersionFlow.PlatformKeyword, directName);
            }
            else
            {
                throw new NotSupportedException(conf.UploaderType.ToString());
            }

            var msg = isSuccess ? "上传成功!" : "上传失败";
            Debug.Log(msg);

            if (!Application.isBatchMode && showDialog)
                EditorHelper.SimpleTipsDialog("UploadPackage", msg);

            return isSuccess;
        }


        private static bool TencentCosUpload(TencentCosUploaderConfig conf, string localPath, string configName,
            string platform, string directName = null)
        {
            if (!EditorHelper.ProcessCmdCommand("coscmd",
                $"config -a {conf.secret_id} -s {conf.secret_key} -b {conf.bucket} -r {conf.region}"))
            {
                return false;
            }

            var t = $"/{conf.path}/{configName}/{platform}";
            if (!directName.IsNullOrAllSpace()) t += $"/{directName}";

            string a;
            if (Directory.Exists(localPath))
            {
                var d = new DirectoryInfo(localPath);
                a = $"upload -r {localPath} {t}/{d.Name}";
            }
            else
            {
                a = $"upload {localPath} {t}/{Path.GetFileName(localPath)}";
            }

            var isSuccess = EditorHelper.ProcessCmdCommand("coscmd", a);

            return isSuccess;
        }

        private static bool SFtpUpload(SFtploaderConfig conf, string localPath, string configName,
            string platform, string directName = null)
        {
            try
            {
                var targetPath = $"{conf.path}/{configName}";
                if (!directName.IsNullOrAllSpace()) targetPath += $"/{directName}";


                using (var client = new SftpClient(conf.host, conf.port, conf.user, conf.pass))
                {
                    EditorHelper.SimpleTipsProgressBar("SftpClient Connect");

                    client.Connect();

                    if (!client.Exists(targetPath))
                    {
                        EditorHelper.SimpleTipsProgressBar("Create " + targetPath);
                        client.CreateDirectory(targetPath);
                    }

                    targetPath += $"/{platform}";

                    if (!client.Exists(targetPath))
                    {
                        EditorHelper.SimpleTipsProgressBar("Create " + targetPath);
                        client.CreateDirectory(targetPath);
                    }
                }

                using (var client = new ScpClient(conf.host, conf.port, conf.user, conf.pass))
                {
                    EditorHelper.SimpleTipsProgressBar("ScpClient Connect");

                    client.Connect();
                    if (Directory.Exists(localPath))
                    {
                        var directory = new DirectoryInfo(localPath);
                        var t = targetPath + $"/{directory.Name}";
                        EditorHelper.SimpleTipsProgressBar($"Uploading form {localPath} to {t}");
                        client.Upload(directory, t);
                    }
                    else
                    {
                        var file = new FileInfo(localPath);
                        var t = targetPath + $"/{file.Name}";
                        EditorHelper.SimpleTipsProgressBar($"Uploading form {localPath} to {t}");
                        client.Upload(file, t);
                    }
                }

                EditorUtility.ClearProgressBar();
                return true;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                EditorUtility.ClearProgressBar();
                return false;
            }
        }

        #region AliCdn

        private class AliCdnTask
        {
            public string ObjectPath;
            public string LocalPath;
        }

        private static bool AliCdnCosUpload(AliCdnUploaderConfig conf, string localPath, string configName,
            string platform, string directName = null)
        {
            var baseKey = $"{configName}/{platform}";
            if (!directName.IsNullOrAllSpace()) baseKey += $"/{directName}";

            var tasks = new List<AliCdnTask>();
            Action onSuccess = null;

            if (Directory.Exists(localPath))
            {
                var directoryPath = $"{baseKey}/{Path.GetFileName(localPath)}";

                foreach (var file in Directory.GetFiles(localPath, "*", SearchOption.AllDirectories))
                {
                    var fileKey = file.GetRelativePath(localPath).Replace("\\", "/");
                    var objectName = $"{directoryPath}/{fileKey}";
                    tasks.Add(new AliCdnTask { ObjectPath = objectName, LocalPath = file });
                }

                onSuccess = () =>
                {
                    EditorHelper.SimpleTipsProgressBar("AliCdnCosRefreshDirectory", directoryPath);
                    AliCdnEditor.Refresh($"{conf.cdnPath}/{directoryPath}/", true); // 文件夹注意加上 /
                };
            }
            else if (File.Exists(localPath))
            {
                var objectPath = $"{baseKey}/{Path.GetFileName(localPath)}";

                tasks.Add(new AliCdnTask
                { ObjectPath = objectPath, LocalPath = localPath });

                onSuccess = () =>
                {
                    EditorHelper.SimpleTipsProgressBar("AliCdnCosRefreshFile", objectPath);
                    AliCdnEditor.Refresh($"{conf.cdnPath}/{objectPath}");
                };
            }
            else
            {
                throw new Exception(localPath + " not found");
            }

            return ExecuteAliCdnCosUpload(conf, tasks, onSuccess);
        }

        private static bool ExecuteAliCdnCosUpload(AliCdnUploaderConfig conf, List<AliCdnTask> tasks,
            Action onSuccess = null)
        {
            var client = new OssClient(conf.endPoint, conf.accessKeyId, conf.accessKeySecret);

            for (var i = 0; i < tasks.Count; i++)
            {
                var t = tasks[i];

                EditorUtility.DisplayProgressBar("AliCdnCosUpload", t.ObjectPath, tasks.PercentByIndex(i));

                try
                {
                    var result = client.PutObject(conf.bucketName, t.ObjectPath, t.LocalPath);
                    Debug.Log($"{t.ObjectPath} Put object succeeded, ETag: {result.ETag}");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"{t.ObjectPath} Put object failed, {ex.Message}");
                    EditorUtility.ClearProgressBar();
                    return false;
                }
            }

            onSuccess?.Invoke();

            EditorUtility.ClearProgressBar();

            return true;
        }

        #endregion
    }
}