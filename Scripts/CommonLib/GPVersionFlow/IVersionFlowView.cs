using System.Threading.Tasks;

namespace GPCommon
{
    public interface IVersionFlowView
    {
        void SetTextInfo(string info);
        void SetProgress(float p);
        void SetTotalProgress(float p);
        Task<bool> OnShowDialog(string info, bool showCancel);
    }
}