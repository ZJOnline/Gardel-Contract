using System.Collections.Generic;
namespace FightLogic_Model.Scripts.Core.Math
{
    public class DictList<TKey, TValue>
    {
        private Dictionary<TKey, TValue> _dict = new Dictionary<TKey, TValue>();
        private List<TValue> _valueList = new List<TValue>();
        private List<TKey> _keyList = new List<TKey>();

        public void Clear()
        {
            _dict.Clear();
            _valueList.Clear();
            _keyList.Clear();
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            return _dict.TryGetValue(key, out value);
        }

        public TValue GetValueByKey(TKey key)
        {
            if (_dict.TryGetValue(key, out TValue value))
            {
                return value;
            }
            return default;
        }

        public TValue GetValueByIndex(int index)
        {
            return _valueList[index];
        }

        public TKey GetKeyByIndex(int index)
        {
            return _keyList[index];
        }

      
        //没有添加，有覆盖
        public void SetValueByKey(TKey key, TValue value)
        {
            if (_dict.ContainsKey(key))
            {
                int index = _keyList.IndexOf(key);
                _valueList[index] = value;
                _dict[key] = value;
            }
            else
            {
                _dict.Add(key, value);
                _valueList.Add(value);
                _keyList.Add(key);
            }
        }

        public TValue this[TKey key]
        {
            get
            {
                return GetValueByKey(key);
            }
            set
            {
                SetValueByKey(key, value);
            }
        }


        //没有添加，有略过
        public void Add(TKey key, TValue value)
        {
            if (!_dict.ContainsKey(key))
            {
                _dict.Add(key, value);
                _valueList.Add(value);
                _keyList.Add(key);
            }
        }

        public void Remove(TKey key)
        {
            if (_dict.TryGetValue(key, out TValue value))
            {
                _dict.Remove(key);
                _valueList.Remove(value);
                _keyList.Remove(key);
            }
        }

        public bool ContainsKey(TKey key)
        {
            return _dict.ContainsKey(key);
        }

        public int Count => _valueList.Count;

        public List<TValue> ToList()
        {
            List<TValue> list = new List<TValue>(_valueList);
            return list;
        }
    }
}