namespace ETHotfix
{
    public class QMainRole : UIControllerBase
    {
        [UIFieldInit("SpineAnim")]
        public Spine.Unity.SkeletonGraphic SpineAnim;


        protected override async void OnAwake()
        {
            await Awaiters.NextFrame;
            PlayIdle();
        }

        public void PlayWalk()
        {
            SpineAnim.AnimationState.SetAnimation(0, "walk", true);
        }

        public void PlayIdle()
        {
            SpineAnim.AnimationState.SetAnimation(0, "idle", true);
        }

        public void SetDir(bool isForward)
        {
            SpineAnim.Skeleton.ScaleX = isForward ? 1 : -1;
        }
    }
}