using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class BuildingViewer : UnitViewer
    {
        public BuildingUnit BuildingDataContext => DataContext as BuildingUnit;
        public GameObject next;
        public GameObject last;

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);

            next.SetActive(BuildingDataContext.IsNext);
            last.SetActive(!BuildingDataContext.IsNext);
        }
    }
}
