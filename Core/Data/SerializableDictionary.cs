using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SerializableDictionary<TKey, TValue> {
        [SerializeReference]public List<TKey> keys = new List<TKey>();
        [SerializeReference]public List<TValue> values = new List<TValue>();

        public SerializableDictionary()
        {
                
        }
        public SerializableDictionary(Dictionary<TKey, TValue> dictionary)
        {
                Copy(dictionary);
        }

        public int Count()
        {
                return keys.Count;
        }
        public Dictionary<TKey, TValue> ToDictionary() {
                var dict = new Dictionary<TKey, TValue>();
                for (int i = 0; i < keys.Count; i++) 
                        dict[keys[i]] = values[i];
                return dict;
        }
        public void Add(TKey key, TValue value)
        {
                if (ContainsKey(key)) return;
                keys.Add(key);
                values.Add(value);
        }
        public void Remove(TKey key, TValue value)
        {
                if (!ContainsKey(key)) return;
                keys.Remove(key);
                values.Remove(value);
        }

        public bool ContainsKey(TKey key)
        {
                if (keys.Contains(key))
                {
                        return true;
                }

                return false;
        }
        public void Modify(TKey key, TValue value)
        {
                if (!ContainsKey(key)) return;
                var index = keys.IndexOf(key);
                values[index] = value;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
                if (!ContainsKey(key))
                {
                        value = default(TValue);
                        return false;
                }
                var index = keys.IndexOf(key);
                value = values[index];
                return true;
        }

        public void Copy(Dictionary<TKey, TValue> dict)
        {
                foreach (var pair in dict)
                {
                        Add(pair.Key, pair.Value);
                }
        }
}