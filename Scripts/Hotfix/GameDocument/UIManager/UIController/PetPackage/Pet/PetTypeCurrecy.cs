using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetTypeCurrecy : UIControllerBase
    {
        [UIFieldInit("All")]
        public CommToggle All;
        [UIFieldInit("Hell")]
        public CommToggle Hell;
        [UIFieldInit("Abyss")]
        public CommToggle Abyss;
        [UIFieldInit("Wild")]
        public CommToggle Wild;
        [UIFieldInit("Nature")]
        public CommToggle Nature;
        public Action<PetType> ChoesAction;

        public PetType CurrentSelectType
        {
            get
            {
                foreach (var toggle in Nature.ToggleItem.group.ActiveToggles())
                {
                    if (toggle == Nature.ToggleItem) return (PetType)Nature.parameter;
                    if (toggle == Wild.ToggleItem) return (PetType)Wild.parameter;
                    if (toggle == Abyss.ToggleItem) return (PetType)Abyss.parameter;
                    if (toggle == Hell.ToggleItem) return (PetType)Hell.parameter;
                    if (toggle == All.ToggleItem) return (PetType)All.parameter;

                }

                return default;
            }
        }

        protected override void OnAwake()
        {
            All.ChoesAction += OnChoes;
            Hell.ChoesAction += OnChoes;
            Abyss.ChoesAction += OnChoes;
            Wild.ChoesAction += OnChoes;
            Nature.ChoesAction += OnChoes;

            All.parameter = PetType.All;
            Hell.parameter = PetType.Hell;
            Abyss.parameter = PetType.Abyss;
            Nature.parameter = PetType.Nature;
            Wild.parameter = PetType.Wild;
        }

        private void OnChoes(object arg1, bool arg2)
        {
            if (!isTriggerEvent)
            {
                return;
            }
            if (arg2)
            {
                ChoesAction?.Invoke((PetType)arg1);
            }
        }
        bool isTriggerEvent = true;
        public void SetType(PetType petType, bool isTriggerEvent = true)
        {
            this.isTriggerEvent = isTriggerEvent;
            switch (petType)
            {
                case PetType.All:
                    All.ChoesIt();
                    Hell.NotChoesIt();
                    Abyss.NotChoesIt();
                    Wild.NotChoesIt();
                    Nature.NotChoesIt();
                    break;
                case PetType.Nature:
                    All.NotChoesIt();
                    Hell.NotChoesIt();
                    Abyss.NotChoesIt();
                    Wild.NotChoesIt();
                    Nature.ChoesIt();
                    break;
                case PetType.Wild:
                    All.NotChoesIt();
                    Hell.NotChoesIt();
                    Abyss.NotChoesIt();
                    Wild.ChoesIt();
                    Nature.NotChoesIt();
                    break;
                case PetType.Abyss:
                    All.NotChoesIt();
                    Hell.NotChoesIt();
                    Abyss.ChoesIt();
                    Wild.NotChoesIt();
                    Nature.NotChoesIt();
                    break;
                case PetType.Hell:
                    All.NotChoesIt();
                    Hell.ChoesIt();
                    Abyss.NotChoesIt();
                    Wild.NotChoesIt();
                    Nature.NotChoesIt();
                    break;
            }
            this.isTriggerEvent = true;
        }

    }
}