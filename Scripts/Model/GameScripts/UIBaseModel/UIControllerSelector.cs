using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    [RequireComponent(typeof(ReferenceCollector))]
    public class UIControllerSelector : MonoBehaviour
    {
        public static readonly Type INT_TYPE = typeof(int);
        public static readonly Type LONG_TYPE = typeof(long);
        public static readonly Type BOOL_TYPE = typeof(bool);
        public static readonly Type FLOAT_TYPE = typeof(float);
        public static readonly Type DOUBLE_TYPE = typeof(double);
        public static readonly Type STR_TYPE = typeof(string);
        public static readonly Type ENUM_TYPE = typeof(Enum);

        public string SelectBehandClass = string.Empty;

        public Action OnGameObjectEnable { get; set; }
        public Action OnGameObjectDisable { get; set; }

        public object UIObject { get; set; }

        [SerializeField]
        public List<UIConfigParameter> UIConfigParam = new List<UIConfigParameter>();

        private void OnEnable()
        {
            OnGameObjectEnable?.Invoke();
        }

        private void OnDisable()
        {
            OnGameObjectDisable?.Invoke();
        }
    }

    [Serializable]
    public class UIConfigParameter
    {
        [SerializeField]
        public string Name;
        [SerializeField]
        public string Value;

        public int IntValue
        {
            get
            {
                int res = default;
                int.TryParse(Value, out res);
                return res;
            }
        }
        public long LongValue
        {
            get
            {
                long res = default;
                long.TryParse(Value, out res);
                return res;
            }
        }
        public float FloatValue
        {
            get
            {
                float res = default;
                float.TryParse(Value, out res);
                return res;
            }
        }
        public double DoubleValue
        {
            get
            {
                double res = default;
                double.TryParse(Value, out res);
                return res;
            }
        }
        public string StrValue
        {
            get
            {
                return Value;
            }
        }

        public bool BoolValue
        {
            get
            {
                bool res = default;
                bool.TryParse(Value, out res);
                return res;
            }
        }
    }
}

