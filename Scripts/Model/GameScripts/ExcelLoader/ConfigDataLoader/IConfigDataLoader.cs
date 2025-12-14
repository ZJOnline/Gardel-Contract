using ExcelModel;
using ExcelModelBase;
using System;

public interface IConfigDataLoader
{
    void LoadConfigDataBundle();
    void UnloadConfigDataBundle();
    string[] GetConfigFileNames();
    string GetExcelContent(string excelName);
    MultiKeyDictionary<object> CreateExcelObjectForHotfix(ExcelMetaData meta, Type type);
}
