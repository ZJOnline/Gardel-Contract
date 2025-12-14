using ETModel;

namespace GameClass
{
    public class CaveViewer : MistCommonViewer
    {
        private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
        {
            EventManager.Dispatch(EventId.TouchCave, DataContext.UnitId);
        }
    }
}