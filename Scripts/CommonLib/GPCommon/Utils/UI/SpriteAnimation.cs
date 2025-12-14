using System.Linq;
using UnityEngine;
using System.Collections.Generic;

namespace GPCommon
{
    public class SpriteAnimation : MonoBehaviour
    {
        private int mCurFrame = 0;
        private float mDelta = 0;

        public float FPS = 5;
        public List<Sprite> SpriteFrames;
        public bool IsPlaying = false;
        public bool Foward = true;
        public bool AutoPlay = false;
        public bool Loop = false;

        public int RandomFrameOffset;
        public int FrameOffset;


        private float FrameTime;

        public int FrameCount
        {
            get { return SpriteFrames.Count; }
        }

        [ContextMenu("Sort")]
        public void Sort()
        {
            var st = SpriteFrames.OrderBy(s => s.name).ToList();
            SpriteFrames = st;
        }


        void Start()
        {
            FrameTime = 1 / FPS;

            if (RandomFrameOffset != 0)
                FrameOffset = Random.Range(0, RandomFrameOffset);

            if (AutoPlay)
            {
                Play();
            }
            else
            {
                IsPlaying = false;
            }
        }

        protected virtual void SetSprite(int idx)
        {
        }

        public void Play()
        {
            IsPlaying = true;
            Foward = true;
        }

        public void PlayReverse()
        {
            IsPlaying = true;
            Foward = false;
        }

        void Update()
        {
            if (!IsPlaying || 0 == FrameCount)
            {
                return;
            }

            mDelta += Time.deltaTime;
            if (mDelta > FrameTime)
            {
                mDelta = 0;
                if (Foward)
                {
                    mCurFrame++;
                }
                else
                {
                    mCurFrame--;
                }

                if (mCurFrame >= FrameCount)
                {
                    if (Loop)
                    {
                        mCurFrame = 0;
                    }
                    else
                    {
                        IsPlaying = false;
                        return;
                    }
                }
                else if (mCurFrame < 0)
                {
                    if (Loop)
                    {
                        mCurFrame = FrameCount - 1;
                    }
                    else
                    {
                        IsPlaying = false;
                        return;
                    }
                }

                SetSprite((mCurFrame + FrameOffset) % FrameCount);
            }
        }

        public void Pause()
        {
            IsPlaying = false;
        }

        public void Resume()
        {
            if (!IsPlaying)
            {
                IsPlaying = true;
            }
        }

        public void Stop()
        {
            mCurFrame = 0;
            SetSprite(mCurFrame);
            IsPlaying = false;
        }

        public void Rewind()
        {
            mCurFrame = 0;
            SetSprite(mCurFrame);
            Play();
        }
    }
}