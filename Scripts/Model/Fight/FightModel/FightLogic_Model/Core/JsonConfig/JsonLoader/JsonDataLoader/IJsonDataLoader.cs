public interface IJsonDataLoader
{
    void LoadJsonDataBundle();
    void UnloadJsonDataBundle();
    string[] GetConfigFileNames();
    string GetJsonContent(string jsonName);
}
