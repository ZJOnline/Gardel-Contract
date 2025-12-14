using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    [Serializable]
    public class AnimSetData
    {
        public float time;
        public int AudioId;
        public override string ToString()
        {
            var res = Newtonsoft.Json.JsonConvert.SerializeObject(this);
            return res;
        }
    }
    public class MainLineAnim
    {
        public List<AnimSetData> AnimSetDataConfig { get; set; }
        public string Name { get; set; }
        public int BackgroudAudioId { get; set; }
        public MainLineAnim()
        {
            AnimSetDataConfig = new List<AnimSetData>();
        }

        public static MainLineAnim Parse(MainLineAnimConfig config)
        {
            MainLineAnim stepInstance = null;
            try
            {
                stepInstance = JsonMapper.ToObject<MainLineAnim>(config.AnimJsonStr);
                if (stepInstance == null)
                {
                    stepInstance = new MainLineAnim();
                }
            }
            catch (Exception ex)
            {
                Debug.Log(ex);
                stepInstance = new MainLineAnim();
            }

            return stepInstance;
        }

        public override string ToString()
        {
            var res = Newtonsoft.Json.JsonConvert.SerializeObject(this);
            return res;
        }
    }
}
