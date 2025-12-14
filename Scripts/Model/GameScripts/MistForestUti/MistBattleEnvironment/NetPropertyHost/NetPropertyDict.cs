using ETModel.Proto;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class NetPropertyDict : SerializableDictionary<MistUnitPropTypeEnum, long>
    {
        public NetPropertyDict(PropertyDict properties)
        {
            Parse(properties);
        }

        public NetPropertyDict() { }

        public void Parse(PropertyDict properties)
        {
            Clear();
            for (int i = 0; i < properties.Keys.Count; i++)
            {
                Add(properties.Keys[i], properties.Values[i]);
            }
        }

        //public void GetKeyValueByIndex(int index, out MistUnitPropTypeEnum key, out long value)
        //{
        //    key = m_keys[index];
        //    value = m_values[index];
        //}
    }

    [Serializable]
    public class SerializableDictionary<Key, Value> : IDictionary<Key, Value>, ISerializationCallbackReceiver
    {
        [SerializeField]
        private List<Key> m_keys = new List<Key>();
        [SerializeField]
        private List<Value> m_values = new List<Value>();


        private Dictionary<Key, Value> m_Dictionary = new Dictionary<Key, Value>();
        public Value this[Key key]
        {
            get
            {
                return m_Dictionary[key];
            }
            set
            {
                m_Dictionary[key] = value;
            }
        }

        public ICollection<Key> Keys { get { return m_Dictionary.Keys; } }

        public ICollection<Value> Values { get { return m_Dictionary.Values; } }

        public int Count => m_Dictionary.Count;

        public bool IsReadOnly { get { return false; } }


        /// <summary>
        /// 减少取值和判断
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>


        public void Add(Key key, Value value)
        {
            if (!m_Dictionary.ContainsKey(key))
            {
                m_Dictionary.Add(key, value);
            }
        }

        public void Add(KeyValuePair<Key, Value> item)
        {
            Key key = item.Key;
            Value value = item.Value;
            Add(key, value);
        }
        public void Clear()
        {
            m_keys.Clear();
            m_values.Clear();
            m_Dictionary.Clear();
        }

        public bool Contains(KeyValuePair<Key, Value> item)
        {
            return m_Dictionary.Contains(item);
        }

        public bool ContainsKey(Key key)
        {
            return m_Dictionary.ContainsKey(key);
        }

        public void CopyTo(KeyValuePair<Key, Value>[] array, int arrayIndex)
        {
        }

        public IEnumerator<KeyValuePair<Key, Value>> GetEnumerator()
        {
            return m_Dictionary.GetEnumerator();
        }

        public bool Remove(Key key)
        {
            return m_Dictionary.Remove(key);
        }

        public bool Remove(KeyValuePair<Key, Value> item)
        {
            return false;
        }

        public bool TryGetValue(Key key, out Value value)
        {
            if (!this.ContainsKey(key))
            {
                value = default;
                return false;
            }
            else
            {
                value = this[key];
                return true;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return m_Dictionary.Keys.GetEnumerator();
        }

        public void OnBeforeSerialize()
        {
            m_keys.Clear();
            m_values.Clear();
            foreach (var item in m_Dictionary)
            {
                m_keys.Add(item.Key);
                m_values.Add(item.Value);
            }
        }

        public void OnAfterDeserialize()
        {
            m_Dictionary.Clear();
            int min = Mathf.Min(m_keys.Count, m_values.Count);
            for (int i = 0; i < min; i++)
            {
                if (!m_Dictionary.ContainsKey(m_keys[i]))
                {
                    m_Dictionary.Add(m_keys[i], m_values[i]);
                }
            }
        }
    }
}
