using Excel;
using ExcelModelBase;
using FightLogic_Hotfix.Scripts.Core.Singleton;
using FightLogic_Hotfix.Scripts.Skill;
using GameClass;
using LitJson;

namespace FightLogic_Hotfix.Scripts.Core.Config
{
    public partial class LogicConfigManager : Singleton<LogicConfigManager>
    {
        public ExcelLoader ExcelLoader => _excelLoader;
        public JsonLoader JsonLoader => _jsonLoader;

        private ExcelLoader _excelLoader;
        private JsonLoader _jsonLoader;
        public LogicConfigManager()
        {
            _excelLoader = new ExcelLoader();
            _jsonLoader = new JsonLoader();
        }

        public MultiKeyDictionary<T> GetExcelData<T>() where T : ConfigBase
        {
            return _excelLoader.GetExcelData<T>();
        }

        public void Clear()
        {
            _excelLoader.Clear();
            _jsonLoader.Clear();
            PetConfigUtil.Clear();
            instance = null;
        }

        private GameConfig _gameConfig;
        public GameConfig GameConfig
        {
            get
            {
                if (_gameConfig == null)
                {
                    _gameConfig = GetExcelData<GameConfig>()["id"][1];
                }
                return _gameConfig;
            }
        }

        private FightFormulaFactor _fightFormulaFactor;
        public FightFormulaFactor FightFormulaFactor
        {
            get
            {
                if(_fightFormulaFactor == null)
                {
                    _fightFormulaFactor = GetExcelData<FightFormulaFactor>()["id"][1];
                }
                return _fightFormulaFactor;
            }
        }
        
        private MatchArenaConfig _matchArenaConfig;
        public MatchArenaConfig MatchArenaConfig
        {
            get
            {
                if(_matchArenaConfig == null)
                {
                    _matchArenaConfig = GetExcelData<MatchArenaConfig>()["id"][1];
                }
                return _matchArenaConfig;
            }
        }           
        
        private CrossArenaCfg _crossArenaCfg;
        public CrossArenaCfg CrossArenaCfg
        {
            get
            {
                if (_crossArenaCfg == null)
                {
                    _crossArenaCfg = GetExcelData<CrossArenaCfg>()["id"][1];
                }
                return _crossArenaCfg;
            }
        }
        
        public T GetJsonConfig<T>(int id, bool loadCache = true)
        {
            return _jsonLoader.GetConfig<T>(id, loadCache);
        }

        public T GetJsonConfig<T>()
        {
            return _jsonLoader.GetConfig<T>();
        }


        public JsonData GetJsonData(string typeName, int id)
        {
            return _jsonLoader.GetJsonData(typeName, id);
        }

        public void InitForEditor()
        {
            LogicConfigDataLoader.CONFIG_DATA_FOLDER_PATH = "Assets/Bundles/ConfigData";
            LogicJsonDataLoader.JSON_DATA_FOLDER_PATH = "Assets/Bundles/JsonData";
        }
    }
}
