using UnityEngine.UI;

namespace ETHotfix
{
    public class PetPitchOnItem : UIControllerBase
    {
        [UIFieldInit("pitchOn")]
        public PitchOnBgItem pitchOn;
        [UIFieldInit("pitchOnBg")]
        public PitchOnBgItem PitchOnBg;
    }
}