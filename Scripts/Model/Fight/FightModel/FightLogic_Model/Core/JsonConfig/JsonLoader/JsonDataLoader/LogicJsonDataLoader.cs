using System;
using System.IO;

public class LogicJsonDataLoader : IJsonDataLoader
{
    public static string JSON_DATA_FOLDER_PATH = "";//配置文件夹路径
    private const string FILE_SUFFIX = ".json";//配置文件后缀

    public string[] GetConfigFileNames()
    {
        DirectoryInfo dirInfo = new DirectoryInfo(JSON_DATA_FOLDER_PATH);
        FileInfo[] fileInfos = dirInfo.GetFiles("*" + FILE_SUFFIX, SearchOption.AllDirectories);
        int length = fileInfos.Length;
        if (length > 0)
        {
            string[] fileNames = new string[length];
            for (var i = 0; i < length; i++)
            {
                fileNames[i] = fileInfos[i].Name;
            }
            return fileNames;
        }
        return null;
    }

    public string GetJsonContent(string jsonName)
    {
        string folderName = jsonName.Split('_')[0];
        string filePath = $"{JSON_DATA_FOLDER_PATH}/{folderName}/{jsonName}{FILE_SUFFIX}";
        try
        {
            if (File.Exists(filePath))
            {
                return File.ReadAllText(filePath);
            }
        }
        catch
        {

        }
        return null;
    }

    public void LoadJsonDataBundle()
    {
        //nothing to do
    }

    public void UnloadJsonDataBundle()
    {
        //nothing to do
    }
}
