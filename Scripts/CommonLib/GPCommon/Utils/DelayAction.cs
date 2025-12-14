using UnityEngine;

namespace GPCommon
{
    public class DelayAction : MonoBehaviour
    {
        public enum DelayActionEnum
        {
            Hide,
            Destroy,
        }

        public float Time;
        public DelayActionEnum ActionEnum;

        public float CurrentTime;

        void OnEnable()
        {
            CurrentTime = 0;
        }

        private void Update()
        {
            CurrentTime += UnityEngine.Time.deltaTime;

            if (CurrentTime > Time && !this.IsDestroyed())
            {
                if (ActionEnum == DelayActionEnum.Hide)
                {
                    gameObject.SetActive(false);
                }
                else if (ActionEnum == DelayActionEnum.Destroy)
                {
                    Destroy(gameObject);
                }
            }
        }

        public void Reset()
        {
            gameObject.SetActive(false);
            gameObject.SetActive(true);
        }
    }
}