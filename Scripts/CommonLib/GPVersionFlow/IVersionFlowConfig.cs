namespace GPCommon
{
    public interface IVersionFlowConfig
    {
        string ConfigName { get; }
        string VersionFileName { get; }
        string PendingVersionFileName { get; }
        string TrialVersionFileName { get; }
        string VersionUrlPrefix { get; }
        string ResourceUrlPrefix { get; }
        VersionFlowUploaderType UploaderType { get; }
        string UploaderConfigFilePath { get; }
        string PackageUrlFileName { get; }
    }
}