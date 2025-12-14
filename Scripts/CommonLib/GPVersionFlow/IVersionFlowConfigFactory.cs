namespace GPCommon
{
    public interface IVersionFlowConfigFactory
    {
        IVersionFlowConfig Create(string name);
        IVersionFlowConfig CurrentFlowConfigForEditor();
        string CurrentVersionCode();
        string CurrentPkgDownloadUrl();
        string CurrentChannelTag();
    }
}