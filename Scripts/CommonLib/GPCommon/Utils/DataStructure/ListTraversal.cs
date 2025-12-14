using System;
using System.Collections.Generic;

namespace GPCommon
{
    public class ListTraversal<T>
    {
        private int _index;
        private readonly List<T> _list;

        public T Next
        {
            get
            {
                if (_list == null || _list.Count == 0)
                    return default(T);

                var item = _list[_index];

                if (_index == _list.Count - 1)
                    _index = 0;
                else
                    _index++;

                return item;
            }
        }

        public ListTraversal(List<T> list)
        {
            _list = list;
        }
    }
}