using UnityEngine;

namespace GameClass
{
    public static class ProjectStringConfig
    {
        #region 路径配置
        /// <summary> Excel配置放置路径 </summary>
        public static readonly string PATH_CONFIG_DATA = "Assets/Bundles/ConfigData/";
        /// <summary> Json配置放置路径 </summary>
        public static readonly string PATH_JSON_DATA = "Assets/Bundles/JsonData/";
        /// <summary> 字体路径 </summary>
        public static readonly string PATH_FONT = "Assets/Bundles/Font/";
        /// <summary> UI Prefab放置路径 </summary>
        public static readonly string PATH_UIVIEW_PREFAB = "Assets/Bundles/UIPrefabs/UIView/";
        /// <summary> UI Prefab脚本放置路径 </summary>
        public static readonly string PATH_UIVIEW_SCRPIT = "Assets/Scripts/Hotfix/GameDocument/UIManager/UIViewModels/";
        /// <summary> UI Prefab脚本自动生成引用代码文件放置路径 </summary>
        public static readonly string PATH_UIVIEW_GENERATECODE = "Assets/Scripts/HotFix/GameDocument/UIManager/Gen/";
        /// <summary> UI 控件Prefab放置路径 </summary>
        public static readonly string PATH_UICONTROLLER_PREFAB = "Assets/Bundles/UIPrefabs/UIControllerTemplate/";
        /// <summary> UI 控件脚本放置路径 </summary>
        public static readonly string PATH_UICONTROLLER_SCRPIT = "Assets/Scripts/Hotfix/GameDocument/UIManager/UIController/";
        /// <summary> UI 图集文件放置路径 </summary>
        public static readonly string PATH_UISPRITEATLAS = "Assets/Bundles/SpriteAtlas/UISpriteAtlas/";
        /// <summary> UI 图片资源文件放置路径 </summary>
        public static readonly string PATH_UISPRITE_RES = "Assets/Res/UISprite/";
        /// <summary> 迷雾森林贴图存放路径 </summary>
        public static readonly string PATH_MIST_MAP_TEXTURE = "Assets/Res/MistForestMap/MistForestTexture/";
        /// <summary> 迷雾森林Tile贴图存放路径 </summary>
        public static readonly string PATH_MIST_TILE_TEXTURE = "Assets/Res/MistForestMap/MistTileTexture/";
        /// <summary> 迷雾森林材质图集存放路径 </summary>
        public static readonly string PATH_MIST_MAP_ATLAS = "Assets/Bundles/SpriteAtlas/MistForestAtlas/";
        /// <summary> 迷雾森林地图Prefab路径 </summary>
        public static readonly string PATH_MIST_PREFAB = "Assets/Bundles/MistForestMap/";
        /// <summary> Prefab路径 </summary>
        public static readonly string PATH_PREFAB = "Assets/Bundles/Prefab/";
        /// <summary> 特效预设路径 </summary>
        public static readonly string PATH_EFFECT_PREFAB = "Assets/Bundles/Prefab/Effect/";
        /// <summary> 宠物形象预设路径 </summary>
        public static readonly string PATH_MODEL_PREFAB = "Assets/Bundles/Prefab/Model/";
        /// <summary> 摄像机预设路径 </summary>
        public static readonly string PATH_CAMERA_PREFAB = "Assets/Bundles/Prefab/Camera/";
        /// <summary> 战斗地图预设路径 </summary>
        public static readonly string PATH_FIGHT_MAP_PREFAB = "Assets/Bundles/Prefab/FightMap/";
        /// <summary> 战斗地图预设路径 </summary>
        public static readonly string PATH_MISC_PREFAB = "Assets/Bundles/Prefab/Misc/";
        /// <summary> 战斗地图贴图路径 </summary>
        public static readonly string PATH_FIGHT_MAP_TEXTURE = "Assets/Res/FightMap/";
        /// <summary> 战斗地图贴图图集路径 </summary>
        public static readonly string PATH_FIGHT_MAP_ATLAS = "Assets/Bundles/SpriteAtlas/FightMapAtlas/";
        /// <summary> 常驻音效资源路径 </summary>
        public static readonly string PATH_AUDIO_RES = "Assets/Bundles/AudioAssets/CommonSFX/";
        /// <summary> 宠物语音资源路径 </summary>
        public static readonly string PATH_VOICE_RES = "Assets/Bundles/AudioAssets/Voice/";
        /// <summary> UI材质球放置路径 </summary>
        public static readonly string PATH_UIMATERIAL_RES = "Assets/Bundles/UIPrefabs/UIMaterials/";
        /// <summary> UI特效预制件存放路径 </summary>
        public static readonly string PATH_UIEFFECT_PREFAB = "Assets/Bundles/UIPrefabs/UIEffectPrefab/";
        /// <summary> UI模板预制件存放路径 </summary>
        public static readonly string PATH_UITEMPLATE_PREFAB = "Assets/Bundles/UIPrefabs/Template/";
        /// <summary> 新手引导配置预制件存放路径 </summary>
        public static readonly string PATH_NEWBEE_PREFAB = "Assets/Bundles/UIPrefabs/NewbeePrefab/";
        /// <summary> Shader文件存放路径 </summary>
        public static readonly string PATH_SHADER = "Assets/Bundles/Shader/Custom/";
        /// <summary> 迷雾森林特效预设文件存放路径 </summary>
        public static readonly string PATH_MIST_EFFECT_PREFAB = "Assets/Bundles/MistForestMap/MistEffect/";
        /// <summary> 红点树配置文件存放路径 </summary>
        public static readonly string PATH_REDNOTICE_TREE = "Assets/Bundles/UIPrefabs/RedNoticeTree/";
        /// <summary> 背景音乐存放路径 </summary>
        public static readonly string PATH_BGM_RES = "Assets/Bundles/AudioAssets/BGM/";
        /// <summary> 分组音效存放路径总目录 </summary>
        public static readonly string PATH_SFXGROUP_ROOT = "Assets/Bundles/AudioAssets/SFXGroup/";
        /// <summary> 特效公共贴图目录 </summary>
        public static readonly string PATH_COMMON_TEXTURE = "Assets/Bundles/CommonTexture/";
        /// <summary> 视屏目录 </summary>
        public static readonly string PATH_VIDEO_DATA = "Assets/Bundles/Video/";
        /// <summary> 战戈瓦片地图材质目录 </summary>
        public static readonly string PATH_THEWAR_TILETEXTURES = "Assets/Res/TheWarMaps/TileTexture/";
        /// <summary> 战戈瓦片地图材质图集目录 </summary>
        public static readonly string PATH_THEWAR_ATLAS = "Assets/Bundles/SpriteAtlas/TheWarAtlas/";
        /// <summary> 战戈瓦片地图预制件目录 </summary>
        public static readonly string PATH_THEWAR_TILE_PREFAB = "Assets/Bundles/TheWarMapTiles/";
        /// <summary> 战戈瓦片地图导出数据目录 </summary>
        public static readonly string PATH_THEWAR_MAPDATA = "Assets/Bundles/TheWarMapData/";
        /// <summary> 战戈MINI地图图片目录 </summary>
        public static readonly string PATH_THEWAR_MINIMAP_TEX = "Assets/Res/TheWarMaps/MinimapTexture/";
        /// <summary> 迷雾森林Spine预设存放路径 </summary>
        public static readonly string PATH_MIST_SPINE = "Assets/Bundles/MistForestMap/MistSpineModels/";
        /// <summary>Bundles目录下的迷雾森林格子目录</summary>
        public const string PATH_MIST_BUNDLES_MAPPALETTE = "Assets/Bundles/MistForestMap/MistMapPalette/";
        /// <summary>Bundles目录下的迷雾森林地图根目录</summary>
        public const string PATH_MIST_BUNDLES_MAPROOT = "Assets/Bundles/MistForestMap/MistTileMapPrefab";
        /// <summary>Res目录下的迷雾森林格子目录</summary>
        public const string PATH_MIST_RES_MAPPALETTE = "Assets/Res/MistForestMap/MistMapPalette/";
        /// <summary>Res目录下的迷雾森林地图预制目录</summary>
        public const string PATH_MIST_RES_MAPPREFAB = "Assets/Res/MistForestMap/MistTileMapPrefab";
        /// <summary> 特效贴图目录 </summary>
        public static readonly string PATH_EFFECT_TEXTURE = "Assets/Res/Effect/Textures/";
        #endregion

        #region AssetBundle前缀
        /// <summary> 战斗特效Bundle前缀 </summary>
        public static readonly string PRE_SUFFIX_EFFECT_BUNDLE = "effect_";
        /// <summary> 模型Bundle前缀 </summary>
        public static readonly string PRE_SUFFIX_MODEL_BUNDLE = "model_";
        /// <summary> 战斗地图预设Bundle前缀 </summary>
        public static readonly string PRE_SUFFIX_FIGHT_MAP_BUNDLE = "fightmap_";
        /// <summary> 摄像机Bundle前缀 </summary>
        public static readonly string PRE_SUFFIX_CAMERA_BUNDLE = "camera_";
        /// <summary> 杂项预设Bundle前缀 </summary>
        public static readonly string PRE_SUFFIX_MISC_BUNDLE = "misc_";
        /// <summary> 字体前缀 </summary>
        public static readonly string PRE_SUFFIX_FONT = "font_";
        /// <summary> 特效公共贴图资源前缀 </summary>
        public static readonly string PRE_SUFFIX_TEXTURE = "tex_";
        /// <summary> 宠物语音资源前缀 </summary>
        public static readonly string PRE_SUFFIX_VOICE = "voice_";
        /// <summary> 迷雾森林Spine资源Bundle后缀 </summary>
        public static readonly string PRE_SUFFIX_MIST_SPINE = "mistspine_";
        #endregion

        #region AssetBundle后缀
        /// <summary> UI Prefab Bundle后缀 </summary>
        public static readonly string SUFFIX_UIVIEW_BUNDLE = "_ui";
        /// <summary> UI 控件Bundle后缀 </summary>
        public static readonly string SUFFIX_UICONTROLLER_BUNDLE = "_uicontroller";
        /// <summary> UI图集Bundle后缀 </summary>
        public static readonly string SUFFIX_UISPRITEATLAS_BUNDLE = "_atlas";
        /// <summary> 战斗地图贴图Bundle后缀 </summary>
        public static readonly string SUFFIX_FIGHT_MAP_TEXTURE_BUNDLE = "_fightmaptexture";
        /// <summary> UI特效预制件Bundle资源后缀 </summary>
        public static readonly string SUFFIX_UIEFFECT = "_uieffect";
        /// <summary> UI模板预制件Bundle资源后缀 </summary>
        public static readonly string SUFFIX_UITEMPLATE = "_uitemplate";
        /// <summary> Bgm资源后缀 </summary>
        public static readonly string SUFFIX_BGM = "_bgm";
        /// <summary> 分组音效资源后缀 </summary>
        public static readonly string SUFFIX_SFXGROUP = "_sfxgroup";
        /// <summary> 战戈地图数据Bundle后缀 </summary>
        public static readonly string SUFFIX_THEWAR_MAPDATA = "_thewarmap";
        /// <summary> 战戈小地图Bundle后缀 </summary>
        public static readonly string SUFFIX_THEWAR_MINIMAP = "_thewarminimap";
        /// <summary> 迷雾森林地图资源Bundle后缀 </summary>
        public static readonly string SUFFIX_MIST_MAP = "_mistmap";
        #endregion

        #region AssetBundle配置
        /// <summary> 地图材质图集Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_MIST_MAPTEXTURE = "maptexture_atlas";
        /// <summary> 迷雾森林特效预设Bundle </summary>
        public static readonly string BUNDLE_NAME_MIST_EFFECT = "misteffect_bundle";
        /// <summary> UIList清单文件Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_UILIST = "uiinfolist_asset";
        /// <summary> 配置表Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_CONFIG = "configdata_bundle";
        /// <summary> Json配置表Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_JSON_CONFIG = "jsondata_bundle";
        /// <summary> 迷雾地图Prefab Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_MIST_MAP = "mist_map";
        /// <summary> 战斗摄像机Prefab Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_FIGHT_CAMERA = "camera_fightcamera";
        /// <summary> UI使用的材质球Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_UIMATERIAL = "uimaterial_bundle";
        /// <summary> 新手引导预制件Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_NEWBEE_PREFAB = "newbeeprefab_bundle";
        /// <summary> 场景文件Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_SCENES = "scene_unity3d";
        /// <summary> Shader文件Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_SHADER = "shaders_bundle";
        /// <summary> 红点树配置文件Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_REDNOTICE_TREE = "rednoticetree_bundle";
        /// <summary> CommonSFX Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_COMMONSFX = "commonsfx_audio";
        /// <summary> 视屏资源Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_VIDEO = "videodata_video";
        /// <summary> 战戈瓦片地图Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_THEWAR_ATLAS = "thewartiletex_atlas";
        /// <summary> 战戈瓦片地图预制件Bundle名称 </summary>
        public static readonly string BUNDLE_NAME_THEWAR_PREFAB = "thewarprefab_bundle";
        /// <summary> 图片下载器预制件Bundle名称 </summary>
        public static readonly string SPRITE_DOWNLOAD_FLOWER = "spritedownloadflower_uitemplate";
        /// <summary> 远征地块特效Bundle名称 </summary>
        public static readonly string CELLEFFECT_BUNDLENAME = "misc_cellselecteffect";
        #endregion

        /// <summary> 多语言配置表资源名称 </summary>
        public static readonly string ASSET_NAME_STRING_CONFIG = "StringRes";
        /// <summary> 迷雾森林图集文件名称 </summary>
        public static readonly string MIST_TEXTURE_ATLAS_NAME = "MapTextureAtlas";
        /// <summary> UIList清单文件名称 </summary>
        public static readonly string UILIST_NAME = "uiinfolist.asset";
        /// <summary> 红点树配置文件名称 </summary>
        public static readonly string NAME_REDNOTICE_CONFIG = "RedNoticeConfig.asset";

    }
}
