using System.Collections;
using System.Collections.Generic;
using GPCommon;
using UnityEngine;

namespace GPCommon
{
    public class ListViewArrow : MonoBehaviour
    {
        public bool IsDown;
        public GameObject Symbol;
        public ListView ListView;

        // Update is called once per frame
        void Update()
        {
            if (IsDown)
            {
                Symbol.SetActive(!ListView.IsAtLastIndex);
            }
            else
            {
                Symbol.SetActive(!ListView.IsAtFirstIndex);
            }
        }
    }
}