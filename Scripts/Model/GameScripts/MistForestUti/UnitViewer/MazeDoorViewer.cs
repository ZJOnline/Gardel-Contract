using ETModel.Proto;
using UnityEngine;

namespace GameClass
{
    public class MazeDoorViewer : UnitViewer
    {
        public GameObject ObstacleRoot;
        public Animator Animator;
        public SpriteRenderer RaceFlag;

        private MazeDoorUnit _doorUnit;

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);
            _doorUnit = DataContext as MazeDoorUnit;
            DataContext.OnPropertyChangedEvent += OnPropertyChange;

            InitRace();
            InitState();
        }

        protected override void OnDispose()
        {
            DataContext.OnPropertyChangedEvent -= OnPropertyChange;
            base.OnDispose();
        }

        private void OnPropertyChange(MistUnitPropTypeEnum prop, long newValue, long oldValue)
        {
            if (prop == MistUnitPropTypeEnum.MuptMazeDoorOpenState)
            {
                OnStateChange();
            }
        }

        private void InitRace()
        {
            MistBattleEnvironment.SetSpriteRender(RaceFlag, GetRaceIconName(_doorUnit.MazeDoorRace));
        }

        private void InitState()
        {
            if (_doorUnit.MazeDoorOpenState)
            {
                ObstacleRoot.SetActive(false);
                Animator.gameObject.SetActive(false);
            }
            else
            {
                ObstacleRoot.SetActive(true);
                Animator.gameObject.SetActive(true);
                Animator.Play("mist_zudang_002");
            }
            _doorUnit.IsHide = _doorUnit.MazeDoorOpenState;
        }

        private async void OnStateChange()
        {
            if (_doorUnit.MazeDoorOpenState)
            {
                ObstacleRoot.SetActive(false);
                Animator.Play("mist_zudang_003");
                await 2f;
                _doorUnit.IsHide = true;
            }
            else
            {
                ObstacleRoot.SetActive(true);
                Animator.gameObject.SetActive(true);
                Animator.Play("mist_zudang_001");
                _doorUnit.IsHide = false;
            }
        }

        private string GetRaceIconName(int race)
        {
            switch (race)
            {
                case 1:
                    return "common_icon_zhiye_ziran3";
                case 2:
                    return "common_icon_zhiye_manhuang3";
                case 3:
                    return "common_icon_zhiye_shenyuan3";
                default:
                    return "common_icon_zhiye_diyu3";
            }
        }
    }
}