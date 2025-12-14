using Excel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace ETHotfix
{
    public class SelectOnePetViewItem : UIControllerBase
    {
        [UIFieldInit("ResIcon")]
        public Image image;
        [UIFieldInit("petType")]
        public Image petType;
        [UIFieldInit("Tag1")]
        public List<Image> TagList;
        [UIFieldInit("Name")]
        public Text Name;

        public void SetPet(PetBaseProperties PetConfig,string color)
        {
            if (PetConfig!=null)
            {
                petType.SetNotCornerPetType(PetConfig.pettype);
                image.SetSprite(PetConfig.threetooneres,true);
                Name.text = GameDocument.Instance.StrLib[PetConfig.petname].SetColor(color.ToColor()); ;
                for (int i = 0; i < TagList.Count; i++)
                {
                    TagList[i].gameObject.SetActive(i < PetConfig.pettag.Count);
                    if (PetConfig.pettag.Count > i)
                    {
                        TagList[i].SetPetTag(PetConfig.pettag[i]);
                    }
                }
            }
        }
    }

}

