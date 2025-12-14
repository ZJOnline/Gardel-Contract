using System;
using System.IO;
using ExcelModel;
using ExcelModelBase;

public class LogicConfigDataLoader : IConfigDataLoader
{
    public static string CONFIG_DATA_FOLDER_PATH = "";//配置文件夹路径
    private const string FILE_SUFFIX = ".json";//配置文件后缀

    public MultiKeyDictionary<object> CreateExcelObjectForHotfix(ExcelMetaData meta, Type type)
    {
        return meta.CreateExcelObject(
                       type,
                        () =>
                        {
                            return Activator.CreateInstance(type);
                        });
    }

    public string[] GetConfigFileNames()
    {
        DirectoryInfo dirInfo = new DirectoryInfo(CONFIG_DATA_FOLDER_PATH);
        FileInfo[] fileInfos = dirInfo.GetFiles("*" + FILE_SUFFIX, SearchOption.TopDirectoryOnly);
        int length = fileInfos.Length;
        if (length > 0)
        {
            string[] fileNames = new string[length];
            for (var i = 0; i < length; i++)
            {
                fileNames[i] = fileInfos[i].Name;
            }
        }
        return null;
    }

    public string GetExcelContent(string excelName)
    {
        string filePath = Path.Combine(CONFIG_DATA_FOLDER_PATH, excelName + FILE_SUFFIX);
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


    public void LoadConfigDataBundle()
    {
        //nothing to do
    }

    public void UnloadConfigDataBundle()
    {
        //nothing to do
    }
}