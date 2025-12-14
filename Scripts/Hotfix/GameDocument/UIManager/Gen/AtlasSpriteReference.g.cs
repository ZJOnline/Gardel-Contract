
using System.Collections.Generic;

namespace ETHotfix
{
    public static partial class UISpriteLoader
    {
        static UISpriteLoader()
        {
            //这里标明每个Sprite属于哪一个图集
            s_atlasSprite = new Dictionary<string, string>();
              s_atlasSprite.Add("button_xhd", "Activity");
              s_atlasSprite.Add("button_xhd1", "Activity");
              s_atlasSprite.Add("common_di_huobi1", "Activity");
              s_atlasSprite.Add("common_di_jiesuo", "Activity");
              s_atlasSprite.Add("common_di_shijian", "Activity");
              s_atlasSprite.Add("common_di_weikaiqi", "Activity");
              s_atlasSprite.Add("common_icon_daojishi", "Activity");
              s_atlasSprite.Add("common_icon_jifen", "Activity");
              s_atlasSprite.Add("common_icon_suo", "Activity");
              s_atlasSprite.Add("common_jindu_kedu", "Activity");
              s_atlasSprite.Add("cwzh_daoju_libao1", "Activity");
              s_atlasSprite.Add("di_fanhui", "Activity");
              s_atlasSprite.Add("di_hdxz", "Activity");
              s_atlasSprite.Add("di_hdxz_glow", "Activity");
              s_atlasSprite.Add("di_huodong", "Activity");
              s_atlasSprite.Add("di_huodong1", "Activity");
              s_atlasSprite.Add("di_shijian", "Activity");
              s_atlasSprite.Add("di_shijian1", "Activity");
              s_atlasSprite.Add("hddl_di", "Activity");
              s_atlasSprite.Add("hddl_di1", "Activity");
              s_atlasSprite.Add("hddl_mz_bqdj_CN", "Activity");
              s_atlasSprite.Add("hddl_mz_bqdj_EN", "Activity");
              s_atlasSprite.Add("hddl_yiduihuandi", "Activity");
              s_atlasSprite.Add("hd_bg2", "Activity");
              s_atlasSprite.Add("hd_bg3", "Activity");
              s_atlasSprite.Add("hd_bg4", "Activity");
              s_atlasSprite.Add("hd_di_banner", "Activity");
              s_atlasSprite.Add("hd_di_miaoshu", "Activity");
              s_atlasSprite.Add("hd_gailv", "Activity");
              s_atlasSprite.Add("hd_icon_vip", "Activity");
              s_atlasSprite.Add("hd_icon_xian", "Activity");
              s_atlasSprite.Add("hd_zhekou", "Activity");
              s_atlasSprite.Add("hd_zhuangsi", "Activity");
              s_atlasSprite.Add("hd_zhuangsi2", "Activity");
              s_atlasSprite.Add("lb_di", "Activity");
              s_atlasSprite.Add("lb_jb", "Activity");
              s_atlasSprite.Add("ljcz_di", "Activity");
              s_atlasSprite.Add("mz_flzx_CN", "Activity");
              s_atlasSprite.Add("mz_flzx_EN", "Activity");
              s_atlasSprite.Add("mz_hdzx_CN", "Activity");
              s_atlasSprite.Add("mz_hdzx_EN", "Activity");
              s_atlasSprite.Add("uieffect_anniukuang_001", "Activity");
              s_atlasSprite.Add("ui_jtrq_glow_001", "Activity");
              s_atlasSprite.Add("xszk_cishudi", "Activity");
              s_atlasSprite.Add("mrqd_mz_mrqd_CN", "ActivityCumuSignIn");
              s_atlasSprite.Add("mrqd_mz_mrqd_EN", "ActivityCumuSignIn");
              s_atlasSprite.Add("mrqd_mz_xcy_CN", "ActivityCumuSignIn");
              s_atlasSprite.Add("mrqd_mz_xcy_EN", "ActivityCumuSignIn");
              s_atlasSprite.Add("qiandao_iconbg", "ActivityCumuSignIn");
              s_atlasSprite.Add("qiandao_icon_rili", "ActivityCumuSignIn");
              s_atlasSprite.Add("qiandao_juesebg", "ActivityCumuSignIn");
              s_atlasSprite.Add("qiandao_juesebg1", "ActivityCumuSignIn");
              s_atlasSprite.Add("qiandao_juesebg_glow_00000", "ActivityCumuSignIn");
              s_atlasSprite.Add("qrmb_di", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_di_lb", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_di_xian", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_icon_hyd", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_icon_suo", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_jdt1", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_jdt2", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_jdt3", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_jdt4", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_juese_touxiang", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_mw_CN", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_mw_EN", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_mw_ZN", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_xcy_CN", "ActivityNoviceCreditView");
              s_atlasSprite.Add("qrmb_xcy_EN", "ActivityNoviceCreditView");
              s_atlasSprite.Add("hd_bg", "Activity_NA");
              s_atlasSprite.Add("hd_bg1", "Activity_NA");
              s_atlasSprite.Add("hd_biaotitiao", "Activity_NA");
              s_atlasSprite.Add("qrmb_button1", "Activity_NA");
              s_atlasSprite.Add("qrmb_button2", "Activity_NA");
              s_atlasSprite.Add("qrqd_di", "Activity_NA");
              s_atlasSprite.Add("qrqd_di1", "Activity_NA");
              s_atlasSprite.Add("kgg_button_big", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_di", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_gk_CN", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_gk_EN", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_guanggao", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_hudie1", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_hudie2", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_liwudi", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_mfhd_CN", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_mfhd_EN", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_mianfei_CN", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_mianfei_EN", "AdBonusBannerView");
              s_atlasSprite.Add("kgg_zhuangshi", "AdBonusBannerView");
              s_atlasSprite.Add("kkg_kanguanggaodeliwu_CN", "AdBonusBannerView");
              s_atlasSprite.Add("kkg_kanguanggaodeliwu_EN", "AdBonusBannerView");
              s_atlasSprite.Add("hd_mz_yzdqq_CN", "AlienRequest");
              s_atlasSprite.Add("hd_mz_yzdqq_EN", "AlienRequest");
              s_atlasSprite.Add("yzdqq_di_fazhen", "AlienRequest");
              s_atlasSprite.Add("yzdqq_icon_gantanhao", "AlienRequest");
              s_atlasSprite.Add("hd_di_yzdqq", "AlienRequest_NA");
              s_atlasSprite.Add("ezq_ygpai_001", "AncientCall");
              s_atlasSprite.Add("jitan_frame_info", "AncientCall");
              s_atlasSprite.Add("jitan_icon_diyu", "AncientCall");
              s_atlasSprite.Add("jitan_icon_manhuang", "AncientCall");
              s_atlasSprite.Add("jitan_icon_shenyuan", "AncientCall");
              s_atlasSprite.Add("jitan_icon_tujian", "AncientCall");
              s_atlasSprite.Add("jitan_icon_ziding", "AncientCall");
              s_atlasSprite.Add("jitan_icon_ziran", "AncientCall");
              s_atlasSprite.Add("shenmiao_icon_jitan01", "AncientCall");
              s_atlasSprite.Add("shenmiao_icon_jitan02", "AncientCall");
              s_atlasSprite.Add("shenmiao_icon_shenmiao01", "AncientCall");
              s_atlasSprite.Add("shenmiao_icon_shenmiao02", "AncientCall");
              s_atlasSprite.Add("shenmiao_yeqian_di", "AncientCall");
              s_atlasSprite.Add("ygzh_gailv_fg", "AncientCall");
              s_atlasSprite.Add("ygzh_icon_zhuanhua", "AncientCall");
              s_atlasSprite.Add("ygzh_jitankapai_diyu", "AncientCall");
              s_atlasSprite.Add("ygzh_jitankapai_manhuang", "AncientCall");
              s_atlasSprite.Add("ygzh_jitankapai_mz_diyu_CN", "AncientCall");
              s_atlasSprite.Add("ygzh_jitankapai_mz_manhuang_CN", "AncientCall");
              s_atlasSprite.Add("ygzh_jitankapai_mz_shenyuan_CN", "AncientCall");
              s_atlasSprite.Add("ygzh_jitankapai_mz_ziran_CN", "AncientCall");
              s_atlasSprite.Add("ygzh_jitankapai_shenyuan", "AncientCall");
              s_atlasSprite.Add("ygzh_jitankapai_xuanzhong", "AncientCall");
              s_atlasSprite.Add("ygzh_jitankapai_ziran", "AncientCall");
              s_atlasSprite.Add("ygzh_jitan_bg", "AncientCall_NA");
              s_atlasSprite.Add("shenmiao_adron_dizuo", "AncientTemple");
              s_atlasSprite.Add("shenmiao_btn_fuzhu", "AncientTemple");
              s_atlasSprite.Add("shenmiao_btn_jiantou", "AncientTemple");
              s_atlasSprite.Add("shenmiao_btn_shuchu", "AncientTemple");
              s_atlasSprite.Add("shenmiao_btn_xuanzhong", "AncientTemple");
              s_atlasSprite.Add("shenmiao_btn_zhanshen", "AncientTemple");
              s_atlasSprite.Add("shenmiao_frame_name_fuzhu", "AncientTemple");
              s_atlasSprite.Add("shenmiao_frame_name_shuchu", "AncientTemple");
              s_atlasSprite.Add("shenmiao_frame_name_zhanshen", "AncientTemple");
              s_atlasSprite.Add("shenmiao_frame_tishi", "AncientTemple");
              s_atlasSprite.Add("shenmiao_frame_tishiBG", "AncientTemple");
              s_atlasSprite.Add("shenmiao_jiantou", "AncientTemple");
              s_atlasSprite.Add("shenmiao_timebg", "AncientTemple");
              s_atlasSprite.Add("shenmiao_xuanze", "AncientTemple");
              s_atlasSprite.Add("shenmiao_bg", "AncientTemple_NA");
              s_atlasSprite.Add("taizi", "AncientTransfer");
              s_atlasSprite.Add("ygzh_diyu", "AncientTransfer");
              s_atlasSprite.Add("ygzh_di_cwdi", "AncientTransfer");
              s_atlasSprite.Add("ygzh_manhuang", "AncientTransfer");
              s_atlasSprite.Add("ygzh_quanbu", "AncientTransfer");
              s_atlasSprite.Add("ygzh_shaixuandi", "AncientTransfer");
              s_atlasSprite.Add("ygzh_shenyuan", "AncientTransfer");
              s_atlasSprite.Add("ygzh_ziran", "AncientTransfer");
              s_atlasSprite.Add("zhongjing", "AncientTransfer");
              s_atlasSprite.Add("jitan_yuanjing", "AncientTransfer_NA");
              s_atlasSprite.Add("tqxl_button_guanbi", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_di", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_di_dianshu", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_di_miaoshu", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_di_tanchu", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_icon_xian", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_liebiao", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_liebiao_xuanzhong", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_liebiao_zhezhao", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_mz1_CN", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_mz1_EN", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_mz_CN", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_mz_EN", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_yuanhua", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_yuanhua_glow1", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_yuanhua_glow2", "ApocalypseBlessingView");
              s_atlasSprite.Add("tqxl_yuanhua_hei", "ApocalypseBlessingView");
              s_atlasSprite.Add("common_bg_suo3", "Arena");
              s_atlasSprite.Add("common_icon_suo3", "Arena");
              s_atlasSprite.Add("common_icon_xinxi", "Arena");
              s_atlasSprite.Add("jingjichang_bg01", "Arena");
              s_atlasSprite.Add("jingjichang_bg02", "Arena");
              s_atlasSprite.Add("jingjichang_bg03", "Arena");
              s_atlasSprite.Add("jingjichang_biaoqian", "Arena");
              s_atlasSprite.Add("jingjichang_button_shen", "Arena");
              s_atlasSprite.Add("jingjichang_button_suo", "Arena");
              s_atlasSprite.Add("jingjichang_di_dengzhu_L1", "Arena");
              s_atlasSprite.Add("jingjichang_di_dengzhu_L2", "Arena");
              s_atlasSprite.Add("jingjichang_di_dengzhu_R1", "Arena");
              s_atlasSprite.Add("jingjichang_di_dengzhu_R2", "Arena");
              s_atlasSprite.Add("jingjichang_di_touxiangkuang", "Arena");
              s_atlasSprite.Add("jingjichang_di_zhednagwu_L1", "Arena");
              s_atlasSprite.Add("jingjichang_di_zhednagwu_L2", "Arena");
              s_atlasSprite.Add("jingjichang_di_zhednagwu_R1", "Arena");
              s_atlasSprite.Add("jingjichang_di_zhednagwu_R2", "Arena");
              s_atlasSprite.Add("jingjichang_gongxihuosheng_CN", "Arena");
              s_atlasSprite.Add("jingjichang_gongxihuosheng_EN", "Arena");
              s_atlasSprite.Add("jingjichang_jifendi", "Arena");
              s_atlasSprite.Add("jingjichang_jinji_CN", "Arena");
              s_atlasSprite.Add("jingjichang_jinji_EN", "Arena");
              s_atlasSprite.Add("jingjichang_jinshengchenggongdi", "Arena");
              s_atlasSprite.Add("jingjichang_jinshengchenggong_CN", "Arena");
              s_atlasSprite.Add("jingjichang_jinshengchenggong_EN", "Arena");
              s_atlasSprite.Add("jingjichang_kuang01", "Arena");
              s_atlasSprite.Add("jingjichang_kuang02", "Arena");
              s_atlasSprite.Add("jingjichang_kuang03", "Arena");
              s_atlasSprite.Add("jingjichang_mask", "Arena");
              s_atlasSprite.Add("jingjichang_miaoshudi", "Arena");
              s_atlasSprite.Add("jingjichang_miaoshudishibai", "Arena");
              s_atlasSprite.Add("jingjichang_shibaidi", "Arena");
              s_atlasSprite.Add("jingjichang_shibaizidi", "Arena");
              s_atlasSprite.Add("jingjichang_title01_CN", "Arena");
              s_atlasSprite.Add("jingjichang_title01_EN", "Arena");
              s_atlasSprite.Add("jingjichang_title02_CN", "Arena");
              s_atlasSprite.Add("jingjichang_title02_EN", "Arena");
              s_atlasSprite.Add("jingjichang_title03_CN", "Arena");
              s_atlasSprite.Add("jingjichang_title03_EN", "Arena");
              s_atlasSprite.Add("jingjichang_zhanqian_button_zh", "Arena");
              s_atlasSprite.Add("jingjichang_zhanqian_button_zh2", "Arena");
              s_atlasSprite.Add("jingjichang_zhanqian_button_zh3", "Arena");
              s_atlasSprite.Add("jingjichang_zhanqian_hongdi", "Arena");
              s_atlasSprite.Add("jingjichang_zhanqian_hongwxz", "Arena");
              s_atlasSprite.Add("jingjichang_zhanqian_hongxz", "Arena");
              s_atlasSprite.Add("jingjichang_zhanqian_landi", "Arena");
              s_atlasSprite.Add("jingjichang_zhanqian_lanwxz", "Arena");
              s_atlasSprite.Add("jingjichang_zhanqian_lanxz", "Arena");
              s_atlasSprite.Add("jingjichang_zhishengchenggong_CN", "Arena");
              s_atlasSprite.Add("jingjichang_zhishengchenggong_EN", "Arena");
              s_atlasSprite.Add("jjc_banner_1_CN", "Arena");
              s_atlasSprite.Add("jjc_banner_1_EN", "Arena");
              s_atlasSprite.Add("jjc_banner_2_CN", "Arena");
              s_atlasSprite.Add("jjc_banner_2_EN", "Arena");
              s_atlasSprite.Add("jjc_banner_3_CN", "Arena");
              s_atlasSprite.Add("jjc_banner_3_EN", "Arena");
              s_atlasSprite.Add("jjc_banner_4_CN", "Arena");
              s_atlasSprite.Add("jjc_banner_4_EN", "Arena");
              s_atlasSprite.Add("jjc_banner_5_CN", "Arena");
              s_atlasSprite.Add("jjc_banner_5_EN", "Arena");
              s_atlasSprite.Add("jjc_banner_6_CN", "Arena");
              s_atlasSprite.Add("jjc_banner_6_EN", "Arena");
              s_atlasSprite.Add("jjc_flag", "Arena");
              s_atlasSprite.Add("jjc_icon", "Arena");
              s_atlasSprite.Add("jjc_iconbg", "Arena");
              s_atlasSprite.Add("jjc_icon_1", "Arena");
              s_atlasSprite.Add("jjc_icon_2", "Arena");
              s_atlasSprite.Add("jjc_icon_3", "Arena");
              s_atlasSprite.Add("jjc_icon_4", "Arena");
              s_atlasSprite.Add("jjc_icon_5", "Arena");
              s_atlasSprite.Add("jjc_icon_6", "Arena");
              s_atlasSprite.Add("jjc_icon_shuaxin", "Arena");
              s_atlasSprite.Add("jjc_infobg", "Arena");
              s_atlasSprite.Add("jjc_infobg02", "Arena");
              s_atlasSprite.Add("jjc_jifenbg", "Arena");
              s_atlasSprite.Add("jjc_label", "Arena");
              s_atlasSprite.Add("jjc__icon_tzmb", "Arena");
              s_atlasSprite.Add("uieffect_glow_007", "Arena");
              s_atlasSprite.Add("uieff_jjc_mask_01", "Arena");
              s_atlasSprite.Add("uieff_jjc_mask_02", "Arena");
              s_atlasSprite.Add("jingjichang_di", "Arena_NA");
              s_atlasSprite.Add("jingjichang_ditu", "Arena_NA");
              s_atlasSprite.Add("shengqi_chui", "ArtifactView");
              s_atlasSprite.Add("shenqi_biaotidi", "ArtifactView");
              s_atlasSprite.Add("shenqi_chui_glow1", "ArtifactView");
              s_atlasSprite.Add("shenqi_chui_glow2_00000", "ArtifactView");
              s_atlasSprite.Add("shenqi_di_xiaohaosp", "ArtifactView");
              s_atlasSprite.Add("shenqi_dun", "ArtifactView");
              s_atlasSprite.Add("shenqi_dun_glow_001", "ArtifactView");
              s_atlasSprite.Add("shenqi_gong", "ArtifactView");
              s_atlasSprite.Add("shenqi_gong_glow_001", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_chui1", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_chui2", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_dun1", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_dun2", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_gong1", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_gong2", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_qin1", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_qin2", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_yuan1", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_yuan2", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_zhu1", "ArtifactView");
              s_atlasSprite.Add("shenqi_icon_zhu2", "ArtifactView");
              s_atlasSprite.Add("shenqi_jiantou", "ArtifactView");
              s_atlasSprite.Add("shenqi_jinengdi", "ArtifactView");
              s_atlasSprite.Add("shenqi_qianghua1", "ArtifactView");
              s_atlasSprite.Add("shenqi_qianghua2", "ArtifactView");
              s_atlasSprite.Add("shenqi_qianghua_fangyu", "ArtifactView");
              s_atlasSprite.Add("shenqi_qianghua_gongji", "ArtifactView");
              s_atlasSprite.Add("shenqi_qianghua_quan", "ArtifactView");
              s_atlasSprite.Add("shenqi_qianghua_quan1", "ArtifactView");
              s_atlasSprite.Add("shenqi_qianghua_quan2", "ArtifactView");
              s_atlasSprite.Add("shenqi_qianghua_quan3", "ArtifactView");
              s_atlasSprite.Add("shenqi_qianghua_shengming", "ArtifactView");
              s_atlasSprite.Add("shenqi_qin", "ArtifactView");
              s_atlasSprite.Add("shenqi_qin_glow_001", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_001", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_001_glow1", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_001_glow2", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_002", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_002_glow", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_003", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_004", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_005", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_005_glow", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_006", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_006_glow", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_007", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_008", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_008_glow", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_009", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_010", "ArtifactView");
              s_atlasSprite.Add("shenqi_qiu_010_glow", "ArtifactView");
              s_atlasSprite.Add("shenqi_shengxing1", "ArtifactView");
              s_atlasSprite.Add("shenqi_shengxing2", "ArtifactView");
              s_atlasSprite.Add("shenqi_suo", "ArtifactView");
              s_atlasSprite.Add("shenqi_weixuanzhongdi", "ArtifactView");
              s_atlasSprite.Add("shenqi_xiaobiaoti", "ArtifactView");
              s_atlasSprite.Add("shenqi_xingxing", "ArtifactView");
              s_atlasSprite.Add("shenqi_xingxing_hui", "ArtifactView");
              s_atlasSprite.Add("shenqi_xuanzhongdi", "ArtifactView");
              s_atlasSprite.Add("shenqi_zhu", "ArtifactView");
              s_atlasSprite.Add("shenqi_zhu_glow2", "ArtifactView");
              s_atlasSprite.Add("shenqi_zhu_glow3", "ArtifactView");
              s_atlasSprite.Add("shenqi_zuobiandi", "ArtifactView");
              s_atlasSprite.Add("shenqi_bg", "ArtifactView_NA");
              s_atlasSprite.Add("jiesuan_bg_head", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_bg_head02", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_bg_heidi", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_bg_heidi02", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_flag", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_lose_CN", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_lose_EN", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_ping_CN", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_ping_EN", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_win_CN", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_win_EN", "BattleDetailView");
              s_atlasSprite.Add("jiesuan_bg_di", "BattleDetailView_NA");
              s_atlasSprite.Add("jiesuan_bg_di02", "BattleDetailView_NA");
              s_atlasSprite.Add("jiesuan_bg_title", "BattleDetailView_NA");
              s_atlasSprite.Add("jiesuan_bg_title02", "BattleDetailView_NA");
              s_atlasSprite.Add("bossz_di_mingzi", "BossBattle");
              s_atlasSprite.Add("bossz_jiangpindi", "BossBattle");
              s_atlasSprite.Add("bossz_bg", "BossBattle_NA");
              s_atlasSprite.Add("pata_diguang", "BossTower");
              s_atlasSprite.Add("pata_di_jiangpin", "BossTower");
              s_atlasSprite.Add("pata_di_liebiao", "BossTower");
              s_atlasSprite.Add("pata_di_shijian", "BossTower");
              s_atlasSprite.Add("pata_di_zhanli", "BossTower");
              s_atlasSprite.Add("pata_fazheng", "BossTower");
              s_atlasSprite.Add("pata_icon_diyu1", "BossTower");
              s_atlasSprite.Add("pata_icon_diyu2", "BossTower");
              s_atlasSprite.Add("pata_icon_jingying1", "BossTower");
              s_atlasSprite.Add("pata_icon_jingying2", "BossTower");
              s_atlasSprite.Add("pata_icon_putong1", "BossTower");
              s_atlasSprite.Add("pata_icon_putong2", "BossTower");
              s_atlasSprite.Add("pata_jiesuoxinbossg_CN", "BossTower");
              s_atlasSprite.Add("pata_jiesuoxinbossg_EN", "BossTower");
              s_atlasSprite.Add("pata_jiesuoxinboss_CN", "BossTower");
              s_atlasSprite.Add("pata_jiesuoxinboss_EN", "BossTower");
              s_atlasSprite.Add("pata_shoutong_CN", "BossTower");
              s_atlasSprite.Add("pata_shoutong_EN", "BossTower");
              s_atlasSprite.Add("pata_texiaoguang", "BossTower");
              s_atlasSprite.Add("pata_yanjing", "BossTower");
              s_atlasSprite.Add("pata_bg_3", "BossTower_NA");
              s_atlasSprite.Add("pata_di_liebiao_wxz", "BossTower_NA");
              s_atlasSprite.Add("pata_di_liebiao_xz", "BossTower_NA");
              s_atlasSprite.Add("pata_h", "BossTower_NA");
              s_atlasSprite.Add("pata_zi", "BossTower_NA");
              s_atlasSprite.Add("mh_button", "BoxWheelView");
              s_atlasSprite.Add("mh_button_guanbi", "BoxWheelView");
              s_atlasSprite.Add("mh_chaoxiyou_CN", "BoxWheelView");
              s_atlasSprite.Add("mh_chaoxiyou_EN", "BoxWheelView");
              s_atlasSprite.Add("mh_di_zuobian", "BoxWheelView");
              s_atlasSprite.Add("mh_gailv_biaotidi", "BoxWheelView");
              s_atlasSprite.Add("mh_gailv_di", "BoxWheelView");
              s_atlasSprite.Add("mh_shilianmibao_CN", "BoxWheelView");
              s_atlasSprite.Add("mh_shilianmibao_EN", "BoxWheelView");
              s_atlasSprite.Add("mh_xiyou_CN", "BoxWheelView");
              s_atlasSprite.Add("mh_xiyou_EN", "BoxWheelView");
              s_atlasSprite.Add("mh_xuanzhong", "BoxWheelView");
              s_atlasSprite.Add("mh_zhizhen", "BoxWheelView");
              s_atlasSprite.Add("mh_zhuangpankuang", "BoxWheelView");
              s_atlasSprite.Add("mh_zhuanpan", "BoxWheelView");
              s_atlasSprite.Add("mh_zhuanpanmohu", "BoxWheelView");
              s_atlasSprite.Add("mh_zhuanpanxin", "BoxWheelView");
              s_atlasSprite.Add("liaotian_btn_zhantie", "ChatMessageView");
              s_atlasSprite.Add("liaotian_frame_kuang", "ChatMessageView");
              s_atlasSprite.Add("liaotian_frame_shuru", "ChatMessageView");
              s_atlasSprite.Add("liaotian_icon_jubao", "ChatMessageView");
              s_atlasSprite.Add("liaotian_icon_jubao02", "ChatMessageView");
              s_atlasSprite.Add("lt_button_shensuodi", "ChatMessageView");
              s_atlasSprite.Add("lt_di_xinxiaoxi", "ChatMessageView");
              s_atlasSprite.Add("lt_di_xitongzi", "ChatMessageView");
              s_atlasSprite.Add("lt_jianbian", "ChatMessageView");
              s_atlasSprite.Add("lt_shijiexiaoxi1", "ChatMessageView");
              s_atlasSprite.Add("lt_shijiexiaoxi2", "ChatMessageView");
              s_atlasSprite.Add("lt_xitongxiaoxi1", "ChatMessageView");
              s_atlasSprite.Add("lt_xitongxiaoxi2", "ChatMessageView");
              s_atlasSprite.Add("pinglun_button_1", "CommentView");
              s_atlasSprite.Add("pinglun_button_2", "CommentView");
              s_atlasSprite.Add("pinglun_jubao", "CommentView");
              s_atlasSprite.Add("pinglun_zan_1", "CommentView");
              s_atlasSprite.Add("pinglun_zan_2", "CommentView");
              s_atlasSprite.Add("gongxihuode_bg", "CommGetView");
              s_atlasSprite.Add("gongxihuode_fllow", "CommGetView");
              s_atlasSprite.Add("gongxihuode_light", "CommGetView");
              s_atlasSprite.Add("gongxihuode_mz_CN", "CommGetView");
              s_atlasSprite.Add("gongxihuode_mz_EN", "CommGetView");
              s_atlasSprite.Add("gongxihuode_top", "CommGetView");
              s_atlasSprite.Add("blank", "Common");
              s_atlasSprite.Add("common_button_guanbi", "Common");
              s_atlasSprite.Add("common_button_jieshougou", "Common");
              s_atlasSprite.Add("common_di_erjibiaotou", "Common");
              s_atlasSprite.Add("common_di_erjibiaotou1", "Common");
              s_atlasSprite.Add("common_di_erjikuang", "Common");
              s_atlasSprite.Add("common_icon_fengexian2", "Common");
              s_atlasSprite.Add("common_icon_gou", "Common");
              s_atlasSprite.Add("common_icon_langou", "Common");
              s_atlasSprite.Add("common_jiazai1", "Common");
              s_atlasSprite.Add("common_jiazai2", "Common");
              s_atlasSprite.Add("effect_yanjing", "Common");
              s_atlasSprite.Add("jz_tips", "Common");
              s_atlasSprite.Add("missing", "Common");
              s_atlasSprite.Add("wdrq_di_huise", "Common");
              s_atlasSprite.Add("icon_buff_baoji", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_baoshang", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_fangyu", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_gongji", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_gongsu", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_kangji", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_mingzhong", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_pofang", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_renxin ", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_sanbi", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_shanghai", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_shengming", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_xixue", "CommonIconBuff");
              s_atlasSprite.Add("icon_buff_ziliao", "CommonIconBuff");
              s_atlasSprite.Add("common_button_shang", "CompareFight");
              s_atlasSprite.Add("common_button_xia", "CompareFight");
              s_atlasSprite.Add("common_di_wodefangjian", "CompareFight");
              s_atlasSprite.Add("qc_bg_daojishi1", "CompareFight");
              s_atlasSprite.Add("qc_bg_daojishi2", "CompareFight");
              s_atlasSprite.Add("qc_bg_daojishi3", "CompareFight");
              s_atlasSprite.Add("qc_bg_daojishi4", "CompareFight");
              s_atlasSprite.Add("qc_bg_liebiao", "CompareFight");
              s_atlasSprite.Add("qc_bg_wenzikuang", "CompareFight");
              s_atlasSprite.Add("qc_bg_window", "CompareFight");
              s_atlasSprite.Add("qc_bg_xinxi", "CompareFight");
              s_atlasSprite.Add("qc_bg_xinxi2", "CompareFight");
              s_atlasSprite.Add("qc_button_xiao", "CompareFight");
              s_atlasSprite.Add("qc_di_yizhufang", "CompareFight");
              s_atlasSprite.Add("qc_icon_jinyong", "CompareFight");
              s_atlasSprite.Add("qc_jinyong_fengexian", "CompareFight");
              s_atlasSprite.Add("qc_pipeizhong_cn", "CompareFight");
              s_atlasSprite.Add("qc_shuzi_0", "CompareFight");
              s_atlasSprite.Add("qc_shuzi_1", "CompareFight");
              s_atlasSprite.Add("qc_shuzi_2", "CompareFight");
              s_atlasSprite.Add("qc_shuzi_3", "CompareFight");
              s_atlasSprite.Add("qc_shuzi_4", "CompareFight");
              s_atlasSprite.Add("qc_shuzi_5", "CompareFight");
              s_atlasSprite.Add("qc_shuzi_6", "CompareFight");
              s_atlasSprite.Add("qc_shuzi_7", "CompareFight");
              s_atlasSprite.Add("qc_shuzi_8", "CompareFight");
              s_atlasSprite.Add("qc_shuzi_9", "CompareFight");
              s_atlasSprite.Add("qc_yaoqing_bg_haoyou", "CompareFight");
              s_atlasSprite.Add("qc_yaoqing_bg_shijie", "CompareFight");
              s_atlasSprite.Add("leitai_qiyu_db_0", "ContestArenaEventView");
              s_atlasSprite.Add("leitai_qiyu_rw_0", "ContestArenaEventView");
              s_atlasSprite.Add("leitai_qiyu_tp_0", "ContestArenaEventView");
              s_atlasSprite.Add("leitai_qiyu_tp_1", "ContestArenaEventView");
              s_atlasSprite.Add("leitai_qiyu_tp_2", "ContestArenaEventView");
              s_atlasSprite.Add("leitai_qiyu_wz_0_CN", "ContestArenaEventView");
              s_atlasSprite.Add("leitai_qiyu_wz_0_EN", "ContestArenaEventView");
              s_atlasSprite.Add("leitai_hdtq_tp_0", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_tp_2", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_tp_3", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_tp_4", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_0", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_1", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_10", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_2", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_3", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_4", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_5", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_6", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_7", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_8", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_9", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("leitai_hdtq_zt_lv", "ContestArenaHonorLvlUpView");
              s_atlasSprite.Add("hjjj_bg_daochangmingzi", "ContestArenaSceneLevelUp");
              s_atlasSprite.Add("hjjj_kuang", "ContestArenaSceneLevelUp");
              s_atlasSprite.Add("hjjj_kuang2", "ContestArenaSceneLevelUp");
              s_atlasSprite.Add("leitaisai_ls_bg", "ContestArenaTenWining");
              s_atlasSprite.Add("leitaisai_ls_bg2", "ContestArenaTenWining");
              s_atlasSprite.Add("leitaisai_ls_bg_biaoti", "ContestArenaTenWining");
              s_atlasSprite.Add("leitaisai_ls_bg_icon", "ContestArenaTenWining");
              s_atlasSprite.Add("leitaisai_ls_juese", "ContestArenaTenWining");
              s_atlasSprite.Add("leitaisai_ls_tsxt_ls_CN", "ContestArenaTenWining");
              s_atlasSprite.Add("leitaisai_ls_tsxt_ls_EN", "ContestArenaTenWining");
              s_atlasSprite.Add("leitaisai_ls_tsxt_sls_CN", "ContestArenaTenWining");
              s_atlasSprite.Add("leitaisai_ls_tsxt_sls_EN", "ContestArenaTenWining");
              s_atlasSprite.Add("leitai_liansheng_weixuanzhong", "ContestArenaTenWining");
              s_atlasSprite.Add("leitai_liansheng_xuanzhong", "ContestArenaTenWining");
              s_atlasSprite.Add("leitai_chenghao_01", "ContestArenaTitle");
              s_atlasSprite.Add("leitai_chenghao_02", "ContestArenaTitle");
              s_atlasSprite.Add("leitai_chenghao_03", "ContestArenaTitle");
              s_atlasSprite.Add("leitai_chenghao_04", "ContestArenaTitle");
              s_atlasSprite.Add("leitai_chenghao_05", "ContestArenaTitle");
              s_atlasSprite.Add("leitai_chenghao_06", "ContestArenaTitle");
              s_atlasSprite.Add("leitai_chenghao_07", "ContestArenaTitle");
              s_atlasSprite.Add("leitai_chenghao_08", "ContestArenaTitle");
              s_atlasSprite.Add("leitai_chenghao_09", "ContestArenaTitle");
              s_atlasSprite.Add("leitai_chenghao_10", "ContestArenaTitle");
              s_atlasSprite.Add("daochang_button_huang", "ContestArenaView");
              s_atlasSprite.Add("daochang_button_lan", "ContestArenaView");
              s_atlasSprite.Add("daochang_fang", "ContestArenaView");
              s_atlasSprite.Add("daochang_fang_zhunbei", "ContestArenaView");
              s_atlasSprite.Add("daochang_gong", "ContestArenaView");
              s_atlasSprite.Add("daochang_gong_zhunbei", "ContestArenaView");
              s_atlasSprite.Add("daochang_jindutiao", "ContestArenaView");
              s_atlasSprite.Add("daochang_xingxing", "ContestArenaView");
              s_atlasSprite.Add("daochang_zb_bg_cj", "ContestArenaView");
              s_atlasSprite.Add("daochang_zb_bg_hong", "ContestArenaView");
              s_atlasSprite.Add("daochang_zb_bg_kuang", "ContestArenaView");
              s_atlasSprite.Add("daochang_zb_bg_lan", "ContestArenaView");
              s_atlasSprite.Add("daochang_zb_bg_yuan", "ContestArenaView");
              s_atlasSprite.Add("hjjj_daochang1", "ContestArenaView");
              s_atlasSprite.Add("hjjj_daochang2", "ContestArenaView");
              s_atlasSprite.Add("hjjj_daochang3", "ContestArenaView");
              s_atlasSprite.Add("leitais_jjcg_bt_CN", "ContestArenaView");
              s_atlasSprite.Add("leitais_jjcg_bt_EN", "ContestArenaView");
              s_atlasSprite.Add("leitais_tqbs_kuang", "ContestArenaView");
              s_atlasSprite.Add("leitai_adron_dizuo", "ContestArenaView");
              s_atlasSprite.Add("leitai_adron_dizuo1", "ContestArenaView");
              s_atlasSprite.Add("leitai_adron_dizuo2", "ContestArenaView");
              s_atlasSprite.Add("leitai_beizhan", "ContestArenaView");
              s_atlasSprite.Add("leitai_bg_icon", "ContestArenaView");
              s_atlasSprite.Add("leitai_changci", "ContestArenaView");
              s_atlasSprite.Add("leitai_dian", "ContestArenaView");
              s_atlasSprite.Add("leitai_di_flag01", "ContestArenaView");
              s_atlasSprite.Add("leitai_di_flag02", "ContestArenaView");
              s_atlasSprite.Add("leitai_di_ysjindu", "ContestArenaView");
              s_atlasSprite.Add("leitai_duilie_bg", "ContestArenaView");
              s_atlasSprite.Add("leitai_duoluoleisi", "ContestArenaView");
              s_atlasSprite.Add("leitai_flag_hong", "ContestArenaView");
              s_atlasSprite.Add("leitai_flag_lan", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_chenghao", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_daochang", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_daochang_name", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_daochang_name02", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_duilie", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_gantan", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_gantan02", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_head", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_huoli", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_icon", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_liansheng", "ContestArenaView");
              s_atlasSprite.Add("leitai_frame_title", "ContestArenaView");
              s_atlasSprite.Add("leitai_huopen", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon", "ContestArenaView");
              s_atlasSprite.Add("leitai_icondi", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_baoxiang", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_chengjiu", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_daochang", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_dianfeng", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_dianzan", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_duijue", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_duijue2", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_gantan", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_gantan02", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_huoli", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_jia", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_jiantou", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_jinjie", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_PK01", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_PK02", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_qiechuo", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_renwu", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_rongyu", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_shangdian", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_xuanshang", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_zhanshenbei", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_zhenshenbang", "ContestArenaView");
              s_atlasSprite.Add("leitai_icon_zudui", "ContestArenaView");
              s_atlasSprite.Add("leitai_lashen_daochang", "ContestArenaView");
              s_atlasSprite.Add("leitai_lashen_duilie", "ContestArenaView");
              s_atlasSprite.Add("leitai_liansheng_bg", "ContestArenaView");
              s_atlasSprite.Add("leitai_line_duilie", "ContestArenaView");
              s_atlasSprite.Add("leitai_paihang_zhanli", "ContestArenaView");
              s_atlasSprite.Add("leitai_text_bg", "ContestArenaView");
              s_atlasSprite.Add("leitai_text_di", "ContestArenaView");
              s_atlasSprite.Add("leitai_text_leizhu_CN", "ContestArenaView");
              s_atlasSprite.Add("leitai_text_leizhu_EN", "ContestArenaView");
              s_atlasSprite.Add("leitai_text_liansheng_CN", "ContestArenaView");
              s_atlasSprite.Add("leitai_text_liansheng_EN", "ContestArenaView");
              s_atlasSprite.Add("leitai_touyin", "ContestArenaView");
              s_atlasSprite.Add("leitai_wanjiazu_bg_liaotian", "ContestArenaView");
              s_atlasSprite.Add("leitai_wanjiazu_touxiangkuang", "ContestArenaView");
              s_atlasSprite.Add("leitai_wanjiazu_touxiangkuang_bg", "ContestArenaView");
              s_atlasSprite.Add("leitai_xinxi", "ContestArenaView");
              s_atlasSprite.Add("leitai_xz_daoju", "ContestArenaView");
              s_atlasSprite.Add("ltszjm_xtb_tt", "ContestArenaView");
              s_atlasSprite.Add("lts_mrbx_bg_kabei", "ContestArenaView");
              s_atlasSprite.Add("lts_mrbx_bg_kazheng", "ContestArenaView");
              s_atlasSprite.Add("lts_mrbx_bg_xinxi", "ContestArenaView");
              s_atlasSprite.Add("lts_mrbx_icon_baoxiang", "ContestArenaView");
              s_atlasSprite.Add("lts_mrbx_meiribaoxiang_CN", "ContestArenaView");
              s_atlasSprite.Add("lts_mrbx_meiribaoxiang_EN", "ContestArenaView");
              s_atlasSprite.Add("lts_rytq_icon_xq", "ContestArenaView");
              s_atlasSprite.Add("rytq_bg_xinxi", "ContestArenaView");
              s_atlasSprite.Add("zhandoujijiangkais_CN", "ContestArenaView");
              s_atlasSprite.Add("zhandoujijiangkais_EN", "ContestArenaView");
              s_atlasSprite.Add("zhuye_xiao_daochang1", "ContestArenaView");
              s_atlasSprite.Add("zhuye_xiao_daochang2", "ContestArenaView");
              s_atlasSprite.Add("zhuye_xiao_daochang3", "ContestArenaView");
              s_atlasSprite.Add("zxcg_xiayiguan2", "ContestArenaView");
              s_atlasSprite.Add("leitai_bg1", "ContestArenaViewBG");
              s_atlasSprite.Add("leitai_bg3_2", "ContestArenaViewBG");
              s_atlasSprite.Add("leitai_bg4_2", "ContestArenaViewBG");
              s_atlasSprite.Add("leitai_bg2_1", "ContestArenaView_NA");
              s_atlasSprite.Add("leitai_bg3_1", "ContestArenaView_NA");
              s_atlasSprite.Add("leitai_bg4_1", "ContestArenaView_NA");
              s_atlasSprite.Add("leitai_liansheng_01", "ContestArenaWinning");
              s_atlasSprite.Add("leitai_liansheng_02", "ContestArenaWinning");
              s_atlasSprite.Add("leitai_liansheng_03", "ContestArenaWinning");
              s_atlasSprite.Add("leitai_liansheng_04", "ContestArenaWinning");
              s_atlasSprite.Add("leitai_liansheng_05", "ContestArenaWinning");
              s_atlasSprite.Add("leitai_liansheng_06", "ContestArenaWinning");
              s_atlasSprite.Add("leitai_liansheng_07", "ContestArenaWinning");
              s_atlasSprite.Add("leitai_liansheng_08", "ContestArenaWinning");
              s_atlasSprite.Add("leitai_liansheng_09", "ContestArenaWinning");
              s_atlasSprite.Add("leitai_liansheng_10", "ContestArenaWinning");
              s_atlasSprite.Add("mjts_hongbg", "CourageTrial");
              s_atlasSprite.Add("mjts_huangbg", "CourageTrial");
              s_atlasSprite.Add("mjts_lvbg", "CourageTrial");
              s_atlasSprite.Add("mjts_mask", "CourageTrial");
              s_atlasSprite.Add("mjts_zhanlidi", "CourageTrial");
              s_atlasSprite.Add("mjts_zibg", "CourageTrial");
              s_atlasSprite.Add("yqsl_button_reset", "CourageTrial");
              s_atlasSprite.Add("yqsl_di_nandu", "CourageTrial");
              s_atlasSprite.Add("yqsl_fazhen01", "CourageTrial");
              s_atlasSprite.Add("yqsl_gongxitongguandi", "CourageTrial");
              s_atlasSprite.Add("yqsl_icon_fuhuo", "CourageTrial");
              s_atlasSprite.Add("yqsl_nanduzhezhao", "CourageTrial");
              s_atlasSprite.Add("yqsl_qizi", "CourageTrial");
              s_atlasSprite.Add("yqsl_yingyin", "CourageTrial");
              s_atlasSprite.Add("yqsl_yun", "CourageTrial");
              s_atlasSprite.Add("yqsl_zi_glow1", "CourageTrial");
              s_atlasSprite.Add("yqsl_zi_glow2", "CourageTrial");
              s_atlasSprite.Add("yqsl_zi_glow3", "CourageTrial");
              s_atlasSprite.Add("mjts_maphong", "CourageTrial_NA");
              s_atlasSprite.Add("mjts_maphuang", "CourageTrial_NA");
              s_atlasSprite.Add("mjts_maplv", "CourageTrial_NA");
              s_atlasSprite.Add("mjts_mapzi", "CourageTrial_NA");
              s_atlasSprite.Add("yqsl_bg_linshi", "CourageTrial_NA");
              s_atlasSprite.Add("yqsl_di_bg", "CourageTrial_NA");
              s_atlasSprite.Add("common_fkdj_bg_id", "CrazyDuelView");
              s_atlasSprite.Add("common_fkdj_bg_jifen", "CrazyDuelView");
              s_atlasSprite.Add("common_fkdj_bg_jifen2", "CrazyDuelView");
              s_atlasSprite.Add("common_fkdj_bg_juesetouxiang", "CrazyDuelView");
              s_atlasSprite.Add("common_fkdj_fengexian", "CrazyDuelView");
              s_atlasSprite.Add("common_fkdj_icon_jifen", "CrazyDuelView");
              s_atlasSprite.Add("common_fkdj_icon_xz", "CrazyDuelView");
              s_atlasSprite.Add("common_icon_duizhang", "CrazyDuelView");
              s_atlasSprite.Add("common_tkdj_bg_xinxitiao", "CrazyDuelView");
              s_atlasSprite.Add("common_tkdj_kuang", "CrazyDuelView");
              s_atlasSprite.Add("duijue_di_yizhufang", "CrazyDuelView");
              s_atlasSprite.Add("duijue_frame_biaoti", "CrazyDuelView");
              s_atlasSprite.Add("duijue_frame_info03", "CrazyDuelView");
              s_atlasSprite.Add("duijue_icon_leitai01", "CrazyDuelView");
              s_atlasSprite.Add("duijue_icon_leitai02", "CrazyDuelView");
              s_atlasSprite.Add("duijue_icon_leitai03", "CrazyDuelView");
              s_atlasSprite.Add("duijue_icon_leitai04", "CrazyDuelView");
              s_atlasSprite.Add("duijue_icon_leitai05", "CrazyDuelView");
              s_atlasSprite.Add("duijue_icon_mingxing", "CrazyDuelView");
              s_atlasSprite.Add("duijue_icon_suo", "CrazyDuelView");
              s_atlasSprite.Add("duijue_mengban_leitai01", "CrazyDuelView");
              s_atlasSprite.Add("duijue_mengban_leitai02", "CrazyDuelView");
              s_atlasSprite.Add("duijue_mengban_leitai03", "CrazyDuelView");
              s_atlasSprite.Add("duijue_mengban_leitai04", "CrazyDuelView");
              s_atlasSprite.Add("duijue_mengban_leitai05", "CrazyDuelView");
              s_atlasSprite.Add("duijue_tiaozhan_xuanzhong", "CrazyDuelView");
              s_atlasSprite.Add("duijue_xian", "CrazyDuelView");
              s_atlasSprite.Add("duijue_yeqian_weixuan", "CrazyDuelView");
              s_atlasSprite.Add("duijue_yeshu_dian", "CrazyDuelView");
              s_atlasSprite.Add("duijue_yeshu_quan01", "CrazyDuelView");
              s_atlasSprite.Add("fkdj_icon_fangshouzhenying", "CrazyDuelView");
              s_atlasSprite.Add("fkdj_icon_jingongzhenying", "CrazyDuelView");
              s_atlasSprite.Add("fkdj_icon_shuaxin", "CrazyDuelView");
              s_atlasSprite.Add("fkdj_icon_zhandoujilu", "CrazyDuelView");
              s_atlasSprite.Add("leitai_citiao_jiahao", "CrazyDuelView");
              s_atlasSprite.Add("lts_fkdj_bg_wanjia", "CrazyDuelView");
              s_atlasSprite.Add("lts_fkdj_bg_wanjiaxuanzhong", "CrazyDuelView");
              s_atlasSprite.Add("duijue_tiaozhan_bg", "CrazyDuelView_NA");
              s_atlasSprite.Add("fkdj_bg", "CrazyDuelView_NA");
              s_atlasSprite.Add("zc_bg", "CreateName");
              s_atlasSprite.Add("zc_juese_nan1", "CreateName");
              s_atlasSprite.Add("zc_juese_nv1", "CreateName");
              s_atlasSprite.Add("zc_nan1", "CreateName");
              s_atlasSprite.Add("zc_nan2", "CreateName");
              s_atlasSprite.Add("zc_nv1", "CreateName");
              s_atlasSprite.Add("zc_nv2", "CreateName");
              s_atlasSprite.Add("zc_saizi", "CreateName");
              s_atlasSprite.Add("common_icon_duizhangdi", "CrossArenaCPView");
              s_atlasSprite.Add("common_liebiao_bg_xinxilan", "CrossArenaCPView");
              s_atlasSprite.Add("common_zudui_button_bg", "CrossArenaCPView");
              s_atlasSprite.Add("common_zudui_button_jiantou", "CrossArenaCPView");
              s_atlasSprite.Add("common_zudui_guanbi", "CrossArenaCPView");
              s_atlasSprite.Add("common_zudui_tutton_xiaoxi", "CrossArenaCPView");
              s_atlasSprite.Add("qc_shuzi_maohao", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_dibiao_1", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_dibiao_2", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_dibiao_3", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_kulou_1", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_kulou_2", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_kulou_3", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_rongyan_1", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_rongyan_2", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_rongyan_3", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_rongyan_4", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_xinxi", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_yanshi_1", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_yanshi_2", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_yunchen", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_bg_mingzi", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_bg_touxiang", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_btn_tiaozhan", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_frame_guanka", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_frame_info", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_frame_info_1", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_frame_info_2", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_frame_mengban", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_frame_name", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_frame_name02", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_frame_time", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_frame_title", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_head_kuang", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_baoxiang", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_buff", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_cheng", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_dao01", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_dao02", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_hong", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_jia", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_jifen", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_lan", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_suiji", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_taizi", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_taizi02", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_taizi2", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_taizi3", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_taizi4", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_wenhao", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_icon_zi", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_kuang_icon", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_mengban_head", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_shurukuang", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_text_CN", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_text_duankai_CN", "CrossArenaCPView");
              s_atlasSprite.Add("zudui_title", "CrossArenaCPView");
              s_atlasSprite.Add("zhudui_ditu", "CrossArenaCPView_NA");
              s_atlasSprite.Add("zudui_bg", "CrossArenaCPView_NA");
              s_atlasSprite.Add("zudui_dating_bg", "CrossArenaCPView_NA");
              s_atlasSprite.Add("zudui_duiwu_bg", "CrossArenaCPView_NA");
              s_atlasSprite.Add("zudui_duiwu_bg02", "CrossArenaCPView_NA");
              s_atlasSprite.Add("cjiu_bg", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_bg_baoxiang1", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_bg_baoxiang2", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_bg_caidai", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_bg_kapai2", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_bg_leitai", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_bg_qiecuo", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_bg_shiliansheng", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_bg_xinxi", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_jiangbei", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_kuang", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_leitai_CN", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_leitai_EN", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_qita_CN", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_qita_EN", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_taizi", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_texiao1", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_texiao2", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_zonghe_CN", "CrossArenaHonor");
              s_atlasSprite.Add("cjiu_zonghe_EN", "CrossArenaHonor");
              s_atlasSprite.Add("renwu_bg_liansheng", "CrossArenaHonor");
              s_atlasSprite.Add("renwu_icon_bg_qi", "CrossArenaHonor");
              s_atlasSprite.Add("renwu_icon_liansheng1", "CrossArenaHonor");
              s_atlasSprite.Add("renwu_icon_liansheng2", "CrossArenaHonor");
              s_atlasSprite.Add("renwu_icon_liansheng3", "CrossArenaHonor");
              s_atlasSprite.Add("renwu_icon_liansheng4", "CrossArenaHonor");
              s_atlasSprite.Add("renwu_icon_liansheng_01", "CrossArenaHonor");
              s_atlasSprite.Add("renwu_icon_liansheng_02_CN", "CrossArenaHonor");
              s_atlasSprite.Add("renwu_icon_xingxing", "CrossArenaHonor");
              s_atlasSprite.Add("renwu_icon_xingxing2", "CrossArenaHonor");
              s_atlasSprite.Add("common_bg_guanggao", "CrossArenaTopPlayView");
              s_atlasSprite.Add("common_bg_liebiao", "CrossArenaTopPlayView");
              s_atlasSprite.Add("common_bg_liebiao2", "CrossArenaTopPlayView");
              s_atlasSprite.Add("common_button_dfs", "CrossArenaTopPlayView");
              s_atlasSprite.Add("common_button_xiao", "CrossArenaTopPlayView");
              s_atlasSprite.Add("common_fengexian_liebiao", "CrossArenaTopPlayView");
              s_atlasSprite.Add("common_icon_zhanli2", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_bg_pipei", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_fengexian", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_guanggao", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_guanggaoyu_CN", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_guanggaoyu_EN", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_hong", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_jinengdi", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_lan", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_pic_huawen", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_pipeizhong_cn", "CrossArenaTopPlayView");
              s_atlasSprite.Add("dfs_vs", "CrossArenaTopPlayView");
              s_atlasSprite.Add("qc_zhandouzhong_cn", "CrossArenaTopPlayView");
              s_atlasSprite.Add("mrcz_chongzhidehaoli_CN", "DailyFirstRecharge");
              s_atlasSprite.Add("mrcz_chongzhidehaoli_EN", "DailyFirstRecharge");
              s_atlasSprite.Add("mrcz_cishujindu_di", "DailyFirstRecharge");
              s_atlasSprite.Add("mrcz_di", "DailyFirstRecharge");
              s_atlasSprite.Add("mrcz_di2", "DailyFirstRecharge");
              s_atlasSprite.Add("mrcz_di2_zhezhao", "DailyFirstRecharge");
              s_atlasSprite.Add("mrcz_lipinbiaoti", "DailyFirstRecharge");
              s_atlasSprite.Add("mrcz_lipindi", "DailyFirstRecharge");
              s_atlasSprite.Add("mrcz_tanbaocishudi", "DailyFirstRecharge");
              s_atlasSprite.Add("mrcz_yuan1", "DailyFirstRecharge");
              s_atlasSprite.Add("mrcz_yuan2", "DailyFirstRecharge");
              s_atlasSprite.Add("ttcz_baoxiang_1", "DailyRecharge");
              s_atlasSprite.Add("ttcz_baoxiang_2", "DailyRecharge");
              s_atlasSprite.Add("ttcz_libao", "DailyRecharge");
              s_atlasSprite.Add("ttcz_ttczsjxdl_CN", "DailyRecharge");
              s_atlasSprite.Add("ttcz_ttczsjxdl_EN", "DailyRecharge");
              s_atlasSprite.Add("ttcz_di", "DailyRecharge_NA");
              s_atlasSprite.Add("danmu_btn_01", "Danmu");
              s_atlasSprite.Add("danmu_btn_02", "Danmu");
              s_atlasSprite.Add("danmu_frame_info", "Danmu");
              s_atlasSprite.Add("danmu_frame_info01", "Danmu");
              s_atlasSprite.Add("danmu_frame_tanmu", "Danmu");
              s_atlasSprite.Add("chulong_half", "DialogUI_1");
              s_atlasSprite.Add("duoluoleisi", "DialogUI_1");
              s_atlasSprite.Add("jingang_half", "DialogUI_1");
              s_atlasSprite.Add("kuangbaokulou_half", "DialogUI_1");
              s_atlasSprite.Add("mojiehua_half", "DialogUI_1");
              s_atlasSprite.Add("nantongxue", "DialogUI_1");
              s_atlasSprite.Add("shixianggui_half", "DialogUI_1");
              s_atlasSprite.Add("shuangjuren", "DialogUI_1");
              s_atlasSprite.Add("xianxuenvwang", "DialogUI_1");
              s_atlasSprite.Add("yangtouemo_half", "DialogUI_1");
              s_atlasSprite.Add("zhuxian_npc_waerjili", "DialogUI_1");
              s_atlasSprite.Add("zuoyi", "DialogUI_1");
              s_atlasSprite.Add("anyingzhizhu_shadow_half", "DialogUI_2");
              s_atlasSprite.Add("huojingling_half", "DialogUI_2");
              s_atlasSprite.Add("jiekebaerduo", "DialogUI_2");
              s_atlasSprite.Add("qiyuezhe_half_4", "DialogUI_2");
              s_atlasSprite.Add("shujingzhanglao", "DialogUI_2");
              s_atlasSprite.Add("weier_half", "DialogUI_2");
              s_atlasSprite.Add("weier_jianying_half", "DialogUI_2");
              s_atlasSprite.Add("xiaoemo_half", "DialogUI_2");
              s_atlasSprite.Add("yongshengzhiyan", "DialogUI_2");
              s_atlasSprite.Add("ziranzhizhu_half", "DialogUI_2");
              s_atlasSprite.Add("bulaike", "DialogUI_3");
              s_atlasSprite.Add("guhuoniao_half", "DialogUI_3");
              s_atlasSprite.Add("huoyanxiemo", "DialogUI_3");
              s_atlasSprite.Add("qiaozhi", "DialogUI_3");
              s_atlasSprite.Add("qiyuezhe_half_1", "DialogUI_3");
              s_atlasSprite.Add("qiyuezhe_half_2", "DialogUI_3");
              s_atlasSprite.Add("qiyuezhe_half_3", "DialogUI_3");
              s_atlasSprite.Add("qiyuezhe_half_5", "DialogUI_3");
              s_atlasSprite.Add("xinshi_half", "DialogUI_3");
              s_atlasSprite.Add("banshenmunaiyi", "DialogUI_4");
              s_atlasSprite.Add("haimonv_half", "DialogUI_4");
              s_atlasSprite.Add("jialouluo_half", "DialogUI_4");
              s_atlasSprite.Add("linghunshougezhe_half", "DialogUI_4");
              s_atlasSprite.Add("meimo_half", "DialogUI_4");
              s_atlasSprite.Add("chalilaoshi", "DialogUI_5");
              s_atlasSprite.Add("chuangshizhiguang_half", "DialogUI_5");
              s_atlasSprite.Add("daemo", "DialogUI_5");
              s_atlasSprite.Add("emolingzhu", "DialogUI_5");
              s_atlasSprite.Add("kexueguairen", "DialogUI_5");
              s_atlasSprite.Add("najia", "DialogUI_5");
              s_atlasSprite.Add("wuyao_half", "DialogUI_5");
              s_atlasSprite.Add("yuren_half", "DialogUI_5");
              s_atlasSprite.Add("anyingzhizhu_half", "DialogUI_6");
              s_atlasSprite.Add("beiximosi_half", "DialogUI_6");
              s_atlasSprite.Add("dayuanwang_half", "DialogUI_6");
              s_atlasSprite.Add("jiuweihu_half", "DialogUI_6");
              s_atlasSprite.Add("maoyou_half", "DialogUI_6");
              s_atlasSprite.Add("shujingbaobao", "DialogUI_6");
              s_atlasSprite.Add("wutouqishi", "DialogUI_6");
              s_atlasSprite.Add("zhuxian_npc_lianyou", "DialogUI_6");
              s_atlasSprite.Add("haiyao_half", "DialogUI_7");
              s_atlasSprite.Add("jinwu_half", "DialogUI_7");
              s_atlasSprite.Add("sairen", "DialogUI_7");
              s_atlasSprite.Add("xintian_half", "DialogUI_7");
              s_atlasSprite.Add("bahamute_half", "DialogUI_8");
              s_atlasSprite.Add("datiangou_half", "DialogUI_8");
              s_atlasSprite.Add("liweitan_half", "DialogUI_8");
              s_atlasSprite.Add("luocha_half", "DialogUI_8");
              s_atlasSprite.Add("yecha_half", "DialogUI_8");
              s_atlasSprite.Add("paqi", "DialogUI_Common");
              s_atlasSprite.Add("zhujiao_National", "DialogUI_Common");
              s_atlasSprite.Add("zhujue_Sex_0", "DialogUI_Common");
              s_atlasSprite.Add("zhujue_Sex_1", "DialogUI_Common");
              s_atlasSprite.Add("zxcg_di_duihuabiaoti", "DialogUI_Common");
              s_atlasSprite.Add("zxcg_di_duihuadi", "DialogUI_Common");
              s_atlasSprite.Add("zxcg_di_duihuadig", "DialogUI_Common");
              s_atlasSprite.Add("diyushuxing_bg", "Diyushuxing_NA");
              s_atlasSprite.Add("diyuzhanshi_bg", "Diyuzhanshi_NA");
              s_atlasSprite.Add("30017_mask", "DrawCard");
              s_atlasSprite.Add("chouka_bg", "DrawCard");
              s_atlasSprite.Add("chouka_line", "DrawCard");
              s_atlasSprite.Add("chouka_taizi", "DrawCard");
              s_atlasSprite.Add("chouka_yuanjing", "DrawCard");
              s_atlasSprite.Add("diaoxiang", "DrawCard");
              s_atlasSprite.Add("dizuo2", "DrawCard");
              s_atlasSprite.Add("fuwen", "DrawCard");
              s_atlasSprite.Add("gaoji", "DrawCard");
              s_atlasSprite.Add("putong", "DrawCard");
              s_atlasSprite.Add("qianjing", "DrawCard");
              s_atlasSprite.Add("uieffect_001", "DrawCard");
              s_atlasSprite.Add("ui_choukabaozhu", "DrawCard");
              s_atlasSprite.Add("ui_ck_fuwen", "DrawCard");
              s_atlasSprite.Add("ui_textures_02", "DrawCard");
              s_atlasSprite.Add("ygchouka_kuang1", "DrawCard");
              s_atlasSprite.Add("ygzh_di", "DrawCard");
              s_atlasSprite.Add("ygzh_di_jingling", "DrawCard");
              s_atlasSprite.Add("ygzh_di_jingling1", "DrawCard");
              s_atlasSprite.Add("ygzh_icon", "DrawCard");
              s_atlasSprite.Add("ygzh_kaishi", "DrawCard");
              s_atlasSprite.Add("ygzh_line", "DrawCard");
              s_atlasSprite.Add("ygzh_qipaodi", "DrawCard");
              s_atlasSprite.Add("ygzh_qipaodi1", "DrawCard");
              s_atlasSprite.Add("ygzh_text_CN", "DrawCard");
              s_atlasSprite.Add("ygzh_text_EN", "DrawCard");
              s_atlasSprite.Add("ygzh_xuanze", "DrawCard");
              s_atlasSprite.Add("ygzh_xuetiao01", "DrawCard");
              s_atlasSprite.Add("ygzh_xuetiao02", "DrawCard");
              s_atlasSprite.Add("ygzh_xuetiaocao", "DrawCard");
              s_atlasSprite.Add("ygzh_xuetiaocao02", "DrawCard");
              s_atlasSprite.Add("ygzh_zhaohuan_yuangu", "DrawCard");
              s_atlasSprite.Add("zhezhao", "DrawCard");
              s_atlasSprite.Add("zhezhao2", "DrawCard");
              s_atlasSprite.Add("zhfz_di02", "DrawCard");
              s_atlasSprite.Add("zhfz_di_bgk", "DrawCard");
              s_atlasSprite.Add("zhfz_di_jinengming", "DrawCard");
              s_atlasSprite.Add("zhfz_gaojizhaohuan_mz_CN", "DrawCard");
              s_atlasSprite.Add("zhfz_gaojizhaohuan_mz_EN", "DrawCard");
              s_atlasSprite.Add("zhfz_putongzhaohuan_mz_CN", "DrawCard");
              s_atlasSprite.Add("zhfz_putongzhaohuan_mz_EN", "DrawCard");
              s_atlasSprite.Add("zhfz_zhezhao", "DrawCard");
              s_atlasSprite.Add("chouka_suipian_di", "DrawCardnew");
              s_atlasSprite.Add("chouka_suipian_hong", "DrawCardnew");
              s_atlasSprite.Add("chouka_suipian_huang", "DrawCardnew");
              s_atlasSprite.Add("chouka_suipian_lan", "DrawCardnew");
              s_atlasSprite.Add("chouka_suipian_lv", "DrawCardnew");
              s_atlasSprite.Add("chouka_suipian_zi", "DrawCardnew");
              s_atlasSprite.Add("juese_anubisi", "DrawCardnew");
              s_atlasSprite.Add("juese_anyeshaonv", "DrawCardnew");
              s_atlasSprite.Add("juese_anyingzhizhu", "DrawCardnew");
              s_atlasSprite.Add("juese_bahamute", "DrawCardnew");
              s_atlasSprite.Add("juese_banruo", "DrawCardnew");
              s_atlasSprite.Add("juese_banshenmunaiyi", "DrawCardnew");
              s_atlasSprite.Add("juese_baqidashe", "DrawCardnew");
              s_atlasSprite.Add("juese_beiximosi", "DrawCardnew");
              s_atlasSprite.Add("juese_bingjingling", "DrawCardnew");
              s_atlasSprite.Add("juese_bingshuangjuren", "DrawCardnew");
              s_atlasSprite.Add("juese_chuangshizhiguang", "DrawCardnew");
              s_atlasSprite.Add("juese_chulong", "DrawCardnew");
              s_atlasSprite.Add("juese_daemo", "DrawCardnew");
              s_atlasSprite.Add("juese_datiangou", "DrawCardnew");
              s_atlasSprite.Add("juese_dayuanwang", "DrawCardnew");
              s_atlasSprite.Add("juese_dixuezhizhu", "DrawCardnew");
              s_atlasSprite.Add("juese_dujiaoshou", "DrawCardnew");
              s_atlasSprite.Add("juese_emolingzhu", "DrawCardnew");
              s_atlasSprite.Add("juese_gaoniao", "DrawCardnew");
              s_atlasSprite.Add("juese_guhuoniao", "DrawCardnew");
              s_atlasSprite.Add("juese_gushujing", "DrawCardnew");
              s_atlasSprite.Add("juese_haimonv", "DrawCardnew");
              s_atlasSprite.Add("juese_haiyao", "DrawCardnew");
              s_atlasSprite.Add("juese_huiguang", "DrawCardnew");
              s_atlasSprite.Add("juese_huojingling", "DrawCardnew");
              s_atlasSprite.Add("juese_huoyanxiemo", "DrawCardnew");
              s_atlasSprite.Add("juese_jialouluo", "DrawCardnew");
              s_atlasSprite.Add("juese_jianchihu", "DrawCardnew");
              s_atlasSprite.Add("juese_jiejinlong", "DrawCardnew");
              s_atlasSprite.Add("juese_jingang", "DrawCardnew");
              s_atlasSprite.Add("juese_jinwu", "DrawCardnew");
              s_atlasSprite.Add("juese_jiuweihu", "DrawCardnew");
              s_atlasSprite.Add("juese_juedichong", "DrawCardnew");
              s_atlasSprite.Add("juese_jueduilingdu", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_100", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_11", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_12", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_14", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_15", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_22", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_27", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_32", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_33", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_36", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_40", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_4003", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_41", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_42", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_49", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_54", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_57", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_69", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_77", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_84", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_9", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_90", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_99", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_beimian", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_bg_cheng", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_bg_hong", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_bg_lan", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_bg_lv", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_bg_zi", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_bk_zi_00", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_huang", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_huang_glow", "DrawCardnew");
              s_atlasSprite.Add("juese_kapai_suipian", "DrawCardnew");
              s_atlasSprite.Add("juese_keerboluosi", "DrawCardnew");
              s_atlasSprite.Add("juese_kexueguairen", "DrawCardnew");
              s_atlasSprite.Add("juese_kuangbaokulou", "DrawCardnew");
              s_atlasSprite.Add("juese_langren", "DrawCardnew");
              s_atlasSprite.Add("juese_lianyou", "DrawCardnew");
              s_atlasSprite.Add("juese_linghunshougezhe", "DrawCardnew");
              s_atlasSprite.Add("juese_liweitan", "DrawCardnew");
              s_atlasSprite.Add("juese_luocha", "DrawCardnew");
              s_atlasSprite.Add("juese_luoxinfu", "DrawCardnew");
              s_atlasSprite.Add("juese_maoyou", "DrawCardnew");
              s_atlasSprite.Add("juese_meidusha", "DrawCardnew");
              s_atlasSprite.Add("juese_meimo", "DrawCardnew");
              s_atlasSprite.Add("juese_mililong", "DrawCardnew");
              s_atlasSprite.Add("juese_mojiehua", "DrawCardnew");
              s_atlasSprite.Add("juese_najia", "DrawCardnew");
              s_atlasSprite.Add("juese_nvyao", "DrawCardnew");
              s_atlasSprite.Add("juese_peilidong", "DrawCardnew");
              s_atlasSprite.Add("juese_pikexi", "DrawCardnew");
              s_atlasSprite.Add("juese_sairen", "DrawCardnew");
              s_atlasSprite.Add("juese_shaluomanshe", "DrawCardnew");
              s_atlasSprite.Add("juese_shamoxie", "DrawCardnew");
              s_atlasSprite.Add("juese_shandingjuren", "DrawCardnew");
              s_atlasSprite.Add("juese_shihuaxiyi", "DrawCardnew");
              s_atlasSprite.Add("juese_shijiu", "DrawCardnew");
              s_atlasSprite.Add("juese_shishigui", "DrawCardnew");
              s_atlasSprite.Add("juese_shixianggui", "DrawCardnew");
              s_atlasSprite.Add("juese_shujing", "DrawCardnew");
              s_atlasSprite.Add("juese_waerjili", "DrawCardnew");
              s_atlasSprite.Add("juese_weier", "DrawCardnew");
              s_atlasSprite.Add("juese_weiweian", "DrawCardnew");
              s_atlasSprite.Add("juese_wutouqishi", "DrawCardnew");
              s_atlasSprite.Add("juese_wuyao", "DrawCardnew");
              s_atlasSprite.Add("juese_xianxuenvwang", "DrawCardnew");
              s_atlasSprite.Add("juese_xiaoemo", "DrawCardnew");
              s_atlasSprite.Add("juese_xingtian", "DrawCardnew");
              s_atlasSprite.Add("juese_xiwangmu", "DrawCardnew");
              s_atlasSprite.Add("juese_xixuebianfu", "DrawCardnew");
              s_atlasSprite.Add("juese_xixuegui", "DrawCardnew");
              s_atlasSprite.Add("juese_yangtouemo", "DrawCardnew");
              s_atlasSprite.Add("juese_yanmo", "DrawCardnew");
              s_atlasSprite.Add("juese_yanmonv", "DrawCardnew");
              s_atlasSprite.Add("juese_yecha", "DrawCardnew");
              s_atlasSprite.Add("juese_yongshengzhiyan", "DrawCardnew");
              s_atlasSprite.Add("juese_yuren", "DrawCardnew");
              s_atlasSprite.Add("juese_zhulong", "DrawCardnew");
              s_atlasSprite.Add("juese_ziranzhizhu", "DrawCardnew");
              s_atlasSprite.Add("xiaojingling_half", "DrawCardnew");
              s_atlasSprite.Add("chouka_bj1", "DrawCardnew_NA");
              s_atlasSprite.Add("chouka_bj2_1", "DrawCardnew_NA");
              s_atlasSprite.Add("chouka_ditu", "DrawCard_NA");
              s_atlasSprite.Add("emotion_001", "Emoji");
              s_atlasSprite.Add("emotion_002", "Emoji");
              s_atlasSprite.Add("emotion_003", "Emoji");
              s_atlasSprite.Add("emotion_004", "Emoji");
              s_atlasSprite.Add("emotion_005", "Emoji");
              s_atlasSprite.Add("emotion_006", "Emoji");
              s_atlasSprite.Add("emotion_007", "Emoji");
              s_atlasSprite.Add("emotion_008", "Emoji");
              s_atlasSprite.Add("emotion_009", "Emoji");
              s_atlasSprite.Add("emotion_010", "Emoji");
              s_atlasSprite.Add("emotion_011", "Emoji");
              s_atlasSprite.Add("emotion_012", "Emoji");
              s_atlasSprite.Add("emotion_013", "Emoji");
              s_atlasSprite.Add("emotion_014", "Emoji");
              s_atlasSprite.Add("emotion_015", "Emoji");
              s_atlasSprite.Add("emotion_016", "Emoji");
              s_atlasSprite.Add("emotion_017", "Emoji");
              s_atlasSprite.Add("emotion_018", "Emoji");
              s_atlasSprite.Add("emotion_019", "Emoji");
              s_atlasSprite.Add("emotion_020", "Emoji");
              s_atlasSprite.Add("emotion_021", "Emoji");
              s_atlasSprite.Add("emotion_022", "Emoji");
              s_atlasSprite.Add("emotion_023", "Emoji");
              s_atlasSprite.Add("emotion_024", "Emoji");
              s_atlasSprite.Add("emotion_025", "Emoji");
              s_atlasSprite.Add("emotion_026", "Emoji");
              s_atlasSprite.Add("emotion_027", "Emoji");
              s_atlasSprite.Add("emotion_028", "Emoji");
              s_atlasSprite.Add("emotion_029", "Emoji");
              s_atlasSprite.Add("emotion_030", "Emoji");
              s_atlasSprite.Add("emotion_031", "Emoji");
              s_atlasSprite.Add("emotion_032", "Emoji");
              s_atlasSprite.Add("emotion_033", "Emoji");
              s_atlasSprite.Add("emotion_034", "Emoji");
              s_atlasSprite.Add("emotion_035", "Emoji");
              s_atlasSprite.Add("emotion_036", "Emoji");
              s_atlasSprite.Add("emotion_037", "Emoji");
              s_atlasSprite.Add("emotion_038", "Emoji");
              s_atlasSprite.Add("emotion_039", "Emoji");
              s_atlasSprite.Add("emotion_040", "Emoji");
              s_atlasSprite.Add("emotion_041", "Emoji");
              s_atlasSprite.Add("emotion_042", "Emoji");
              s_atlasSprite.Add("emotion_043", "Emoji");
              s_atlasSprite.Add("emotion_044", "Emoji");
              s_atlasSprite.Add("emotion_045", "Emoji");
              s_atlasSprite.Add("emotion_046", "Emoji");
              s_atlasSprite.Add("emotion_047", "Emoji");
              s_atlasSprite.Add("emotion_048", "Emoji");
              s_atlasSprite.Add("emotion_049", "Emoji");
              s_atlasSprite.Add("emotion_050", "Emoji");
              s_atlasSprite.Add("emotion_051", "Emoji");
              s_atlasSprite.Add("emotion_052", "Emoji");
              s_atlasSprite.Add("emotion_053", "Emoji");
              s_atlasSprite.Add("emotion_054", "Emoji");
              s_atlasSprite.Add("emotion_055", "Emoji");
              s_atlasSprite.Add("emotion_056", "Emoji");
              s_atlasSprite.Add("emotion_057", "Emoji");
              s_atlasSprite.Add("emotion_058", "Emoji");
              s_atlasSprite.Add("emotion_059", "Emoji");
              s_atlasSprite.Add("emotion_060", "Emoji");
              s_atlasSprite.Add("emotion_061", "Emoji");
              s_atlasSprite.Add("emotion_062", "Emoji");
              s_atlasSprite.Add("emotion_063", "Emoji");
              s_atlasSprite.Add("emotion_064", "Emoji");
              s_atlasSprite.Add("emotion_065", "Emoji");
              s_atlasSprite.Add("emotion_066", "Emoji");
              s_atlasSprite.Add("emotion_067", "Emoji");
              s_atlasSprite.Add("emotion_068", "Emoji");
              s_atlasSprite.Add("emotion_069", "Emoji");
              s_atlasSprite.Add("emotion_070", "Emoji");
              s_atlasSprite.Add("emotion_071", "Emoji");
              s_atlasSprite.Add("emotion_072", "Emoji");
              s_atlasSprite.Add("emotion_073", "Emoji");
              s_atlasSprite.Add("emotion_074", "Emoji");
              s_atlasSprite.Add("emotion_075", "Emoji");
              s_atlasSprite.Add("emotion_076", "Emoji");
              s_atlasSprite.Add("emotion_077", "Emoji");
              s_atlasSprite.Add("emotion_078", "Emoji");
              s_atlasSprite.Add("emotion_079", "Emoji");
              s_atlasSprite.Add("emotion_080", "Emoji");
              s_atlasSprite.Add("emotion_081", "Emoji");
              s_atlasSprite.Add("emotion_082", "Emoji");
              s_atlasSprite.Add("emotion_083", "Emoji");
              s_atlasSprite.Add("emotion_084", "Emoji");
              s_atlasSprite.Add("emotion_085", "Emoji");
              s_atlasSprite.Add("emotion_086", "Emoji");
              s_atlasSprite.Add("emotion_087", "Emoji");
              s_atlasSprite.Add("emotion_088", "Emoji");
              s_atlasSprite.Add("emotion_089", "Emoji");
              s_atlasSprite.Add("emotion_090", "Emoji");
              s_atlasSprite.Add("emotion_091", "Emoji");
              s_atlasSprite.Add("emotion_092", "Emoji");
              s_atlasSprite.Add("emotion_093", "Emoji");
              s_atlasSprite.Add("emotion_094", "Emoji");
              s_atlasSprite.Add("emotion_095", "Emoji");
              s_atlasSprite.Add("emotion_096", "Emoji");
              s_atlasSprite.Add("emotion_097", "Emoji");
              s_atlasSprite.Add("emotion_098", "Emoji");
              s_atlasSprite.Add("emotion_099", "Emoji");
              s_atlasSprite.Add("emotion_100", "Emoji");
              s_atlasSprite.Add("emotion_101", "Emoji");
              s_atlasSprite.Add("emotion_102", "Emoji");
              s_atlasSprite.Add("emotion_103", "Emoji");
              s_atlasSprite.Add("emotion_104", "Emoji");
              s_atlasSprite.Add("emotion_105", "Emoji");
              s_atlasSprite.Add("emotion_106", "Emoji");
              s_atlasSprite.Add("emotion_107", "Emoji");
              s_atlasSprite.Add("emotion_108", "Emoji");
              s_atlasSprite.Add("emotion_109", "Emoji");
              s_atlasSprite.Add("emotion_110", "Emoji");
              s_atlasSprite.Add("emotion_111", "Emoji");
              s_atlasSprite.Add("emotion_112", "Emoji");
              s_atlasSprite.Add("emotion_113", "Emoji");
              s_atlasSprite.Add("emotion_114", "Emoji");
              s_atlasSprite.Add("emotion_115", "Emoji");
              s_atlasSprite.Add("emotion_116", "Emoji");
              s_atlasSprite.Add("emotion_117", "Emoji");
              s_atlasSprite.Add("emotion_118", "Emoji");
              s_atlasSprite.Add("emotion_119", "Emoji");
              s_atlasSprite.Add("emotion_120", "Emoji");
              s_atlasSprite.Add("emotion_121", "Emoji");
              s_atlasSprite.Add("emotion_122", "Emoji");
              s_atlasSprite.Add("emotion_123", "Emoji");
              s_atlasSprite.Add("beijing", "EndlessSpire");
              s_atlasSprite.Add("common_icon_wjcj", "EndlessSpire");
              s_atlasSprite.Add("huo", "EndlessSpire");
              s_atlasSprite.Add("tsdxc_di_louceng", "EndlessSpire");
              s_atlasSprite.Add("wjjt_bg_baoxiang", "EndlessSpire");
              s_atlasSprite.Add("wjjt_bg_xinxi", "EndlessSpire");
              s_atlasSprite.Add("wjjt_jiesuog_CN", "EndlessSpire");
              s_atlasSprite.Add("wjjt_jiesuog_EN", "EndlessSpire");
              s_atlasSprite.Add("wjjt_jiesuo_CN", "EndlessSpire");
              s_atlasSprite.Add("wjjt_jiesuo_EN", "EndlessSpire");
              s_atlasSprite.Add("wjjt_jindutiao01", "EndlessSpire");
              s_atlasSprite.Add("wjjt_jindutiao02", "EndlessSpire");
              s_atlasSprite.Add("wjjt_kuankaxinxi", "EndlessSpire");
              s_atlasSprite.Add("wjjt_qi", "EndlessSpire");
              s_atlasSprite.Add("wjzt_pata_diguang", "EndlessSpire");
              s_atlasSprite.Add("wjzt_pata_texiaoguang", "EndlessSpire");
              s_atlasSprite.Add("wujinzhita1", "EndlessSpire");
              s_atlasSprite.Add("wujinzhita2", "EndlessSpire");
              s_atlasSprite.Add("wujinzhita3", "EndlessSpire");
              s_atlasSprite.Add("wujinzhita4", "EndlessSpire");
              s_atlasSprite.Add("wujinzhitayoumen", "EndlessSpire");
              s_atlasSprite.Add("wujinzhitazuomen", "EndlessSpire");
              s_atlasSprite.Add("yjjt_jiesuodi", "EndlessSpire");
              s_atlasSprite.Add("wjzt1_1", "EndlessSpire_level2");
              s_atlasSprite.Add("wjzt1_2", "EndlessSpire_level2");
              s_atlasSprite.Add("wjzt1_3", "EndlessSpire_level2");
              s_atlasSprite.Add("wjzt1_6", "EndlessSpire_level2");
              s_atlasSprite.Add("wjzt1_7", "EndlessSpire_level2");
              s_atlasSprite.Add("wjzt2_1", "EndlessSpire_level3");
              s_atlasSprite.Add("wjzt2_2", "EndlessSpire_level3");
              s_atlasSprite.Add("wjzt2_3", "EndlessSpire_level3");
              s_atlasSprite.Add("wjzt2_4", "EndlessSpire_level3");
              s_atlasSprite.Add("wjzt2_5", "EndlessSpire_level3");
              s_atlasSprite.Add("wjzt2_men1", "EndlessSpire_level3");
              s_atlasSprite.Add("wjzt2_men2", "EndlessSpire_level3");
              s_atlasSprite.Add("wujinzhitabeijing2", "EndlessSpire_NA");
              s_atlasSprite.Add("common_bossjindu", "EnemyIntrusion");
              s_atlasSprite.Add("common_bossjinduguang", "EnemyIntrusion");
              s_atlasSprite.Add("icon_baoxiang_waidi", "EnemyIntrusion");
              s_atlasSprite.Add("ui_textures_01", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_di_heise", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_di_paihang", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_di_wode", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_fenshen_cheng", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_fenshen_hong", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_fenshen_lan", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_fenshen_lv", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_fenshen_zi", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_icon_chutou", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_icon_jian", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_icon_jingying", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_icon_putong", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_touxiangkuang_jingying", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_touxiangkuang_putong", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_wodedi", "EnemyIntrusion");
              s_atlasSprite.Add("wdrq_bg", "EnemyIntrusion_NA");
              s_atlasSprite.Add("wdrq_bg1", "EnemyIntrusion_NA");
              s_atlasSprite.Add("zhuxian_npc_bingying", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_cunzhang", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_diaochayuan", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_fentoufa", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_hai", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_haimonv", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_huaishen", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_kai", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_keerboluosi", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_langren", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_meiddelien", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_meidusha", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_meila", "Episode_1");
              s_atlasSprite.Add("zhuxian_npc_meili", "Episode_1");
              s_atlasSprite.Add("zhulong_half", "Episode_10");
              s_atlasSprite.Add("zhuxian_npc_muguanglingzhu", "Episode_2");
              s_atlasSprite.Add("zhuxian_npc_nuoaier", "Episode_2");
              s_atlasSprite.Add("zhuxian_npc_nvtongxue", "Episode_2");
              s_atlasSprite.Add("zhuxian_npc_nvyao", "Episode_2");
              s_atlasSprite.Add("zhuxian_npc_shaluogongzhu", "Episode_2");
              s_atlasSprite.Add("zhuxian_npc_shanlingjuren", "Episode_2");
              s_atlasSprite.Add("zhuxian_npc_anubisi", "Episode_3");
              s_atlasSprite.Add("zhuxian_npc_baqidashe", "Episode_3");
              s_atlasSprite.Add("zhuxian_npc_shihuaxiyi", "Episode_3");
              s_atlasSprite.Add("zhuxian_npc_shishigui", "Episode_3");
              s_atlasSprite.Add("chaqu_juqing_fuqindexinjian", "Episode_8");
              s_atlasSprite.Add("baoshi_cheng_1", "Equipment");
              s_atlasSprite.Add("baoshi_cheng_2", "Equipment");
              s_atlasSprite.Add("baoshi_cheng_3", "Equipment");
              s_atlasSprite.Add("baoshi_cheng_4", "Equipment");
              s_atlasSprite.Add("baoshi_cheng_5", "Equipment");
              s_atlasSprite.Add("baoshi_di_tongyong", "Equipment");
              s_atlasSprite.Add("baoshi_hong_1", "Equipment");
              s_atlasSprite.Add("baoshi_hong_2", "Equipment");
              s_atlasSprite.Add("baoshi_hong_3", "Equipment");
              s_atlasSprite.Add("baoshi_hong_4", "Equipment");
              s_atlasSprite.Add("baoshi_hong_5", "Equipment");
              s_atlasSprite.Add("baoshi_lan_1", "Equipment");
              s_atlasSprite.Add("baoshi_lan_2", "Equipment");
              s_atlasSprite.Add("baoshi_lan_3", "Equipment");
              s_atlasSprite.Add("baoshi_lan_4", "Equipment");
              s_atlasSprite.Add("baoshi_lan_5", "Equipment");
              s_atlasSprite.Add("baoshi_lv_1", "Equipment");
              s_atlasSprite.Add("baoshi_lv_2", "Equipment");
              s_atlasSprite.Add("baoshi_lv_3", "Equipment");
              s_atlasSprite.Add("baoshi_lv_4", "Equipment");
              s_atlasSprite.Add("baoshi_lv_5", "Equipment");
              s_atlasSprite.Add("baoshi_y_cheng", "Equipment");
              s_atlasSprite.Add("baoshi_y_hong", "Equipment");
              s_atlasSprite.Add("baoshi_y_lan", "Equipment");
              s_atlasSprite.Add("baoshi_y_lv", "Equipment");
              s_atlasSprite.Add("baoshi_y_zi", "Equipment");
              s_atlasSprite.Add("baoshi_zi_1", "Equipment");
              s_atlasSprite.Add("baoshi_zi_2", "Equipment");
              s_atlasSprite.Add("baoshi_zi_3", "Equipment");
              s_atlasSprite.Add("baoshi_zi_4", "Equipment");
              s_atlasSprite.Add("baoshi_zi_5", "Equipment");
              s_atlasSprite.Add("common_jianqu", "Equipment");
              s_atlasSprite.Add("cw_baoshi_yeka2", "Equipment");
              s_atlasSprite.Add("moling_tpcg_bg", "Equipment");
              s_atlasSprite.Add("moling_tpcg_cibang", "Equipment");
              s_atlasSprite.Add("moling_tpcg_CN", "Equipment");
              s_atlasSprite.Add("moling_tpcg_EN", "Equipment");
              s_atlasSprite.Add("moling_tpcg_guangxiao", "Equipment");
              s_atlasSprite.Add("rune_di_bai_1", "Equipment");
              s_atlasSprite.Add("rune_di_bai_2", "Equipment");
              s_atlasSprite.Add("rune_di_bai_3", "Equipment");
              s_atlasSprite.Add("rune_di_bai_4", "Equipment");
              s_atlasSprite.Add("rune_di_cheng_1", "Equipment");
              s_atlasSprite.Add("rune_di_cheng_2", "Equipment");
              s_atlasSprite.Add("rune_di_cheng_3", "Equipment");
              s_atlasSprite.Add("rune_di_cheng_4", "Equipment");
              s_atlasSprite.Add("rune_di_hong_1", "Equipment");
              s_atlasSprite.Add("rune_di_hong_2", "Equipment");
              s_atlasSprite.Add("rune_di_hong_3", "Equipment");
              s_atlasSprite.Add("rune_di_hong_4", "Equipment");
              s_atlasSprite.Add("rune_di_lan_1", "Equipment");
              s_atlasSprite.Add("rune_di_lan_2", "Equipment");
              s_atlasSprite.Add("rune_di_lan_3", "Equipment");
              s_atlasSprite.Add("rune_di_lan_4", "Equipment");
              s_atlasSprite.Add("rune_di_lv_1", "Equipment");
              s_atlasSprite.Add("rune_di_lv_2", "Equipment");
              s_atlasSprite.Add("rune_di_lv_3", "Equipment");
              s_atlasSprite.Add("rune_di_lv_4", "Equipment");
              s_atlasSprite.Add("rune_di_zi_1", "Equipment");
              s_atlasSprite.Add("rune_di_zi_2", "Equipment");
              s_atlasSprite.Add("rune_di_zi_3", "Equipment");
              s_atlasSprite.Add("rune_di_zi_4", "Equipment");
              s_atlasSprite.Add("rune_tu_baolie", "Equipment");
              s_atlasSprite.Add("rune_tu_gongming", "Equipment");
              s_atlasSprite.Add("rune_tu_huifu", "Equipment");
              s_atlasSprite.Add("rune_tu_juxiang", "Equipment");
              s_atlasSprite.Add("rune_tu_qianggong", "Equipment");
              s_atlasSprite.Add("rune_tu_shouhu", "Equipment");
              s_atlasSprite.Add("rune_tu_xuemai", "Equipment");
              s_atlasSprite.Add("rune_tu_yingzhe", "Equipment");
              s_atlasSprite.Add("rune_tu_zhanchui", "Equipment");
              s_atlasSprite.Add("rune_tu_zhanhun", "Equipment");
              s_atlasSprite.Add("rune_tu_zhuanzhu", "Equipment");
              s_atlasSprite.Add("tab_xing", "Equipment");
              s_atlasSprite.Add("tab_xing_xz", "Equipment");
              s_atlasSprite.Add("wuqi_bg_biaoti", "Equipment");
              s_atlasSprite.Add("zhufu_chenggongdi", "Equipment");
              s_atlasSprite.Add("zhufu_pingji_a", "Equipment");
              s_atlasSprite.Add("zhufu_pingji_b", "Equipment");
              s_atlasSprite.Add("zhufu_pingji_c", "Equipment");
              s_atlasSprite.Add("zhufu_pingji_d", "Equipment");
              s_atlasSprite.Add("zhufu_pingji_e", "Equipment");
              s_atlasSprite.Add("zhufu_pingji_f", "Equipment");
              s_atlasSprite.Add("zhufu_pingji_s", "Equipment");
              s_atlasSprite.Add("common_wuqi_bg", "Equipment_NA");
              s_atlasSprite.Add("common_bg_wenzikuang", "Farm");
              s_atlasSprite.Add("common_icon_re", "Farm");
              s_atlasSprite.Add("common_icon_shouchang", "Farm");
              s_atlasSprite.Add("common_icon_shouchang2", "Farm");
              s_atlasSprite.Add("common_mjkq_wenhao", "Farm");
              s_atlasSprite.Add("mjkq_bg_jiantou", "Farm");
              s_atlasSprite.Add("mjkq_bg_yuan", "Farm");
              s_atlasSprite.Add("mjkq_sc_dian", "Farm");
              s_atlasSprite.Add("mjkq_xz_daoju", "Farm");
              s_atlasSprite.Add("gongxun_di", "FeatView");
              s_atlasSprite.Add("gongxun_icon_huodong1", "FeatView");
              s_atlasSprite.Add("gongxun_icon_huodong2", "FeatView");
              s_atlasSprite.Add("gongxun_icon_wujinjianta1", "FeatView");
              s_atlasSprite.Add("gongxun_icon_wujinjianta2", "FeatView");
              s_atlasSprite.Add("gongxun_icon_xukongmijin1", "FeatView");
              s_atlasSprite.Add("gongxun_icon_xukongmijin2", "FeatView");
              s_atlasSprite.Add("gongxun_jianglidi", "FeatView");
              s_atlasSprite.Add("gongxun_jindudi", "FeatView");
              s_atlasSprite.Add("gongxun_jindudi_2", "FeatView");
              s_atlasSprite.Add("gongxun_jindushu", "FeatView");
              s_atlasSprite.Add("gongxun_jindu_2", "FeatView");
              s_atlasSprite.Add("gongxun_xiaobiaoti", "FeatView");
              s_atlasSprite.Add("common_di_biaoti2", "FestivalBossView");
              s_atlasSprite.Add("fhj_baoxiang", "FestivalBossView");
              s_atlasSprite.Add("fhj_bg_baoxiang", "FestivalBossView");
              s_atlasSprite.Add("fhj_bg_paihang", "FestivalBossView");
              s_atlasSprite.Add("fhj_bg_shangdianID", "FestivalBossView");
              s_atlasSprite.Add("fhj_biaoti_EN", "FestivalBossView");
              s_atlasSprite.Add("fhj_caidai1", "FestivalBossView");
              s_atlasSprite.Add("fhj_caidai2", "FestivalBossView");
              s_atlasSprite.Add("fhj_dan_1", "FestivalBossView");
              s_atlasSprite.Add("fhj_dan_1_an", "FestivalBossView");
              s_atlasSprite.Add("fhj_dan_2", "FestivalBossView");
              s_atlasSprite.Add("fhj_dan_2_an", "FestivalBossView");
              s_atlasSprite.Add("fhj_dan_3", "FestivalBossView");
              s_atlasSprite.Add("fhj_dan_3_an", "FestivalBossView");
              s_atlasSprite.Add("fhj_di_cishu", "FestivalBossView");
              s_atlasSprite.Add("fhj_di_fuhuotu", "FestivalBossView");
              s_atlasSprite.Add("fhj_icon_fenxiang", "FestivalBossView");
              s_atlasSprite.Add("mrcz_di_jindutiao", "FestivalBossView");
              s_atlasSprite.Add("mwsl_icon_gou", "FestivalBossView");
              s_atlasSprite.Add("zxcg_di_guanqiashu", "FestivalBossView");
              s_atlasSprite.Add("circle", "Fight");
              s_atlasSprite.Add("ring", "Fight");
              s_atlasSprite.Add("square", "Fight");
              s_atlasSprite.Add("zhandou_fanwei_hongse", "Fight");
              s_atlasSprite.Add("zhandou_fanwei_lvse", "Fight");
              s_atlasSprite.Add("zhandou_jinengquan_nei", "Fight");
              s_atlasSprite.Add("zhandou_jinengquan_wai", "Fight");
              s_atlasSprite.Add("zhandou_juesequan", "Fight");
              s_atlasSprite.Add("zhandou_shadow", "Fight");
              s_atlasSprite.Add("sc_leichong_CN", "FirstPayView");
              s_atlasSprite.Add("sc_leichong_EN", "FirstPayView");
              s_atlasSprite.Add("sc_shouchong_CN", "FirstPayView");
              s_atlasSprite.Add("sc_shouchong_EN", "FirstPayView");
              s_atlasSprite.Add("shouchong_bg", "FirstPayView");
              s_atlasSprite.Add("shouchong_chaozhi_CN", "FirstPayView");
              s_atlasSprite.Add("shouchong_chaozhi_EN", "FirstPayView");
              s_atlasSprite.Add("shouchong_gaojishisiji_CN", "FirstPayView");
              s_atlasSprite.Add("shouchong_gaojishisiji_EN", "FirstPayView");
              s_atlasSprite.Add("shouchong_guangxiao", "FirstPayView");
              s_atlasSprite.Add("shouchong_huawen", "FirstPayView");
              s_atlasSprite.Add("shouchong_jiangli_bg", "FirstPayView");
              s_atlasSprite.Add("shouchong_juese", "FirstPayView");
              s_atlasSprite.Add("shouchong_tab_1", "FirstPayView");
              s_atlasSprite.Add("shouchong_tab_2", "FirstPayView");
              s_atlasSprite.Add("shouchong_tab_bg", "FirstPayView");
              s_atlasSprite.Add("shouchong_xianxue_CN", "FirstPayView");
              s_atlasSprite.Add("shouchong_xianxue_EN", "FirstPayView");
              s_atlasSprite.Add("shouchong_xinxi_bg1", "FirstPayView");
              s_atlasSprite.Add("shouchong_xinxi_bg2", "FirstPayView");
              s_atlasSprite.Add("dazao_baoshidi", "Forge");
              s_atlasSprite.Add("dazao_mb", "Forge");
              s_atlasSprite.Add("common_button_sousuo", "FriendView");
              s_atlasSprite.Add("hylb_button_biaoqing", "FriendView");
              s_atlasSprite.Add("hylb_di_jinrishu", "FriendView");
              s_atlasSprite.Add("hylb_di_liebiaodi", "FriendView");
              s_atlasSprite.Add("hylb_di_liebiaodi_xuanzhong", "FriendView");
              s_atlasSprite.Add("hylb_icon_huizeng", "FriendView");
              s_atlasSprite.Add("hylb_icon_kelingqu", "FriendView");
              s_atlasSprite.Add("hylb_icon_kezengsong", "FriendView");
              s_atlasSprite.Add("hylb_icon_youqingdian", "FriendView");
              s_atlasSprite.Add("hy_anniudi", "FriendView");
              s_atlasSprite.Add("hy_icon_jiahaoyou", "FriendView");
              s_atlasSprite.Add("hy_icon_jiahaoyou2", "FriendView");
              s_atlasSprite.Add("hy_icon_jujue", "FriendView");
              s_atlasSprite.Add("hy_icon_jujue2", "FriendView");
              s_atlasSprite.Add("hy_icon_tongyi", "FriendView");
              s_atlasSprite.Add("hy_icon_tongyi2", "FriendView");
              s_atlasSprite.Add("liebiao2_mz_CN", "FriendView");
              s_atlasSprite.Add("liebiao2_mz_EN", "FriendView");
              s_atlasSprite.Add("liebiao_mz_CN", "FriendView");
              s_atlasSprite.Add("liebiao_mz_EN", "FriendView");
              s_atlasSprite.Add("shenqing2_mz_CN", "FriendView");
              s_atlasSprite.Add("shenqing2_mz_EN", "FriendView");
              s_atlasSprite.Add("shenqing_mz_CN", "FriendView");
              s_atlasSprite.Add("shenqing_mz_EN", "FriendView");
              s_atlasSprite.Add("tuijian2_mz_CN", "FriendView");
              s_atlasSprite.Add("tuijian2_mz_EN", "FriendView");
              s_atlasSprite.Add("tuijian_mz_CN", "FriendView");
              s_atlasSprite.Add("tuijian_mz_EN", "FriendView");
              s_atlasSprite.Add("fengbaozhita", "FunctionExploreView");
              s_atlasSprite.Add("qiyuezheshilian", "FunctionExploreView");
              s_atlasSprite.Add("xukongmijing", "FunctionExploreView");
              s_atlasSprite.Add("yuanguyiji", "FunctionExploreView");
              s_atlasSprite.Add("yunwu", "FunctionExploreView");
              s_atlasSprite.Add("txbeijing", "FunctionExploreView_NA");
              s_atlasSprite.Add("czgj_di_wupin", "FunctionUnlock");
              s_atlasSprite.Add("czgj_di_wupin_xuanzhong", "FunctionUnlock");
              s_atlasSprite.Add("czgj_gongnengjiesuo_CN", "FunctionUnlock");
              s_atlasSprite.Add("czgj_gongnengjiesuo_EN", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_caidai1", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_caidai2", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_di_1", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_di_2", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_di_3", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_di_4", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_hudie1", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_hudie2", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_hudie3", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_ren_1", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_sui1", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_sui2", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_sui3", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_sui4", "FunctionUnlock");
              s_atlasSprite.Add("czgj_jiesuo_sui5", "FunctionUnlock");
              s_atlasSprite.Add("ryzl_faguang", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_jinbi_big", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_jingcaichenggong_CN", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_jingcaichenggong_EN", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_jingcaishibai_CN", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_jingcaishibai_EN", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_pingju_light", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_pingju_top", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_shibai_bg", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_shibai_fllow", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_shibai_light", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_shibai_top", "GloryBettingNoticeView");
              s_atlasSprite.Add("ryzl_di", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_dianfengjingji_CN", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_dianfengjingji_EN", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_di_2", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_piao_1", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_piao_2", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_piao_3", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_piao_5", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_piao_6", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_piao_7", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_ren1", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_ren2", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_ren3", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_rongyaozhilu_CN", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_rongyaozhilu_EN", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_shijiandi", "GloryRoadAdView");
              s_atlasSprite.Add("ryzl_button_wxuanz", "GloryRoadView");
              s_atlasSprite.Add("ryzl_button_xuanz", "GloryRoadView");
              s_atlasSprite.Add("ryzl_button_zuo", "GloryRoadView");
              s_atlasSprite.Add("ryzl_diyi", "GloryRoadView");
              s_atlasSprite.Add("ryzl_diyim", "GloryRoadView");
              s_atlasSprite.Add("ryzl_diyiming_jiangbei", "GloryRoadView");
              s_atlasSprite.Add("ryzl_icon_xinxi", "GloryRoadView");
              s_atlasSprite.Add("ryzl_icon_zhichi", "GloryRoadView");
              s_atlasSprite.Add("ryzl_jingcai_hong", "GloryRoadView");
              s_atlasSprite.Add("ryzl_jingcai_lan", "GloryRoadView");
              s_atlasSprite.Add("ryzl_jingcai_vsdi", "GloryRoadView");
              s_atlasSprite.Add("ryzl_jingcai_vs_CN", "GloryRoadView");
              s_atlasSprite.Add("ryzl_jingcai_vs_EN", "GloryRoadView");
              s_atlasSprite.Add("ryzl_jingji_zhongxin", "GloryRoadView");
              s_atlasSprite.Add("ryzl_mingzidi", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_1", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_2", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_3", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_4", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_CN", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_EN", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_shuomingdi", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_shuzi4", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_shuzi5", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_shuzi6", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_shuzi7", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_shuzi8", "GloryRoadView");
              s_atlasSprite.Add("ryzl_rongyaobang_zhuangtaidi", "GloryRoadView");
              s_atlasSprite.Add("ryzl_xiaotanchuang", "GloryRoadView");
              s_atlasSprite.Add("ryzl_xuanzhongguang", "GloryRoadView");
              s_atlasSprite.Add("ryzl_zhuangshi", "GloryRoadView");
              s_atlasSprite.Add("ryzl_bg", "GloryRoadView_NA");
              s_atlasSprite.Add("ryzl_jingji_bg", "GloryRoadView_NA");
              s_atlasSprite.Add("leitai_djb_di", "GodOfWarList");
              s_atlasSprite.Add("leitai_djb_di0", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_tp_di", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_0", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_1", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_2", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_3", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_4", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_5", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_6", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_7", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_8", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_9", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_ls_CN", "GodOfWarList");
              s_atlasSprite.Add("leitai_lsb_wz_ls_EN", "GodOfWarList");
              s_atlasSprite.Add("zsb_bg_kouhao", "GodOfWarList");
              s_atlasSprite.Add("zsb_bg_rukou", "GodOfWarList");
              s_atlasSprite.Add("zsb_btn1", "GodOfWarList");
              s_atlasSprite.Add("zsb_btn2", "GodOfWarList");
              s_atlasSprite.Add("zsb_btn3", "GodOfWarList");
              s_atlasSprite.Add("zsb_cj_rukou", "GodOfWarList");
              s_atlasSprite.Add("zsb_bg_new", "GodOfWarList_NA");
              s_atlasSprite.Add("czgj_songchouka_CN", "GrowthTrack");
              s_atlasSprite.Add("czgj_songchouka_EN", "GrowthTrack");
              s_atlasSprite.Add("czgj_songmoshi_CN", "GrowthTrack");
              s_atlasSprite.Add("czgj_songmoshi_EN", "GrowthTrack");
              s_atlasSprite.Add("common_morentouxk", "HeadBorder");
              s_atlasSprite.Add("common_touxk_baiyin", "HeadBorder");
              s_atlasSprite.Add("common_touxk_bojin", "HeadBorder");
              s_atlasSprite.Add("common_touxk_huangjin", "HeadBorder");
              s_atlasSprite.Add("common_touxk_qingtong", "HeadBorder");
              s_atlasSprite.Add("common_touxk_wangzhe", "HeadBorder");
              s_atlasSprite.Add("common_touxk_wangzhep", "HeadBorder");
              s_atlasSprite.Add("common_touxk_zuanshi", "HeadBorder");
              s_atlasSprite.Add("common_viptouxk_1", "HeadBorder");
              s_atlasSprite.Add("common_viptouxk_2", "HeadBorder");
              s_atlasSprite.Add("common_viptouxk_3", "HeadBorder");
              s_atlasSprite.Add("common_viptouxk_4", "HeadBorder");
              s_atlasSprite.Add("common_yuanzhengtx", "HeadBorder");
              s_atlasSprite.Add("daochang_touxiangkuang", "HeadBorder");
              s_atlasSprite.Add("daochang_touxiangkuang2", "HeadBorder");
              s_atlasSprite.Add("head_1000", "HeadBorder");
              s_atlasSprite.Add("head_1001", "HeadBorder");
              s_atlasSprite.Add("head_1002", "HeadBorder");
              s_atlasSprite.Add("head_1003", "HeadBorder");
              s_atlasSprite.Add("head_1004", "HeadBorder");
              s_atlasSprite.Add("head_1005", "HeadBorder");
              s_atlasSprite.Add("head_1006", "HeadBorder");
              s_atlasSprite.Add("head_1007", "HeadBorder");
              s_atlasSprite.Add("head_1008", "HeadBorder");
              s_atlasSprite.Add("head_1009", "HeadBorder");
              s_atlasSprite.Add("head_1010", "HeadBorder");
              s_atlasSprite.Add("head_1011", "HeadBorder");
              s_atlasSprite.Add("head_1012", "HeadBorder");
              s_atlasSprite.Add("head_1013", "HeadBorder");
              s_atlasSprite.Add("head_1014", "HeadBorder");
              s_atlasSprite.Add("head_1015", "HeadBorder");
              s_atlasSprite.Add("head_1016", "HeadBorder");
              s_atlasSprite.Add("head_1017", "HeadBorder");
              s_atlasSprite.Add("head_1018", "HeadBorder");
              s_atlasSprite.Add("head_2000", "HeadBorder");
              s_atlasSprite.Add("head_20001", "HeadBorder");
              s_atlasSprite.Add("head_20002", "HeadBorder");
              s_atlasSprite.Add("head_2001", "HeadBorder");
              s_atlasSprite.Add("head_2002", "HeadBorder");
              s_atlasSprite.Add("head_2003", "HeadBorder");
              s_atlasSprite.Add("head_2004", "HeadBorder");
              s_atlasSprite.Add("head_2005", "HeadBorder");
              s_atlasSprite.Add("head_2006", "HeadBorder");
              s_atlasSprite.Add("head_2007", "HeadBorder");
              s_atlasSprite.Add("head_2008", "HeadBorder");
              s_atlasSprite.Add("head_2009", "HeadBorder");
              s_atlasSprite.Add("head_2010", "HeadBorder");
              s_atlasSprite.Add("head_2011", "HeadBorder");
              s_atlasSprite.Add("head_2012", "HeadBorder");
              s_atlasSprite.Add("head_2013", "HeadBorder");
              s_atlasSprite.Add("head_2014", "HeadBorder");
              s_atlasSprite.Add("head_2015", "HeadBorder");
              s_atlasSprite.Add("head_2016", "HeadBorder");
              s_atlasSprite.Add("head_2017", "HeadBorder");
              s_atlasSprite.Add("head_2018", "HeadBorder");
              s_atlasSprite.Add("head_2019", "HeadBorder");
              s_atlasSprite.Add("head_3000", "HeadBorder");
              s_atlasSprite.Add("head_3001", "HeadBorder");
              s_atlasSprite.Add("head_3002", "HeadBorder");
              s_atlasSprite.Add("head_3003", "HeadBorder");
              s_atlasSprite.Add("head_3004", "HeadBorder");
              s_atlasSprite.Add("head_3005", "HeadBorder");
              s_atlasSprite.Add("head_3006", "HeadBorder");
              s_atlasSprite.Add("head_3007", "HeadBorder");
              s_atlasSprite.Add("head_3008", "HeadBorder");
              s_atlasSprite.Add("head_3009", "HeadBorder");
              s_atlasSprite.Add("head_3010", "HeadBorder");
              s_atlasSprite.Add("head_3011", "HeadBorder");
              s_atlasSprite.Add("head_3012", "HeadBorder");
              s_atlasSprite.Add("head_3013", "HeadBorder");
              s_atlasSprite.Add("head_3014", "HeadBorder");
              s_atlasSprite.Add("head_3015", "HeadBorder");
              s_atlasSprite.Add("head_3016", "HeadBorder");
              s_atlasSprite.Add("head_3017", "HeadBorder");
              s_atlasSprite.Add("head_3018", "HeadBorder");
              s_atlasSprite.Add("head_3019", "HeadBorder");
              s_atlasSprite.Add("head_3020", "HeadBorder");
              s_atlasSprite.Add("head_3021", "HeadBorder");
              s_atlasSprite.Add("head_4000", "HeadBorder");
              s_atlasSprite.Add("head_4001", "HeadBorder");
              s_atlasSprite.Add("head_4002", "HeadBorder");
              s_atlasSprite.Add("head_4003", "HeadBorder");
              s_atlasSprite.Add("head_4004", "HeadBorder");
              s_atlasSprite.Add("head_4005", "HeadBorder");
              s_atlasSprite.Add("head_4006", "HeadBorder");
              s_atlasSprite.Add("head_4007", "HeadBorder");
              s_atlasSprite.Add("head_4008", "HeadBorder");
              s_atlasSprite.Add("head_4009", "HeadBorder");
              s_atlasSprite.Add("head_4010", "HeadBorder");
              s_atlasSprite.Add("head_4011", "HeadBorder");
              s_atlasSprite.Add("head_4012", "HeadBorder");
              s_atlasSprite.Add("head_4013", "HeadBorder");
              s_atlasSprite.Add("head_4014", "HeadBorder");
              s_atlasSprite.Add("head_4015", "HeadBorder");
              s_atlasSprite.Add("head_4016", "HeadBorder");
              s_atlasSprite.Add("head_4017", "HeadBorder");
              s_atlasSprite.Add("head_4018", "HeadBorder");
              s_atlasSprite.Add("head_4019", "HeadBorder");
              s_atlasSprite.Add("head_4020", "HeadBorder");
              s_atlasSprite.Add("head_4021", "HeadBorder");
              s_atlasSprite.Add("head_4022", "HeadBorder");
              s_atlasSprite.Add("head_4023", "HeadBorder");
              s_atlasSprite.Add("head_4024", "HeadBorder");
              s_atlasSprite.Add("head_4025", "HeadBorder");
              s_atlasSprite.Add("head_4026", "HeadBorder");
              s_atlasSprite.Add("head_4027", "HeadBorder");
              s_atlasSprite.Add("head_4028", "HeadBorder");
              s_atlasSprite.Add("head_4029", "HeadBorder");
              s_atlasSprite.Add("head_4030", "HeadBorder");
              s_atlasSprite.Add("head_4031", "HeadBorder");
              s_atlasSprite.Add("head_4032", "HeadBorder");
              s_atlasSprite.Add("head_4033", "HeadBorder");
              s_atlasSprite.Add("head_4034", "HeadBorder");
              s_atlasSprite.Add("head_4035", "HeadBorder");
              s_atlasSprite.Add("head_4036", "HeadBorder");
              s_atlasSprite.Add("head_4037", "HeadBorder");
              s_atlasSprite.Add("head_4038", "HeadBorder");
              s_atlasSprite.Add("head_4039", "HeadBorder");
              s_atlasSprite.Add("head_4040", "HeadBorder");
              s_atlasSprite.Add("head_4041", "HeadBorder");
              s_atlasSprite.Add("head_4042", "HeadBorder");
              s_atlasSprite.Add("head_5001", "HeadBorder");
              s_atlasSprite.Add("juexing_head_anying", "HeadBorder");
              s_atlasSprite.Add("juexing_head_baqidashe", "HeadBorder");
              s_atlasSprite.Add("juexing_head_beixi", "HeadBorder");
              s_atlasSprite.Add("juexing_head_chuangshi", "HeadBorder");
              s_atlasSprite.Add("juexing_head_dayuanwang", "HeadBorder");
              s_atlasSprite.Add("juexing_head_jingang", "HeadBorder");
              s_atlasSprite.Add("juexing_head_jiuwei", "HeadBorder");
              s_atlasSprite.Add("juexing_head_jueduilingdu", "HeadBorder");
              s_atlasSprite.Add("juexing_head_linghun", "HeadBorder");
              s_atlasSprite.Add("juexing_head_meidusha", "HeadBorder");
              s_atlasSprite.Add("juexing_head_mojiehua", "HeadBorder");
              s_atlasSprite.Add("juexing_head_munaiyi", "HeadBorder");
              s_atlasSprite.Add("juexing_head_sairen", "HeadBorder");
              s_atlasSprite.Add("juexing_head_shuangjuren", "HeadBorder");
              s_atlasSprite.Add("juexing_head_waerjili", "HeadBorder");
              s_atlasSprite.Add("juexing_head_weier", "HeadBorder");
              s_atlasSprite.Add("juexing_head_weiweian", "HeadBorder");
              s_atlasSprite.Add("juexing_head_wutou", "HeadBorder");
              s_atlasSprite.Add("juexing_head_xingtian", "HeadBorder");
              s_atlasSprite.Add("juexing_head_xiwangmu", "HeadBorder");
              s_atlasSprite.Add("juexing_head_xixue", "HeadBorder");
              s_atlasSprite.Add("juexing_head_yongsheng", "HeadBorder");
              s_atlasSprite.Add("juexing_head_zhulong", "HeadBorder");
              s_atlasSprite.Add("juexing_head_ziranzhizhu", "HeadBorder");
              s_atlasSprite.Add("zjm_touxiangkuang_di", "HeadBorder");
              s_atlasSprite.Add("ryq_changshi_1", "HonorWallView");
              s_atlasSprite.Add("ryq_changshi_2", "HonorWallView");
              s_atlasSprite.Add("ryq_kuafu_1", "HonorWallView");
              s_atlasSprite.Add("ryq_kuafu_2", "HonorWallView");
              s_atlasSprite.Add("ryq_paihang_1", "HonorWallView");
              s_atlasSprite.Add("ryq_paihang_2", "HonorWallView");
              s_atlasSprite.Add("ryq_paihang_3", "HonorWallView");
              s_atlasSprite.Add("ryq_paihang_4", "HonorWallView");
              s_atlasSprite.Add("ryq_paihang_5", "HonorWallView");
              s_atlasSprite.Add("ryq_paihang_6", "HonorWallView");
              s_atlasSprite.Add("ryq_paihang_diyi", "HonorWallView");
              s_atlasSprite.Add("ryq_saiji_1", "HonorWallView");
              s_atlasSprite.Add("ryq_saiji_2", "HonorWallView");
              s_atlasSprite.Add("ryq_yuweiyidai", "HonorWallView");
              s_atlasSprite.Add("djbZ_bg", "InsufficientLevelView");
              s_atlasSprite.Add("djbZ_bg_icon", "InsufficientLevelView");
              s_atlasSprite.Add("djbZ_icon_daoju", "InsufficientLevelView");
              s_atlasSprite.Add("icon_guaji1", "InsufficientLevelView");
              s_atlasSprite.Add("icon_guaji2", "InsufficientLevelView");
              s_atlasSprite.Add("hqtj_beibao", "InsufficientView");
              s_atlasSprite.Add("hqtj_bossta", "InsufficientView");
              s_atlasSprite.Add("hqtj_chengzhangjijin", "InsufficientView");
              s_atlasSprite.Add("hqtj_chongzhi", "InsufficientView");
              s_atlasSprite.Add("hqtj_chouka", "InsufficientView");
              s_atlasSprite.Add("hqtj_fuwen", "InsufficientView");
              s_atlasSprite.Add("hqtj_haoyou", "InsufficientView");
              s_atlasSprite.Add("hqtj_jinbiduihuan", "InsufficientView");
              s_atlasSprite.Add("hqtj_jingjichang", "InsufficientView");
              s_atlasSprite.Add("hqtj_juexing", "InsufficientView");
              s_atlasSprite.Add("hqtj_kuangqu", "InsufficientView");
              s_atlasSprite.Add("hqtj_libao", "InsufficientView");
              s_atlasSprite.Add("hqtj_meirirenwu", "InsufficientView");
              s_atlasSprite.Add("hqtj_mijing", "InsufficientView");
              s_atlasSprite.Add("hqtj_miwusenlin", "InsufficientView");
              s_atlasSprite.Add("hqtj_qiandao", "InsufficientView");
              s_atlasSprite.Add("hqtj_qirimubiao", "InsufficientView");
              s_atlasSprite.Add("hqtj_qiyue", "InsufficientView");
              s_atlasSprite.Add("hqtj_shangdian", "InsufficientView");
              s_atlasSprite.Add("hqtj_suipian", "InsufficientView");
              s_atlasSprite.Add("hqtj_vip", "InsufficientView");
              s_atlasSprite.Add("hqtj_waidiruqin", "InsufficientView");
              s_atlasSprite.Add("hqtj_wujinjianta", "InsufficientView");
              s_atlasSprite.Add("hqtj_xuanshangdating", "InsufficientView");
              s_atlasSprite.Add("hqtj_yongqishilian", "InsufficientView");
              s_atlasSprite.Add("hqtj_yuanguzhaohuan", "InsufficientView");
              s_atlasSprite.Add("hqtj_zhuxian", "InsufficientView");
              s_atlasSprite.Add("hqtj_ziyuanfuben", "InsufficientView");
              s_atlasSprite.Add("xsyd_gongxihuode_CN", "IntroEffectView");
              s_atlasSprite.Add("xsyd_gongxihuode_EN", "IntroEffectView");
              s_atlasSprite.Add("xsyd_gongxihuode_guang_CN", "IntroEffectView");
              s_atlasSprite.Add("xsyd_gongxihuode_guang_EN", "IntroEffectView");
              s_atlasSprite.Add("xsyd_guang", "IntroEffectView");
              s_atlasSprite.Add("xsyd_guang_xiaguang", "IntroEffectView");
              s_atlasSprite.Add("yindao_chuizi_1", "IntroEffectView");
              s_atlasSprite.Add("yindao_chuizi_2", "IntroEffectView");
              s_atlasSprite.Add("yindao_chuizi_3", "IntroEffectView");
              s_atlasSprite.Add("yindao_chuizi_4", "IntroEffectView");
              s_atlasSprite.Add("yindao_chuizi_5", "IntroEffectView");
              s_atlasSprite.Add("yindao_chuizi_6", "IntroEffectView");
              s_atlasSprite.Add("yindao_chuizi_7", "IntroEffectView");
              s_atlasSprite.Add("yindao_chuizi_8", "IntroEffectView");
              s_atlasSprite.Add("amber", "Item");
              s_atlasSprite.Add("amethyst", "Item");
              s_atlasSprite.Add("Beryl", "Item");
              s_atlasSprite.Add("bx_juexing_cj", "Item");
              s_atlasSprite.Add("bx_juexing_gj", "Item");
              s_atlasSprite.Add("bx_juexing_zj", "Item");
              s_atlasSprite.Add("bx_shenqi_fzzy", "Item");
              s_atlasSprite.Add("bx_shenqi_jlzg", "Item");
              s_atlasSprite.Add("bx_shenqi_myzq", "Item");
              s_atlasSprite.Add("bx_shenqi_tszc", "Item");
              s_atlasSprite.Add("bx_shenqi_zrzz", "Item");
              s_atlasSprite.Add("bx_shenqi_zszd", "Item");
              s_atlasSprite.Add("bx_shuiji_chengbs", "Item");
              s_atlasSprite.Add("bx_shuiji_diyu", "Item");
              s_atlasSprite.Add("bx_shuiji_hongbs", "Item");
              s_atlasSprite.Add("bx_shuiji_lanbs", "Item");
              s_atlasSprite.Add("bx_shuiji_lvbs", "Item");
              s_atlasSprite.Add("bx_shuiji_manhuang", "Item");
              s_atlasSprite.Add("bx_shuiji_shenyuan", "Item");
              s_atlasSprite.Add("bx_shuiji_zibs", "Item");
              s_atlasSprite.Add("bx_shuiji_ziran", "Item");
              s_atlasSprite.Add("chongzhika1280", "Item");
              s_atlasSprite.Add("chongzhika300", "Item");
              s_atlasSprite.Add("chongzhika3280", "Item");
              s_atlasSprite.Add("chongzhika60", "Item");
              s_atlasSprite.Add("chongzhika6480", "Item");
              s_atlasSprite.Add("chongzhika680", "Item");
              s_atlasSprite.Add("common_baoxian_jinbi", "Item");
              s_atlasSprite.Add("common_baoxian_shengmingshi", "Item");
              s_atlasSprite.Add("common_di_kapai_bai", "Item");
              s_atlasSprite.Add("common_di_kapai_cheng", "Item");
              s_atlasSprite.Add("common_di_kapai_hong", "Item");
              s_atlasSprite.Add("common_di_kapai_lan", "Item");
              s_atlasSprite.Add("common_di_kapai_lv", "Item");
              s_atlasSprite.Add("common_di_kapai_zi", "Item");
              s_atlasSprite.Add("common_huobi_zuanshi", "Item");
              s_atlasSprite.Add("common_icon_chutou_jin", "Item");
              s_atlasSprite.Add("common_icon_chutou_tong", "Item");
              s_atlasSprite.Add("common_icon_chutou_yin", "Item");
              s_atlasSprite.Add("common_icon_exp", "Item");
              s_atlasSprite.Add("common_icon_gx", "Item");
              s_atlasSprite.Add("common_icon_suipian", "Item");
              s_atlasSprite.Add("common_icon_touzi1", "Item");
              s_atlasSprite.Add("common_icon_touzi2", "Item");
              s_atlasSprite.Add("common_icon_wjgx", "Item");
              s_atlasSprite.Add("common_icon_xkgx", "Item");
              s_atlasSprite.Add("common_qiyuezhishi", "Item");
              s_atlasSprite.Add("dhk_bfml", "Item");
              s_atlasSprite.Add("dhk_hhbfml", "Item");
              s_atlasSprite.Add("dhk_hhqgml", "Item");
              s_atlasSprite.Add("dhk_hhtkml", "Item");
              s_atlasSprite.Add("dhk_hhzlml", "Item");
              s_atlasSprite.Add("dhk_qgml", "Item");
              s_atlasSprite.Add("dhk_tkml", "Item");
              s_atlasSprite.Add("dhk_zyml", "Item");
              s_atlasSprite.Add("head_tongyongbai", "Item");
              s_atlasSprite.Add("head_tongyongcheng", "Item");
              s_atlasSprite.Add("head_tongyonghong", "Item");
              s_atlasSprite.Add("head_tongyonglan", "Item");
              s_atlasSprite.Add("head_tongyonglv", "Item");
              s_atlasSprite.Add("head_tongyongshanggu", "Item");
              s_atlasSprite.Add("head_tongyongzi", "Item");
              s_atlasSprite.Add("icon_amc", "Item");
              s_atlasSprite.Add("icon_baoxiang1", "Item");
              s_atlasSprite.Add("icon_baoxiang1_k", "Item");
              s_atlasSprite.Add("icon_baoxiang2", "Item");
              s_atlasSprite.Add("icon_baoxiang2_k", "Item");
              s_atlasSprite.Add("icon_baoxiang3", "Item");
              s_atlasSprite.Add("icon_baoxiang3_k", "Item");
              s_atlasSprite.Add("icon_baoxiang4", "Item");
              s_atlasSprite.Add("icon_baoxiang4_k", "Item");
              s_atlasSprite.Add("icon_baoxiang5", "Item");
              s_atlasSprite.Add("icon_baoxiang5_k", "Item");
              s_atlasSprite.Add("icon_baoxiang_1", "Item");
              s_atlasSprite.Add("icon_baoxiang_10", "Item");
              s_atlasSprite.Add("icon_baoxiang_11", "Item");
              s_atlasSprite.Add("icon_baoxiang_2", "Item");
              s_atlasSprite.Add("icon_baoxiang_3", "Item");
              s_atlasSprite.Add("icon_baoxiang_4", "Item");
              s_atlasSprite.Add("icon_baoxiang_5", "Item");
              s_atlasSprite.Add("icon_baoxiang_6", "Item");
              s_atlasSprite.Add("icon_baoxiang_7", "Item");
              s_atlasSprite.Add("icon_baoxiang_8", "Item");
              s_atlasSprite.Add("icon_baoxiang_9", "Item");
              s_atlasSprite.Add("icon_baoxiang_jin", "Item");
              s_atlasSprite.Add("icon_baoxiang_mowang", "Item");
              s_atlasSprite.Add("icon_baoxiang_tong", "Item");
              s_atlasSprite.Add("icon_baoxiang_zuan", "Item");
              s_atlasSprite.Add("icon_baoyuzhicheng", "Item");
              s_atlasSprite.Add("icon_baoyuzhihun", "Item");
              s_atlasSprite.Add("icon_baoyuzhiqi", "Item");
              s_atlasSprite.Add("icon_baoyuzhixin", "Item");
              s_atlasSprite.Add("icon_caidan_jin", "Item");
              s_atlasSprite.Add("icon_caidan_lan", "Item");
              s_atlasSprite.Add("icon_caidan_zi", "Item");
              s_atlasSprite.Add("icon_caijiquan", "Item");
              s_atlasSprite.Add("icon_chaduiquan", "Item");
              s_atlasSprite.Add("icon_chujizhaohuanquan", "Item");
              s_atlasSprite.Add("icon_daoju_jindan", "Item");
              s_atlasSprite.Add("icon_dianjuan", "Item");
              s_atlasSprite.Add("icon_fengbaozhita_yaoshi", "Item");
              s_atlasSprite.Add("icon_gaojizhaohuanquan", "Item");
              s_atlasSprite.Add("icon_gjgx", "Item");
              s_atlasSprite.Add("icon_huobi_tuzi", "Item");
              s_atlasSprite.Add("icon_jinbi_time_1", "Item");
              s_atlasSprite.Add("icon_jinbi_time_2", "Item");
              s_atlasSprite.Add("icon_jinbi_time_3", "Item");
              s_atlasSprite.Add("icon_jinbi_time_4", "Item");
              s_atlasSprite.Add("icon_jingjiabi", "Item");
              s_atlasSprite.Add("icon_jingjichangdaibi", "Item");
              s_atlasSprite.Add("icon_juexingshi", "Item");
              s_atlasSprite.Add("icon_kq_cuihuaji", "Item");
              s_atlasSprite.Add("icon_kq_huobia", "Item");
              s_atlasSprite.Add("icon_kq_huobib", "Item");
              s_atlasSprite.Add("icon_leitaisai_xsl1", "Item");
              s_atlasSprite.Add("icon_leitaisai_xsl2", "Item");
              s_atlasSprite.Add("icon_leitaisai_xsl3", "Item");
              s_atlasSprite.Add("icon_leitaisai_xsl4", "Item");
              s_atlasSprite.Add("icon_lhjhy", "Item");
              s_atlasSprite.Add("icon_linghunshi", "Item");
              s_atlasSprite.Add("icon_liulangyinji", "Item");
              s_atlasSprite.Add("icon_liulangyinjilv", "Item");
              s_atlasSprite.Add("icon_liulangyinjizi", "Item");
              s_atlasSprite.Add("icon_mc", "Item");
              s_atlasSprite.Add("icon_mijingquan", "Item");
              s_atlasSprite.Add("icon_mohezhicheng", "Item");
              s_atlasSprite.Add("icon_mohezhihun", "Item");
              s_atlasSprite.Add("icon_mohezhiqi", "Item");
              s_atlasSprite.Add("icon_mohezhixin", "Item");
              s_atlasSprite.Add("icon_moshi", "Item");
              s_atlasSprite.Add("icon_qiyuequan", "Item");
              s_atlasSprite.Add("icon_qiyueshi", "Item");
              s_atlasSprite.Add("icon_rune_exp_1", "Item");
              s_atlasSprite.Add("icon_rune_exp_2", "Item");
              s_atlasSprite.Add("icon_shengmingshi", "Item");
              s_atlasSprite.Add("icon_shengmingshi_time_1", "Item");
              s_atlasSprite.Add("icon_shengmingshi_time_2", "Item");
              s_atlasSprite.Add("icon_shengmingshi_time_3", "Item");
              s_atlasSprite.Add("icon_shengmingshi_time_4", "Item");
              s_atlasSprite.Add("icon_shiguangjuanzhou", "Item");
              s_atlasSprite.Add("icon_tiaozhanquan_1", "Item");
              s_atlasSprite.Add("icon_tiaozhanquan_2", "Item");
              s_atlasSprite.Add("icon_xuanshangquan", "Item");
              s_atlasSprite.Add("icon_yongqixunzhang", "Item");
              s_atlasSprite.Add("icon_youqingdian", "Item");
              s_atlasSprite.Add("icon_yuangujinghua", "Item");
              s_atlasSprite.Add("icon_yuanguqiyue", "Item");
              s_atlasSprite.Add("icon_zhuzhanquan", "Item");
              s_atlasSprite.Add("icon_zuanshibaoxiang", "Item");
              s_atlasSprite.Add("jingjichangmenpiao", "Item");
              s_atlasSprite.Add("jjzh_dy", "Item");
              s_atlasSprite.Add("jjzh_mh", "Item");
              s_atlasSprite.Add("jjzh_qzz", "Item");
              s_atlasSprite.Add("jjzh_sy", "Item");
              s_atlasSprite.Add("jjzh_zr", "Item");
              s_atlasSprite.Add("juexing_liliang1", "Item");
              s_atlasSprite.Add("juexing_liliang2", "Item");
              s_atlasSprite.Add("juexing_liliang3", "Item");
              s_atlasSprite.Add("juexing_rennai1", "Item");
              s_atlasSprite.Add("juexing_rennai2", "Item");
              s_atlasSprite.Add("juexing_rennai3", "Item");
              s_atlasSprite.Add("juexing_shengming1", "Item");
              s_atlasSprite.Add("juexing_shengming2", "Item");
              s_atlasSprite.Add("juexing_shengming3", "Item");
              s_atlasSprite.Add("leitai_xuanshang_1", "Item");
              s_atlasSprite.Add("leitai_xuanshang_2", "Item");
              s_atlasSprite.Add("leitai_xuanshang_3", "Item");
              s_atlasSprite.Add("leitai_xuanshang_4", "Item");
              s_atlasSprite.Add("lfxw_pinzhiguang_bai", "Item");
              s_atlasSprite.Add("lfxw_pinzhiguang_cheng", "Item");
              s_atlasSprite.Add("lfxw_pinzhiguang_hong", "Item");
              s_atlasSprite.Add("lfxw_pinzhiguang_lan", "Item");
              s_atlasSprite.Add("lfxw_pinzhiguang_lv", "Item");
              s_atlasSprite.Add("lfxw_pinzhiguang_zi", "Item");
              s_atlasSprite.Add("libao1_1280", "Item");
              s_atlasSprite.Add("libao1_300", "Item");
              s_atlasSprite.Add("libao1_3280", "Item");
              s_atlasSprite.Add("libao1_60", "Item");
              s_atlasSprite.Add("libao1_6480", "Item");
              s_atlasSprite.Add("libao1_680", "Item");
              s_atlasSprite.Add("libao2_1280", "Item");
              s_atlasSprite.Add("libao2_300", "Item");
              s_atlasSprite.Add("libao2_3280", "Item");
              s_atlasSprite.Add("libao2_60", "Item");
              s_atlasSprite.Add("libao2_6480", "Item");
              s_atlasSprite.Add("libao2_680", "Item");
              s_atlasSprite.Add("libao3_1280", "Item");
              s_atlasSprite.Add("libao3_300", "Item");
              s_atlasSprite.Add("libao3_3280", "Item");
              s_atlasSprite.Add("libao3_60", "Item");
              s_atlasSprite.Add("libao3_6480", "Item");
              s_atlasSprite.Add("libao3_680", "Item");
              s_atlasSprite.Add("mist_bati", "Item");
              s_atlasSprite.Add("mist_fangyu", "Item");
              s_atlasSprite.Add("mist_gongji", "Item");
              s_atlasSprite.Add("mist_hudun", "Item");
              s_atlasSprite.Add("mist_huifu", "Item");
              s_atlasSprite.Add("mist_jinyaoshi", "Item");
              s_atlasSprite.Add("mist_lieran", "Item");
              s_atlasSprite.Add("mist_qusan", "Item");
              s_atlasSprite.Add("mist_tongyaoshi", "Item");
              s_atlasSprite.Add("mist_wannengyaoshi", "Item");
              s_atlasSprite.Add("mist_xueliang", "Item");
              s_atlasSprite.Add("mist_zuzou", "Item");
              s_atlasSprite.Add("miwusenlinmenpiao", "Item");
              s_atlasSprite.Add("mizangzhiyao", "Item");
              s_atlasSprite.Add("mwslrk_icon_gj", "Item");
              s_atlasSprite.Add("mwsl_lsbs_1", "Item");
              s_atlasSprite.Add("mwsl_rw_bx", "Item");
              s_atlasSprite.Add("mwsl_rw_zx", "Item");
              s_atlasSprite.Add("playerskillstone", "Item");
              s_atlasSprite.Add("powerssence", "Item");
              s_atlasSprite.Add("rune_suiji", "Item");
              s_atlasSprite.Add("rune_suiji_1", "Item");
              s_atlasSprite.Add("rune_suiji_2", "Item");
              s_atlasSprite.Add("rune_suiji_3", "Item");
              s_atlasSprite.Add("rune_suiji_4", "Item");
              s_atlasSprite.Add("rune_suiji_5", "Item");
              s_atlasSprite.Add("rune_suiji_6", "Item");
              s_atlasSprite.Add("rutile", "Item");
              s_atlasSprite.Add("sapphire", "Item");
              s_atlasSprite.Add("shenmozhishi", "Item");
              s_atlasSprite.Add("shenqi_icon_chui", "Item");
              s_atlasSprite.Add("shenqi_icon_dun", "Item");
              s_atlasSprite.Add("shenqi_icon_gong", "Item");
              s_atlasSprite.Add("shenqi_icon_qin", "Item");
              s_atlasSprite.Add("shenqi_icon_yuan", "Item");
              s_atlasSprite.Add("shenqi_icon_zhu", "Item");
              s_atlasSprite.Add("vip_jingyan_di", "Item");
              s_atlasSprite.Add("vip_jingyan_gao", "Item");
              s_atlasSprite.Add("voidessence", "Item");
              s_atlasSprite.Add("voidfragment", "Item");
              s_atlasSprite.Add("yqsl_suiji", "Item");
              s_atlasSprite.Add("zfkb_icon_1", "Item");
              s_atlasSprite.Add("zfkb_icon_2", "Item");
              s_atlasSprite.Add("zfkb_icon_3", "Item");
              s_atlasSprite.Add("zfkb_icon_4", "Item");
              s_atlasSprite.Add("zhuagui_icon_menpiao", "Item");
              s_atlasSprite.Add("dengjitisheng_chibang1", "LevelUp");
              s_atlasSprite.Add("dengjitisheng_chibang2", "LevelUp");
              s_atlasSprite.Add("dengjitisheng_chibang3", "LevelUp");
              s_atlasSprite.Add("dengjitisheng_chibang4", "LevelUp");
              s_atlasSprite.Add("dengjitisheng_di", "LevelUp");
              s_atlasSprite.Add("dengjitisheng_guang", "LevelUp");
              s_atlasSprite.Add("dengjitisheng_mz_guang_CN", "LevelUp");
              s_atlasSprite.Add("dengjitisheng_mz_guang_EN", "LevelUp");
              s_atlasSprite.Add("dengjitisheng_mz_zi_CN", "LevelUp");
              s_atlasSprite.Add("dengjitisheng_mz_zi_EN", "LevelUp");
              s_atlasSprite.Add("dengjitisheng_quan", "LevelUp");
              s_atlasSprite.Add("jiesuo_chibang1", "LevelUp");
              s_atlasSprite.Add("jiesuo_chibang2", "LevelUp");
              s_atlasSprite.Add("jiesuo_chibang3", "LevelUp");
              s_atlasSprite.Add("jiesuo_di", "LevelUp");
              s_atlasSprite.Add("jiesuo_guangxiao", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_jingjichang", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_mijingtansuo", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_miwusenlin", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_mojingkuangmai", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_rongyaozhilu", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_rongyuqiang", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_shangdian", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_wujinjianta", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_xuanshangdating", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_xukongta", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_xunlianying", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_yongqishilian", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_yuangujitan", "LevelUp");
              s_atlasSprite.Add("jiesuo_icon_zhanhuanfazhen", "LevelUp");
              s_atlasSprite.Add("jiesuo_mingchengdi", "LevelUp");
              s_atlasSprite.Add("jiesuo_quan", "LevelUp");
              s_atlasSprite.Add("jiesuo_ziguang", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_1", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_2", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_3", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_4", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_5", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_CN", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_di", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_EN", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_xiaodi", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_xiaom", "LevelUp");
              s_atlasSprite.Add("sj_dengjitisheng_xiaoy", "LevelUp");
              s_atlasSprite.Add("uieffect_caihong_002", "LevelUp");
              s_atlasSprite.Add("xinjianzhukaiqi_mz_guang_CN", "LevelUp");
              s_atlasSprite.Add("xinjianzhukaiqi_mz_guang_EN", "LevelUp");
              s_atlasSprite.Add("xinjianzhukaiqi_mz_zi_CN", "LevelUp");
              s_atlasSprite.Add("xinjianzhukaiqi_mz_zi_EN", "LevelUp");
              s_atlasSprite.Add("chengjiu_shenqiming", "LimitLessAchiView");
              s_atlasSprite.Add("shenqi_chengjiudi", "LimitLessAchiView");
              s_atlasSprite.Add("shenqi_chengjiu_guang", "LimitLessAchiView");
              s_atlasSprite.Add("shenqi_jiangpindi", "LimitLessAchiView");
              s_atlasSprite.Add("shenqi_jindu_gaoguang", "LimitLessAchiView");
              s_atlasSprite.Add("shenqi_loucengdi", "LimitLessAchiView");
              s_atlasSprite.Add("shenqi_wujinchengjiudi", "LimitLessAchiView");
              s_atlasSprite.Add("shenqi_wujinchengjiu_CN", "LimitLessAchiView");
              s_atlasSprite.Add("shenqi_wujinchengjiu_EN", "LimitLessAchiView");
              s_atlasSprite.Add("effect_denglu_jian", "Loading");
              s_atlasSprite.Add("effect_menguang", "Loading");
              s_atlasSprite.Add("logView_b", "Loading");
              s_atlasSprite.Add("logView_q", "Loading");
              s_atlasSprite.Add("yunlian_1", "LoadingCommon");
              s_atlasSprite.Add("yunlian_2", "LoadingCommon");
              s_atlasSprite.Add("yunlian_3", "LoadingCommon");
              s_atlasSprite.Add("mwsl_jiazai_xinxi_CN", "LoadingMist");
              s_atlasSprite.Add("mwsl_jiazai_xinxi_EN", "LoadingMist");
              s_atlasSprite.Add("jingjichang_icon_jifen", "LoadingPvp");
              s_atlasSprite.Add("jingjichang_vs_EN", "LoadingPvp");
              s_atlasSprite.Add("jingjichang_vs_hongdi", "LoadingPvp");
              s_atlasSprite.Add("jingjichang_vs_landi", "LoadingPvp");
              s_atlasSprite.Add("jingjichang_yidaoguang", "LoadingPvp");
              s_atlasSprite.Add("sp_zhuxian_CN", "Loading_1_NA");
              s_atlasSprite.Add("sp_zhuxian_EN", "Loading_1_NA");
              s_atlasSprite.Add("jingjichang_bg", "Loading_2_NA");
              s_atlasSprite.Add("loading2", "Loading_2_NA");
              s_atlasSprite.Add("sp_diaoluoduihuan_CN", "Loading_3_NA");
              s_atlasSprite.Add("sp_diaoluoduihuan_EN", "Loading_3_NA");
              s_atlasSprite.Add("sp_jifenfuben_CN", "Loading_4_NA");
              s_atlasSprite.Add("sp_jifenfuben_EN", "Loading_4_NA");
              s_atlasSprite.Add("sp_jingji_CN", "Loading_5_NA");
              s_atlasSprite.Add("sp_jingji_EN", "Loading_5_NA");
              s_atlasSprite.Add("sp_miwusenlin", "Loading_6_NA");
              s_atlasSprite.Add("sp_xinshou_CN", "Loading_7_NA");
              s_atlasSprite.Add("sp_xinshou_EN", "Loading_7_NA");
              s_atlasSprite.Add("sp_yuanzheng_CN", "Loading_8_NA");
              s_atlasSprite.Add("sp_yuanzheng_EN", "Loading_8_NA");
              s_atlasSprite.Add("banhaodi", "LoginView");
              s_atlasSprite.Add("denglu_facebook_CN", "LoginView");
              s_atlasSprite.Add("denglu_facebook_EN", "LoginView");
              s_atlasSprite.Add("denglu_fuwukuang", "LoginView");
              s_atlasSprite.Add("denglu_Gamesenter", "LoginView");
              s_atlasSprite.Add("denglu_google_CN", "LoginView");
              s_atlasSprite.Add("denglu_google_EN", "LoginView");
              s_atlasSprite.Add("denglu_huanyouzhe_CN", "LoginView");
              s_atlasSprite.Add("denglu_icon_donghua", "LoginView");
              s_atlasSprite.Add("denglu_icon_gonggao", "LoginView");
              s_atlasSprite.Add("denglu_icon_wxdl", "LoginView");
              s_atlasSprite.Add("denglu_icon_ykdl", "LoginView");
              s_atlasSprite.Add("denglu_icon_zfbdl", "LoginView");
              s_atlasSprite.Add("denglu_icon_zhanghao", "LoginView");
              s_atlasSprite.Add("denglu_SigninApple", "LoginView");
              s_atlasSprite.Add("denglu_visitor_CN", "LoginView");
              s_atlasSprite.Add("denglu_visitor_EN", "LoginView");
              s_atlasSprite.Add("denglu_zhijiaokuang", "LoginView");
              s_atlasSprite.Add("dl_baoman", "LoginView");
              s_atlasSprite.Add("dl_botton_kaishiyouxi", "LoginView");
              s_atlasSprite.Add("dl_botton_liebiao_weixuanzhong", "LoginView");
              s_atlasSprite.Add("dl_botton_liebiao_xuanzhong", "LoginView");
              s_atlasSprite.Add("dl_fuwuqiliebiao", "LoginView");
              s_atlasSprite.Add("dl_logo_jiadeer_mz_CN", "LoginView");
              s_atlasSprite.Add("dl_logo_jiadeer_mz_EN", "LoginView");
              s_atlasSprite.Add("dl_tongchang", "LoginView");
              s_atlasSprite.Add("dl_weihu", "LoginView");
              s_atlasSprite.Add("dl_yongji", "LoginView");
              s_atlasSprite.Add("huawei_CN", "LoginView");
              s_atlasSprite.Add("huawei_EN", "LoginView");
              s_atlasSprite.Add("tip", "LoginView");
              s_atlasSprite.Add("zc_logo_CN", "LoginView");
              s_atlasSprite.Add("zc_logo_EN", "LoginView");
              s_atlasSprite.Add("dl_new", "LoginView_NA");
              s_atlasSprite.Add("dafuwong_button_gengduo", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_button_guanbi", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_cishudi", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_cishuxiaodi", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_daojishi", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_di", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_di_chengfw", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_di_cishu", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_di_yuan", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_gezi_1", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_gezi_2", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_icon_chongzhi", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_icon_fanhui", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_icon_shangdian", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_icon_shaungbei", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_icon_shuangbei", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_jdt3", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_jdt4", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_jianjian", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_kong_CN", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_kong_EN", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_lb_jb", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_touying", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_touzi_1", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_touzi_2", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_touzi_3", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_touzi_4", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_touzi_5", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_touzi_6", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_touzi_7", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_xiaojiantou", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_xingyunxunbao_CN", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_xingyunxunbao_EN", "LuckRichManView");
              s_atlasSprite.Add("dafuwong_zhekoudi", "LuckRichManView");
              s_atlasSprite.Add("yj_botton_weixuanzhong", "Mail");
              s_atlasSprite.Add("yj_botton_xuanzhong", "Mail");
              s_atlasSprite.Add("yj_botton_yilingqu", "Mail");
              s_atlasSprite.Add("yj_icon_fujian", "Mail");
              s_atlasSprite.Add("yj_icon_fujian2", "Mail");
              s_atlasSprite.Add("youjian_icon_youjian1", "Mail");
              s_atlasSprite.Add("youjian_icon_youjian2", "Mail");
              s_atlasSprite.Add("guajijiangli_bg_yulan", "MainLine");
              s_atlasSprite.Add("icon_chaqu", "MainLine");
              s_atlasSprite.Add("icon_guajijiangli_tishi", "MainLine");
              s_atlasSprite.Add("uieff_mapsix_mask01", "MainLine");
              s_atlasSprite.Add("ui_textures_08", "MainLine");
              s_atlasSprite.Add("xly_bg_rukouxinxi", "MainLine");
              s_atlasSprite.Add("xunlianying_changjingrukou", "MainLine");
              s_atlasSprite.Add("xunlianying_rukou", "MainLine");
              s_atlasSprite.Add("zhangjieyun_1", "MainLine");
              s_atlasSprite.Add("zhangjieyun_2", "MainLine");
              s_atlasSprite.Add("zhangjieyun_3", "MainLine");
              s_atlasSprite.Add("zhangjieyun_4", "MainLine");
              s_atlasSprite.Add("zhangjieyun_5", "MainLine");
              s_atlasSprite.Add("zhangjieyun_6", "MainLine");
              s_atlasSprite.Add("zhangjieyun_7", "MainLine");
              s_atlasSprite.Add("zhuxiantongguan_CN", "MainLine");
              s_atlasSprite.Add("zhuxiantongguan_EN", "MainLine");
              s_atlasSprite.Add("zxcg_di_zuijintongguan", "MainLine");
              s_atlasSprite.Add("zxcg_guajishouyi", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_chufa_boss", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_chufa_chalu", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_chufa_chuansongm", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_chufa_jiguan", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_chufa_jiguanhui", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_chufa_putong", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_chufa_putonghui", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_jiangpin", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_tongguan", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_tongguo_putong", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_weichufa_boss", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_weichufa_bossdi", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_weichufa_chalu", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_weichufa_chuansongm", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_weichufa_jiguan", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_weichufa_kong", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_weichufa_putong", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_weichufa_wushi", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_xuanzhong", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_yicaozuo_boss", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_yicaozuo_chalu", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_yicaozuo_chaunsongm", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_yicaozuo_jiguan", "MainLine");
              s_atlasSprite.Add("zxcg_guanqia_yicaozuo_putong", "MainLine");
              s_atlasSprite.Add("zxcg_icon_biaoti", "MainLine");
              s_atlasSprite.Add("zxcg_icon_paihangbang", "MainLine");
              s_atlasSprite.Add("zxcg_icon_shijieditu", "MainLine");
              s_atlasSprite.Add("zxcg_icon_yitongguo", "MainLine");
              s_atlasSprite.Add("zxcg_icon_zhuxianjuqing", "MainLine");
              s_atlasSprite.Add("zxcg_tiaozhan_hongdi", "MainLine");
              s_atlasSprite.Add("zxcg_tiaozhan_hongdix", "MainLine");
              s_atlasSprite.Add("zxcg_waidiruqin", "MainLine");
              s_atlasSprite.Add("mapone2_1", "MainLine1");
              s_atlasSprite.Add("mapone_1", "MainLine1");
              s_atlasSprite.Add("zxcg_mijing1_1", "MainLine1_Temp");
              s_atlasSprite.Add("maptwo2_1", "MainLine2");
              s_atlasSprite.Add("maptwo_1", "MainLine2");
              s_atlasSprite.Add("fensan_001", "MainLine2_Temp");
              s_atlasSprite.Add("fensan_002", "MainLine2_Temp");
              s_atlasSprite.Add("MapTwo_fw_001", "MainLine2_Temp");
              s_atlasSprite.Add("MapTwo_fw_002", "MainLine2_Temp");
              s_atlasSprite.Add("MapTwo_fw_003", "MainLine2_Temp");
              s_atlasSprite.Add("MapTwo_fw_004", "MainLine2_Temp");
              s_atlasSprite.Add("shan1", "MainLine2_Temp");
              s_atlasSprite.Add("shui", "MainLine2_Temp");
              s_atlasSprite.Add("zxcg_mijing2_1", "MainLine2_Temp");
              s_atlasSprite.Add("mapthree2", "MainLine3_NA");
              s_atlasSprite.Add("mapthree_1", "MainLine3_NA");
              s_atlasSprite.Add("chuan1", "MainLine3_Temp");
              s_atlasSprite.Add("chuan2", "MainLine3_Temp");
              s_atlasSprite.Add("chuan3", "MainLine3_Temp");
              s_atlasSprite.Add("he1", "MainLine3_Temp");
              s_atlasSprite.Add("he2", "MainLine3_Temp");
              s_atlasSprite.Add("men", "MainLine3_Temp");
              s_atlasSprite.Add("qi", "MainLine3_Temp");
              s_atlasSprite.Add("taizi1", "MainLine3_Temp");
              s_atlasSprite.Add("taizi2", "MainLine3_Temp");
              s_atlasSprite.Add("yucun", "MainLine3_Temp");
              s_atlasSprite.Add("yucun2", "MainLine3_Temp");
              s_atlasSprite.Add("zxcg_mijing3_1", "MainLine3_Temp");
              s_atlasSprite.Add("mapfour2_1", "MainLine4_NA");
              s_atlasSprite.Add("mapfour_1", "MainLine4_NA");
              s_atlasSprite.Add("mapfour_dao2", "MainLine4_Temp");
              s_atlasSprite.Add("mapfour_duanqiao2", "MainLine4_Temp");
              s_atlasSprite.Add("mapfour_shan", "MainLine4_Temp");
              s_atlasSprite.Add("ui_eff_binggong_01", "MainLine4_Temp");
              s_atlasSprite.Add("ui_eff_binggong_02", "MainLine4_Temp");
              s_atlasSprite.Add("ui_eff_diaosu", "MainLine4_Temp");
              s_atlasSprite.Add("zxcg_mijing4_1", "MainLine4_Temp");
              s_atlasSprite.Add("mapfour_dao1", "MainLine4_Temp_NA");
              s_atlasSprite.Add("mapfour_duanqiao1", "MainLine4_Temp_NA");
              s_atlasSprite.Add("mapfive1_1", "MainLine5_NA");
              s_atlasSprite.Add("mapfive2_1", "MainLine5_NA");
              s_atlasSprite.Add("cunluo", "MainLine5_Temp");
              s_atlasSprite.Add("jinzita1", "MainLine5_Temp");
              s_atlasSprite.Add("jinzita2", "MainLine5_Temp");
              s_atlasSprite.Add("rongyan", "MainLine5_Temp");
              s_atlasSprite.Add("shitou", "MainLine5_Temp");
              s_atlasSprite.Add("ui_mapfive_zhezhao1", "MainLine5_Temp");
              s_atlasSprite.Add("ui_mapfive_zhezhao2", "MainLine5_Temp");
              s_atlasSprite.Add("ui_mapfive_zhezhao3", "MainLine5_Temp");
              s_atlasSprite.Add("ui_mapfive_zhezhao4", "MainLine5_Temp");
              s_atlasSprite.Add("dong", "MainLine5_Temp_NA");
              s_atlasSprite.Add("yiji", "MainLine5_Temp_NA");
              s_atlasSprite.Add("mapsix_01", "MainLine6");
              s_atlasSprite.Add("mapsix_02_2", "MainLine6");
              s_atlasSprite.Add("mapsix_01_1", "MainLine6_NA");
              s_atlasSprite.Add("lu", "MainLine6_Temp");
              s_atlasSprite.Add("mapsix_dengguang_01", "MainLine6_Temp");
              s_atlasSprite.Add("mapsix_he_01", "MainLine6_Temp");
              s_atlasSprite.Add("mapsix_men_01", "MainLine6_Temp");
              s_atlasSprite.Add("mapsix_shan_01", "MainLine6_Temp");
              s_atlasSprite.Add("mapsix_shu_01", "MainLine6_Temp");
              s_atlasSprite.Add("mapsix_ta1", "MainLine6_Temp");
              s_atlasSprite.Add("mapsix_ta2", "MainLine6_Temp");
              s_atlasSprite.Add("mapsix_yanjiang_01", "MainLine6_Temp");
              s_atlasSprite.Add("mapsix_zhezhao_01", "MainLine6_Temp");
              s_atlasSprite.Add("mapsix_zhezhao_02", "MainLine6_Temp");
              s_atlasSprite.Add("mapseven_01_1", "MainLine7");
              s_atlasSprite.Add("mapseven_02_1", "MainLine7");
              s_atlasSprite.Add("mapseven_di01", "MainLine7_NA");
              s_atlasSprite.Add("mapseven_di02", "MainLine7_NA");
              s_atlasSprite.Add("mapseven_chengbao", "MainLine7_Temp");
              s_atlasSprite.Add("mapseven_yunshang1", "MainLine7_Temp");
              s_atlasSprite.Add("mapseven_yunshang2", "MainLine7_Temp");
              s_atlasSprite.Add("mapseven_yunxia1", "MainLine7_Temp");
              s_atlasSprite.Add("mapseven_yunxia2", "MainLine7_Temp");
              s_atlasSprite.Add("uieff_mapseven_liefeng_01", "MainLine7_Temp");
              s_atlasSprite.Add("uieff_mapseven_light_01", "MainLine7_Temp");
              s_atlasSprite.Add("uieff_mapseven_ts_01", "MainLine7_Temp");
              s_atlasSprite.Add("uieff_mapseven_ts_02", "MainLine7_Temp");
              s_atlasSprite.Add("uieff_mapseven_ts_03", "MainLine7_Temp");
              s_atlasSprite.Add("uieff_mapseven_xuanwo_01", "MainLine7_Temp");
              s_atlasSprite.Add("manhua_shenqi_01_01bj", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_01bj2", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_01cz", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_01gx1", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_01gx2", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_01gx3", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_01gz", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_01tu", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_01tu2", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_02bj_Sex_0", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_02bj_Sex_1", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_02zi1_CN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_02zi1_EN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_03bj", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_03heixian", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_03huo1", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_03huo2", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_03zi1_CN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_03zi1_EN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_04di", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_04sx", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_04xian", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_04yeti", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_04zi1_CN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_04zi1_EN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_05di", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_05mjh", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_05zi1_CN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_05zi1_EN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06chui", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06di1", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06gz", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06heixian", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06sj", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06tx1", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06tx2", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06tx3", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06zi1_CN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06zi1_EN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06zi2_CN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_01_06zi2_EN", "MainLineArtifact1");
              s_atlasSprite.Add("manhua_shenqi_02_00k", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_00shu", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_00yun", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_01", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_01bj", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_01ren_Sex_0", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_01ren_Sex_1", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_01shu", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_01zi_CN", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_01zi_EN", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_02di", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_02k", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_02shu_Sex_0", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_02shu_Sex_1", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_02zi_CN", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_02zi_EN", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_03bj", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_03bk", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_03zi_CN", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_03zi_EN", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_04bj", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_04bk", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_04ren_Sex_0", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_04ren_Sex_1", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_05bj", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_05bk", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_05ren_Sex_0", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_05ren_Sex_1", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_05shu", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_05sq", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_05tex", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_06bj", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_06bk", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_06shu", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_06sq", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_07bj", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_07bk", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_07rw_Sex_0", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_07rw_Sex_1", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_07sq", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_zi_CN", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_zi_EN", "MainLineArtifact2");
              s_atlasSprite.Add("manhua_shenqi_02_00bj", "MainLineArtifact2_NA");
              s_atlasSprite.Add("manhua_shenqi_03_00bj", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_01bj", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_01bk", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_01ren_Sex_0", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_01ren_Sex_1", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_01yan1", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_01yan2", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_02bj", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_02bk", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_02niao1", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_02niao2", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_02ren_Sex_0", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_02ren_Sex_1", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_03bk", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_03ci", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_03di", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_03fq", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_03ren_Sex_0", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_03ren_Sex_1", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_03zi_CN", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_03zi_EN", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_04bk", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_04zi2_CN", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_04zi2_EN", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_04zi_CN", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_03_04zi_EN", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_04di", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_05di", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_05guiying", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_05k", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_05zi_CN", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_05zi_EN", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_06di", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_06fuhao", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_06k", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_06ren_Sex_0", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_06ren_Sex_1", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_07di", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_07guai", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_07k", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_07mojing", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_07ren_Sex_0", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_07ren_Sex_1", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_07zi_CN", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_07zi_EN", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_08k", "MainLineArtifact3");
              s_atlasSprite.Add("manhua_shenqi_04_01_001", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_01_002", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_02_001", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_02_002", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_02_003", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_02_004_Sex_0", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_02_004_Sex_1", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_02_005_CN", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_02_005_EN", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_03_001", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_03_002", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_03_003", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_03_004", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_03_006_CN", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_03_006_EN", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_04_001", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_04_002", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_04_003", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_04_004", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_04_005", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_05_001", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_05_002", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_05_003", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_05_004", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_05_005_CN", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_05_005_EN", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_05_006_CN", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_05_006_EN", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_06_001", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_06_002", "MainLineArtifact4");
              s_atlasSprite.Add("manhua_shenqi_04_06_003", "MainLineArtifact4_NA");
              s_atlasSprite.Add("button_danmu", "MainLineBarrageView");
              s_atlasSprite.Add("button_danmu_guanbi1", "MainLineBarrageView");
              s_atlasSprite.Add("button_danmu_guanbi2", "MainLineBarrageView");
              s_atlasSprite.Add("danmu_bg", "MainLineBarrageView");
              s_atlasSprite.Add("danmu_shurukuang", "MainLineBarrageView");
              s_atlasSprite.Add("manhua_01_02bf1", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02bf2", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02bf3", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02bf4", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02bf5", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02bf6", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02guai2", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02guai3", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02guai4", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02guai6", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02huo", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02wz1_CN", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02wz1_EN", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02wz2_CN", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_02wz2_EN", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_03", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_04bj", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_04bj_xian_0", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_04guai", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_04wz1_CN", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_04wz1_EN", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_05bj", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_05bj_Sex_0", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_05bj_Sex_1", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_05wz_CN", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_05wz_EN", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_06wz_CN", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_06wz_EN", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07bj", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07fuwen1", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07fuwen2", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07rw_y", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07rw_z", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07shenqi1", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07shenqi2", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07shenqi3", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07shenqi4", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07shenqi5", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07shenqi6", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_07tex", "MainLineComics1_1");
              s_atlasSprite.Add("manhua_01_01bj", "MainLineComics1_1_NA");
              s_atlasSprite.Add("manhua_01_09di1", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09di1_Sex_0", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09di1_Sex_1", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09di1_xian", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09di2", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09di2_Sex_0", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09di2_Sex_1", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09di3", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09di3xian", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09di4_Sex_0", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09di4_Sex_1", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09hb1", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09hb2", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09wz_CN", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09wz_EN", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09yan1_Sex_0", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09yan1_Sex_1", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09yan2_Sex_0", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_01_09yan2_Sex_1", "MainLineComics1_2");
              s_atlasSprite.Add("manhua_02_01bj2", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_01taizi", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_01zhuzi", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_01_zi_CN", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_01_zi_EN", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_02di", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_02jingang", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_02mask", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_02shan", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_02shibing", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_02shu", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_02xian", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_02zi_CN", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_02zi_EN", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_03di", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_03jingang", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_03k", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_03weibin1", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_03weibin2", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_03zi_CN", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_03zi_EN", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_04di", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_04jingang", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_04kuang", "MainLineComics2_1");
              s_atlasSprite.Add("manhua_02_05cy1", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_05di", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_05dik", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_06di_Sex_0", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_06di_Sex_1", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_06zi_CN", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_06zi_EN", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_07di", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_07jiao", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_07k", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_07weibing", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_07xk", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_07z_CN", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_07z_EN", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_08di", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_08jian1", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_09di", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_09ren_Sex_0", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_09ren_Sex_1", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_09zi_CN", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_09zi_EN", "MainLineComics2_2");
              s_atlasSprite.Add("manhua_02_01bj", "MainLineComics2_NA");
              s_atlasSprite.Add("manhua_03_05guang", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05qunzong1", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05qunzong2", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05qunzong3", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05shitai", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05wenzi1_CN", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05wenzi1_EN", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05wenzi2_CN", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05wenzi2_EN", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05wenzi3_CN", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05wenzi3_EN", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05wenzi4_CN", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05wenzi4_EN", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_06ditu", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_06guang", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_06renwu1", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_06renwu2", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_06renwu3", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_06xian", "MainLineComics3_1");
              s_atlasSprite.Add("manhua_03_05ditu", "MainLineComics3_1_NA");
              s_atlasSprite.Add("manhua_03_02ji", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_02qianshu", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_02shitouren", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_02shuren", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_02tengman", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_02tengman1", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_02tm", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_02tm2", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_02xiaoguai", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_02xiaoguai1", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_03heimu", "MainLineComics3_2");
              s_atlasSprite.Add("manhua_03_02bj", "MainLineComics3_2_NA");
              s_atlasSprite.Add("manhua_03_03ditu", "MainLineComics3_2_NA");
              s_atlasSprite.Add("manhua_04_01_01_001", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_002", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_003", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_004", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_005", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_006", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_007", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_008", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_009", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_010", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_011", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_012", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_013", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_014", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_015", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_016", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_017", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_018", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_019", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_020", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_021", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_022_CN", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_01_022_EN", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_001", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_002", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_003", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_004", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_005", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_006", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_007", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_008", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_009", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_010", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_011", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_012", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_013", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_014", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_015_CN", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_02_015_EN", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_03_001", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_03_002", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_03_003", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_03_004_CN", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_03_004_EN", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_04_001", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_04_002", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_04_003", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_04_004_CN", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_01_04_004_EN", "MainLineComics4_1");
              s_atlasSprite.Add("manhua_04_02_01_001", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_002", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_003", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_004", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_005", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_006", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_007", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_008", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_009", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_010", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_011", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_012", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_013", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_014_CN", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_01_014_EN", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_02_001", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_02_002", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_02_003", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_02_004", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_02_005", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_02_006", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_02_007_CN", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_02_007_EN", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_001", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_002", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_003", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_004", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_005", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_006", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_007", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_008", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_009", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_010", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_011", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_012", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_013", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_014", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_015", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_016_CN", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_03_016_EN", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_001", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_002", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_003", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_004", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_005", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_006", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_007", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_008", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_009", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_010", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_011", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_012", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_013", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_014", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_015", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_016", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_017", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_018", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_019", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_04_020", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_05_001", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_05_002", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_05_003", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_05_004", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_05_005", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_05_006_CN", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_04_02_05_006_EN", "MainLineComics4_2");
              s_atlasSprite.Add("manhua_05_01_01_001", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_01_002", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_01_003", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_01_004", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_01_005", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_01_006_CN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_01_006_EN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_02_001", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_02_002", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_02_003_CN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_02_003_EN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_001", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_002", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_003", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_004", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_005", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_006_CN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_006_EN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_007_CN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_007_EN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_008_CN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_03_008_EN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_001", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_002", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_003", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_004", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_005", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_006", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_007", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_008", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_009", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_010_CN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_010_EN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_011_CN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_04_011_EN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_05_001", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_05_002", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_05_003_CN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_05_003_EN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_06_001", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_06_002", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_06_003", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_06_004", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_06_005", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_06_006", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_06_007", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_06_009_CN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_06_009_EN", "MainLineComics5_1");
              s_atlasSprite.Add("manhua_05_01_06_008", "MainLineComics5_1_NA");
              s_atlasSprite.Add("manhua_05_02_01_001", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_01_002", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_01_003", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_01_004", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_01_005_CN", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_01_005_EN", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_02_001", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_02_002", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_02_003", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_02_004_CN", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_02_004_EN", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_03_001", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_03_002", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_03_003", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_03_004", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_03_005_CN", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_03_005_EN", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_04_001", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_04_002", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_04_003", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_04_004", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_04_005", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_04_006_CN", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_04_006_EN", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_05_001", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_05_002", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_05_003", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_05_004", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_05_005_CN", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_05_005_EN", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_06_001", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_06_002", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_06_003", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_06_004", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_06_005", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_05_02_06_006", "MainLineComics5_2");
              s_atlasSprite.Add("manhua_06_00fz", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_00gx1", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_00gx2", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_00lr", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_00qz", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_00ty", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_00tz", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_00yun", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_00zcr", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_01ditu", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_01k", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_01wenzi1_CN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_01wenzi1_EN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_02dittug", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_02ditu1", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_02dun", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_02k", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_02wenzi1_CN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_02wenzi1_EN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_02wenzi2_CN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_02wenzi2_EN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03dk", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03dk2", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03gw1", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03gw2", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03gw3", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03paizi1", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03wz1_CN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03wz1_EN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03wz2_CN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03wz2_EN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03wz3_CN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_03wz3_EN", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_04bjrw", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_04dk3", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_04dt", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_04rw", "MainLineComics6_1");
              s_atlasSprite.Add("manhua_06_00bj", "MainLineComics6_1_NA");
              s_atlasSprite.Add("manhua_06_05dg", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_05zw", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_06bj", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_06k", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_06tui", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_07bj", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_07k", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_07rw", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_07zi_CN", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_07zi_EN", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_08bj", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_08k", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_08rw", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_08zi_CN", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_08zi_EN", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_09k", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_09rw", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_09zi_CN", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_09zi_EN", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_10bj", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_10k", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_10wz_CN", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_10wz_EN", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_10zw", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_10zz", "MainLineComics6_2");
              s_atlasSprite.Add("manhua_06_05bj", "MainLineComics6_2_NA");
              s_atlasSprite.Add("manhua_07_01_01_001", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_002", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_003", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_004", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_005", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_006", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_007", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_008", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_009", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_010", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_011", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_012", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_013", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_02_001", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_02_002", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_02_003", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_02_004", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_02_005", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_02_006", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_02_007", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_02_008", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_001", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_002", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_003", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_004", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_005", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_006_CN", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_006_EN", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_007_CN", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_007_EN", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_008_CN", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_03_008_EN", "MainLineComics7_1");
              s_atlasSprite.Add("manhua_07_01_01_014", "MainLineComics7_1_NA");
              s_atlasSprite.Add("manhua_07_01_03_009_CN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_01_03_009_EN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_01_03_010_CN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_01_03_010_EN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_01_03_011_CN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_01_03_011_EN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_01_001", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_01_002", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_02_001", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_02_002_CN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_02_002_EN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_03_001", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_04_001", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_04_002_Sex_0", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_04_002_Sex_1", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_05_001", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_05_002_Sex_0", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_05_002_Sex_1", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_05_003_CN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_05_003_EN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_05_004", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_06_001", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_06_002", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_06_003", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_06_004", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_06_005_CN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_06_005_EN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_06_006_CN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_06_006_EN", "MainLineComics7_2");
              s_atlasSprite.Add("manhua_07_02_07_001", "MainLineComics7_2_NA");
              s_atlasSprite.Add("manhua_08_01_001", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_002", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_003", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_004", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_005", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_006", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_007", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_008_Sex_0", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_008_Sex_1", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_010", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_011", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_012", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_013_CN", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_014_CN", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_014_EN", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_015_CN", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_015_EN", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_016_CN", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_016_EN", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_017_CN", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01_017_EN", "MainLineComics8_1");
              s_atlasSprite.Add("manhua_08_01gw1", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_01gw2", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_01gw3", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_02bj", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_02ren", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_02zi_CN", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_02zi_EN", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_03bj", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_03ren_Sex_0", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_03ren_Sex_1", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_03zi_CN", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_03zi_EN", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_04bj", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_04guai1", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_04guai2", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_04ren", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_05bj", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_05cy", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_05cy2", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_05jianci", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_05liang", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_05yun", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_06ren_Sex_1", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_07shitou", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_07yun", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_07yun2", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_08taizi", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_08taizi2", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_08taizi3", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_08taizi4", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_08taizi5", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_08taizi6", "MainLineComics8_2");
              s_atlasSprite.Add("manhua_08_01bj", "MainLineComics8_2_NA");
              s_atlasSprite.Add("manhua_08_07bj", "MainLineComics8_2_NA");
              s_atlasSprite.Add("manhua_08_03_002", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_003", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_004", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_005", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_006", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_007", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_008", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_009", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_011", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_012", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_013", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_014", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_015", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_016_CN", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_016_EN", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_017_CN", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_017_EN", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_018_CN", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_018_EN", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_019_CN", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_019_EN", "MainLineComics8_3");
              s_atlasSprite.Add("manhua_08_03_001", "MainLineComics8_3_NA");
              s_atlasSprite.Add("manhua_08_03_010", "MainLineComics8_3_NA");
              s_atlasSprite.Add("czgj_jiesuo_ren_2", "MainlineDone");
              s_atlasSprite.Add("czgj_tongguanzhuxian_CN", "MainlineDone");
              s_atlasSprite.Add("czgj_tongguanzhuxian_EN", "MainlineDone");
              s_atlasSprite.Add("chaqu_adron_jiantou", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_adron_shuben", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_flag_xin", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_frame_info", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_frame_juqing", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_frame_mengban", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_frame_mengban02", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_frame_title", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_icon_juqing", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_icon_shijian", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_icon_weizhi", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_icon_zhandou", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_pic_01", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_pic_02", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_pic_03", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_pic_04", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_pic_05", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_pic_06", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_pic_07", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_pic_08", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_pic_09", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_pic_10", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_xianlu01", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_xuanzhong_kuang", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_xuanzhong_mengban", "MainLineEpisodeView");
              s_atlasSprite.Add("chaqu_xianlu02", "MainLineEpisodeViewLine2");
              s_atlasSprite.Add("chaqu_xianlu03", "MainLineEpisodeViewLine2");
              s_atlasSprite.Add("chaqu_xianlu04", "MainLineEpisodeViewLine2");
              s_atlasSprite.Add("chaqu_xianlu05", "MainLineEpisodeViewLine2");
              s_atlasSprite.Add("chaqu_xianlu06", "MainLineEpisodeViewLine2");
              s_atlasSprite.Add("chaqu_xianlu07", "MainLineEpisodeViewLine2");
              s_atlasSprite.Add("chaqu_xianlu08", "MainLineEpisodeViewLine2");
              s_atlasSprite.Add("chaqu_xianlu09", "MainLineEpisodeViewLine3");
              s_atlasSprite.Add("chaqu_xianlu10", "MainLineEpisodeViewLine3");
              s_atlasSprite.Add("chaqu_xianlu11", "MainLineEpisodeViewLine3");
              s_atlasSprite.Add("chaqu_xianlu12", "MainLineEpisodeViewLine3");
              s_atlasSprite.Add("chaqu_xianlu13", "MainLineEpisodeViewLine3");
              s_atlasSprite.Add("chaqu_xianlu14", "MainLineEpisodeViewLine3");
              s_atlasSprite.Add("chaqu_xianlu15", "MainLineEpisodeViewLine4");
              s_atlasSprite.Add("chaqu_xianlu16", "MainLineEpisodeViewLine4");
              s_atlasSprite.Add("chaqu_xianlu17", "MainLineEpisodeViewLine4");
              s_atlasSprite.Add("chaqu_xianlu18", "MainLineEpisodeViewLine4");
              s_atlasSprite.Add("chaqu_xianlu19", "MainLineEpisodeViewLine4");
              s_atlasSprite.Add("chaqu_xianlu20", "MainLineEpisodeViewLine4");
              s_atlasSprite.Add("chaqu_xianlu21", "MainLineEpisodeViewLine4");
              s_atlasSprite.Add("chaqu_bg", "MainLineEpisodeView_NA");
              s_atlasSprite.Add("chaqu_ditu_bg", "MainLineEpisodeView_NA");
              s_atlasSprite.Add("mainline_1_1_1", "MainLineKeyNode1_1");
              s_atlasSprite.Add("mainline_1_2_1", "MainLineKeyNode1_1");
              s_atlasSprite.Add("mainline_1_3_1", "MainLineKeyNode1_1");
              s_atlasSprite.Add("mainline_1_4_1", "MainLineKeyNode1_1");
              s_atlasSprite.Add("mainline_1_5_1", "MainLineKeyNode1_1");
              s_atlasSprite.Add("mainline_1_5_2", "MainLineKeyNode1_1");
              s_atlasSprite.Add("mainline_2_1_1", "MainLineKeyNode2_1");
              s_atlasSprite.Add("mainline_2_2_1", "MainLineKeyNode2_1");
              s_atlasSprite.Add("mainline_2_3_1", "MainLineKeyNode2_1");
              s_atlasSprite.Add("mainline_2_4_1", "MainLineKeyNode2_1");
              s_atlasSprite.Add("mainline_3_1_1", "MainLineKeyNode3_1");
              s_atlasSprite.Add("mainline_3_2_1", "MainLineKeyNode3_1");
              s_atlasSprite.Add("mainline_3_3_1", "MainLineKeyNode3_1");
              s_atlasSprite.Add("mainline_3_4_1", "MainLineKeyNode3_1");
              s_atlasSprite.Add("mainline_3_5_1", "MainLineKeyNode3_1");
              s_atlasSprite.Add("mainline_4_1_1", "MainLineKeyNode4_1");
              s_atlasSprite.Add("mainline_4_2_1", "MainLineKeyNode4_1");
              s_atlasSprite.Add("mainline_4_3_1", "MainLineKeyNode4_1");
              s_atlasSprite.Add("mainline_4_3_2", "MainLineKeyNode4_1");
              s_atlasSprite.Add("mainline_4_4_1", "MainLineKeyNode4_1");
              s_atlasSprite.Add("mainline_5_1_1", "MainLineKeyNode5_1");
              s_atlasSprite.Add("mainline_5_2_1", "MainLineKeyNode5_1");
              s_atlasSprite.Add("mainline_5_3_1", "MainLineKeyNode5_1");
              s_atlasSprite.Add("mainline_5_4_1", "MainLineKeyNode5_1");
              s_atlasSprite.Add("mainline_5_5_1", "MainLineKeyNode5_1");
              s_atlasSprite.Add("mainline_6_1_1", "MainLineKeyNode6_1");
              s_atlasSprite.Add("mainline_6_2_1", "MainLineKeyNode6_1");
              s_atlasSprite.Add("mainline_6_3_1", "MainLineKeyNode6_1");
              s_atlasSprite.Add("mainline_6_4_1", "MainLineKeyNode6_1");
              s_atlasSprite.Add("mainline_7_1_1", "MainLineKeyNode7_1");
              s_atlasSprite.Add("mainline_7_1_2", "MainLineKeyNode7_1");
              s_atlasSprite.Add("mainline_7_2_1", "MainLineKeyNode7_1");
              s_atlasSprite.Add("mainline_7_3_1", "MainLineKeyNode7_1");
              s_atlasSprite.Add("mainline_7_4_1", "MainLineKeyNode7_1");
              s_atlasSprite.Add("mainline_8_1_1", "MainLineKeyNode8_1");
              s_atlasSprite.Add("mainline_8_2_1", "MainLineKeyNode8_1");
              s_atlasSprite.Add("mainline_8_3_1", "MainLineKeyNode8_1");
              s_atlasSprite.Add("mainline_8_3_2", "MainLineKeyNode8_1");
              s_atlasSprite.Add("mainline_8_3_3", "MainLineKeyNode8_1");
              s_atlasSprite.Add("mainline_8_3_4", "MainLineKeyNode8_1");
              s_atlasSprite.Add("mainline_8_4_1", "MainLineKeyNode8_1");
              s_atlasSprite.Add("mainline_8_5_1", "MainLineKeyNode8_1");
              s_atlasSprite.Add("1_1_diermozai_1", "MainlineMapKeyNode_1");
              s_atlasSprite.Add("1_3_xianduruila", "MainlineMapKeyNode_1");
              s_atlasSprite.Add("1_5_2_manhuangjuexing_1", "MainlineMapKeyNode_1");
              s_atlasSprite.Add("2_4_faguanggushu", "MainlineMapKeyNode_2");
              s_atlasSprite.Add("3_1_mojingzhicheng_1", "MainlineMapKeyNode_3");
              s_atlasSprite.Add("3_2_xukonghaitan_1", "MainlineMapKeyNode_3");
              s_atlasSprite.Add("3_3_linshixinbiao_1", "MainlineMapKeyNode_3");
              s_atlasSprite.Add("3_4_shanlingshengshengdian_1", "MainlineMapKeyNode_3");
              s_atlasSprite.Add("3_5_jiafeierde_1", "MainlineMapKeyNode_3");
              s_atlasSprite.Add("4_2_yunshangchuanshuo", "MainlineMapKeyNode_4");
              s_atlasSprite.Add("4_3_zhuifengdeyun_1", "MainlineMapKeyNode_4");
              s_atlasSprite.Add("4_3_zhuifengzhimi", "MainlineMapKeyNode_4");
              s_atlasSprite.Add("4_4_maatexianluo", "MainlineMapKeyNode_4");
              s_atlasSprite.Add("5_4_monengjubian_1", "MainlineMapKeyNode_5");
              s_atlasSprite.Add("6_4_miwuzuozhe_1", "MainlineMapKeyNode_6");
              s_atlasSprite.Add("7_1_1_dongjizhidian_1", "MainlineMapKeyNode_7");
              s_atlasSprite.Add("7_1_2_kuangxinbuluo_1", "MainlineMapKeyNode_7");
              s_atlasSprite.Add("7_2_xinbiaobengsui_1", "MainlineMapKeyNode_7");
              s_atlasSprite.Add("7_3_shenlingzhenxiang_1", "MainlineMapKeyNode_7");
              s_atlasSprite.Add("common_button_xiangqing2", "MainLinePlotTaskView");
              s_atlasSprite.Add("zxrwxg_tb_1", "MainLinePlotTaskView");
              s_atlasSprite.Add("zxrwxg_tb_2", "MainLinePlotTaskView");
              s_atlasSprite.Add("zxrwxg_tb_3", "MainLinePlotTaskView");
              s_atlasSprite.Add("zxrwxg_tb_4", "MainLinePlotTaskView");
              s_atlasSprite.Add("zxrwxg_tb_5", "MainLinePlotTaskView");
              s_atlasSprite.Add("zxrwxg_tp_0", "MainLinePlotTaskView");
              s_atlasSprite.Add("zxrwxg_tp_1", "MainLinePlotTaskView");
              s_atlasSprite.Add("zxrwxg_tp_2", "MainLinePlotTaskView");
              s_atlasSprite.Add("zxrw_mask", "MainLinePlotTaskView");
              s_atlasSprite.Add("common_dianchi", "MainView");
              s_atlasSprite.Add("common_dianliang", "MainView");
              s_atlasSprite.Add("common_icon_baike", "MainView");
              s_atlasSprite.Add("common_icon_dafuwong", "MainView");
              s_atlasSprite.Add("common_icon_gongxun", "MainView");
              s_atlasSprite.Add("common_icon_kefu", "MainView");
              s_atlasSprite.Add("common_jianbianzhezhao", "MainView");
              s_atlasSprite.Add("common_xinhao1", "MainView");
              s_atlasSprite.Add("common_xinhao2", "MainView");
              s_atlasSprite.Add("common_xinhao3", "MainView");
              s_atlasSprite.Add("mlddb_rk_tb", "MainView");
              s_atlasSprite.Add("mwsl_di_qipao", "MainView");
              s_atlasSprite.Add("ui_zjm_bossta_001", "MainView");
              s_atlasSprite.Add("ui_zjm_fzq_001", "MainView");
              s_atlasSprite.Add("ui_zjm_fzq_002", "MainView");
              s_atlasSprite.Add("ui_zjm_fzq_003", "MainView");
              s_atlasSprite.Add("ui_zjm_fzq_004", "MainView");
              s_atlasSprite.Add("ui_zjm_gh_001", "MainView");
              s_atlasSprite.Add("ui_zjm_gz2_002", "MainView");
              s_atlasSprite.Add("ui_zjm_gz_001", "MainView");
              s_atlasSprite.Add("ui_zjm_jjc_01", "MainView");
              s_atlasSprite.Add("ui_zjm_jtsg_001", "MainView");
              s_atlasSprite.Add("ui_zjm_mf_001", "MainView");
              s_atlasSprite.Add("ui_zjm_qyzsl_001", "MainView");
              s_atlasSprite.Add("ui_zjm_qyzsl_002_2", "MainView");
              s_atlasSprite.Add("ui_zjm_qyzsl_003", "MainView");
              s_atlasSprite.Add("ui_zjm_qyzsl_003_1", "MainView");
              s_atlasSprite.Add("ui_zjm_qyzsl_004", "MainView");
              s_atlasSprite.Add("ui_zjm_shuijing_001", "MainView");
              s_atlasSprite.Add("ui_zjm_wjx_005", "MainView");
              s_atlasSprite.Add("ui_zjm_zy_001", "MainView");
              s_atlasSprite.Add("wdrq_button_mlfh", "MainView");
              s_atlasSprite.Add("wdrq_di_jiaobiao", "MainView");
              s_atlasSprite.Add("wdrq_di_xianshi", "MainView");
              s_atlasSprite.Add("xkbz_icon", "MainView");
              s_atlasSprite.Add("zjm_Aren", "MainView");
              s_atlasSprite.Add("zjm_beibao", "MainView");
              s_atlasSprite.Add("zjm_beizhan", "MainView");
              s_atlasSprite.Add("zjm_button_renwushensuodi", "MainView");
              s_atlasSprite.Add("zjm_button_shensuodi_shang", "MainView");
              s_atlasSprite.Add("zjm_button_shensuo_shang", "MainView");
              s_atlasSprite.Add("zjm_chongzhi", "MainView");
              s_atlasSprite.Add("zjm_di", "MainView");
              s_atlasSprite.Add("zjm_di_vip2", "MainView");
              s_atlasSprite.Add("zjm_di_wanjiaxinxi", "MainView");
              s_atlasSprite.Add("zjm_di_wanjiaxinxiy", "MainView");
              s_atlasSprite.Add("zjm_di_youshanggongneng", "MainView");
              s_atlasSprite.Add("zjm_gongnengdi_1", "MainView");
              s_atlasSprite.Add("zjm_gongneng_bosszhan", "MainView");
              s_atlasSprite.Add("zjm_gongneng_chengzhangguiji", "MainView");
              s_atlasSprite.Add("zjm_gongneng_fuli", "MainView");
              s_atlasSprite.Add("zjm_gongneng_fulihuodong", "MainView");
              s_atlasSprite.Add("zjm_gongneng_fuwenmizang", "MainView");
              s_atlasSprite.Add("zjm_gongneng_hadsdebaoz", "MainView");
              s_atlasSprite.Add("zjm_gongneng_huodong", "MainView");
              s_atlasSprite.Add("zjm_gongneng_huodong_2", "MainView");
              s_atlasSprite.Add("zjm_gongneng_jieriboss", "MainView");
              s_atlasSprite.Add("zjm_gongneng_jihuabiao", "MainView");
              s_atlasSprite.Add("zjm_gongneng_juntuanruqin", "MainView");
              s_atlasSprite.Add("zjm_gongneng_kai", "MainView");
              s_atlasSprite.Add("zjm_gongneng_meirichongzhi", "MainView");
              s_atlasSprite.Add("zjm_gongneng_miwusenlin", "MainView");
              s_atlasSprite.Add("zjm_gongneng_mljianglin", "MainView");
              s_atlasSprite.Add("zjm_gongneng_qiandao", "MainView");
              s_atlasSprite.Add("zjm_gongneng_qirimubiao", "MainView");
              s_atlasSprite.Add("zjm_gongneng_shouchong", "MainView");
              s_atlasSprite.Add("zjm_gongneng_wakuang", "MainView");
              s_atlasSprite.Add("zjm_gongneng_xianshilibao", "MainView");
              s_atlasSprite.Add("zjm_gongneng_xuyuan", "MainView");
              s_atlasSprite.Add("zjm_gongneng_yueka", "MainView");
              s_atlasSprite.Add("zjm_gongneng_zaixianjiangli", "MainView");
              s_atlasSprite.Add("zjm_gongneng_zhigoulibao", "MainView");
              s_atlasSprite.Add("zjm_haoyou", "MainView");
              s_atlasSprite.Add("zjm_huodongdi", "MainView");
              s_atlasSprite.Add("zjm_lts", "MainView");
              s_atlasSprite.Add("zjm_mf", "MainView");
              s_atlasSprite.Add("zjm_mjkm", "MainView");
              s_atlasSprite.Add("zjm_mjkm1", "MainView");
              s_atlasSprite.Add("zjm_mjkm2", "MainView");
              s_atlasSprite.Add("zjm_mjts", "MainView");
              s_atlasSprite.Add("zjm_mwsl", "MainView");
              s_atlasSprite.Add("zjm_qian", "MainView");
              s_atlasSprite.Add("zjm_qian2", "MainView");
              s_atlasSprite.Add("zjm_qianshu", "MainView");
              s_atlasSprite.Add("zjm_qyzsl", "MainView");
              s_atlasSprite.Add("zjm_renwu_1", "MainView");
              s_atlasSprite.Add("zjm_ryq1", "MainView");
              s_atlasSprite.Add("zjm_ryq2", "MainView");
              s_atlasSprite.Add("zjm_ryzl", "MainView");
              s_atlasSprite.Add("zjm_ryzl_glow", "MainView");
              s_atlasSprite.Add("zjm_sd", "MainView");
              s_atlasSprite.Add("zjm_shenqi", "MainView");
              s_atlasSprite.Add("zjm_tujian", "MainView");
              s_atlasSprite.Add("zjm_wanfaming", "MainView");
              s_atlasSprite.Add("zjm_wjjt", "MainView");
              s_atlasSprite.Add("zjm_xinxi", "MainView");
              s_atlasSprite.Add("zjm_xinxi_jinyanjindu", "MainView");
              s_atlasSprite.Add("zjm_xkt", "MainView");
              s_atlasSprite.Add("zjm_xljjc", "MainView");
              s_atlasSprite.Add("zjm_xly", "MainView");
              s_atlasSprite.Add("zjm_xsdt", "MainView");
              s_atlasSprite.Add("zjm_ygjt", "MainView");
              s_atlasSprite.Add("zjm_yjbs", "MainView");
              s_atlasSprite.Add("zjm_youjian", "MainView");
              s_atlasSprite.Add("zjm_yqsl", "MainView");
              s_atlasSprite.Add("zjm_zhanyi", "MainView");
              s_atlasSprite.Add("zjm_zhfz", "MainView");
              s_atlasSprite.Add("zjm_zhong", "MainView");
              s_atlasSprite.Add("zjm_zhong2", "MainView");
              s_atlasSprite.Add("manhuangshuxing_bg", "Manhuangshuxing_NA");
              s_atlasSprite.Add("manhuangzhanshi_bg", "Manhuangzhanshi_NA");
              s_atlasSprite.Add("di", "MapMainView");
              s_atlasSprite.Add("fazhezhiyuan", "MapMainView");
              s_atlasSprite.Add("jinglingzhigong", "MapMainView");
              s_atlasSprite.Add("leishengzhicui", "MapMainView");
              s_atlasSprite.Add("mingyunzhiqing", "MapMainView");
              s_atlasSprite.Add("tj_icon_lianjie", "MapMainView");
              s_atlasSprite.Add("tj_icon_lianjie2", "MapMainView");
              s_atlasSprite.Add("tj_icon_shenqi", "MapMainView");
              s_atlasSprite.Add("tj_icon_shenqi2", "MapMainView");
              s_atlasSprite.Add("tujian_anyingzhizhu", "MapMainView");
              s_atlasSprite.Add("tujian_baqidashe", "MapMainView");
              s_atlasSprite.Add("tujian_beiximosi", "MapMainView");
              s_atlasSprite.Add("tujian_bg_1", "MapMainView");
              s_atlasSprite.Add("tujian_bg_10", "MapMainView");
              s_atlasSprite.Add("tujian_bg_11", "MapMainView");
              s_atlasSprite.Add("tujian_bg_2", "MapMainView");
              s_atlasSprite.Add("tujian_bg_3", "MapMainView");
              s_atlasSprite.Add("tujian_bg_4", "MapMainView");
              s_atlasSprite.Add("tujian_bg_5", "MapMainView");
              s_atlasSprite.Add("tujian_bg_6", "MapMainView");
              s_atlasSprite.Add("tujian_bg_7", "MapMainView");
              s_atlasSprite.Add("tujian_bg_8", "MapMainView");
              s_atlasSprite.Add("tujian_bg_9", "MapMainView");
              s_atlasSprite.Add("tujian_bg_mingzi", "MapMainView");
              s_atlasSprite.Add("tujian_bujikuang", "MapMainView");
              s_atlasSprite.Add("tujian_cangshizhiguang", "MapMainView");
              s_atlasSprite.Add("tujian_dayuanwang", "MapMainView");
              s_atlasSprite.Add("tujian_jingang", "MapMainView");
              s_atlasSprite.Add("tujian_jiuwei", "MapMainView");
              s_atlasSprite.Add("tujian_jueduilingdu", "MapMainView");
              s_atlasSprite.Add("tujian_lianjie_suo", "MapMainView");
              s_atlasSprite.Add("tujian_linghunshougezhe", "MapMainView");
              s_atlasSprite.Add("tujian_meidusha", "MapMainView");
              s_atlasSprite.Add("tujian_mojiehua", "MapMainView");
              s_atlasSprite.Add("tujian_munaiyi", "MapMainView");
              s_atlasSprite.Add("tujian_sairen", "MapMainView");
              s_atlasSprite.Add("tujian_shuangjuren", "MapMainView");
              s_atlasSprite.Add("tujian_waerjili", "MapMainView");
              s_atlasSprite.Add("tujian_weier", "MapMainView");
              s_atlasSprite.Add("tujian_weiweian", "MapMainView");
              s_atlasSprite.Add("tujian_wutouqishi", "MapMainView");
              s_atlasSprite.Add("tujian_xianxuenvwang", "MapMainView");
              s_atlasSprite.Add("tujian_xintian", "MapMainView");
              s_atlasSprite.Add("tujian_xiwangmu", "MapMainView");
              s_atlasSprite.Add("tujian_yongshengzhiyan", "MapMainView");
              s_atlasSprite.Add("tujian_zhulong", "MapMainView");
              s_atlasSprite.Add("tujian_ziranzhizhu", "MapMainView");
              s_atlasSprite.Add("zhanshenzhidun", "MapMainView");
              s_atlasSprite.Add("zhiranzhizhu", "MapMainView");
              s_atlasSprite.Add("icon_chanchuzhufu", "MinecraftTipView");
              s_atlasSprite.Add("icon_jiasuzhufu", "MinecraftTipView");
              s_atlasSprite.Add("icon_kuangqujingyan", "MinecraftTipView");
              s_atlasSprite.Add("mine0", "MinecraftTipView");
              s_atlasSprite.Add("mine1_0", "MinecraftTipView");
              s_atlasSprite.Add("mine1_1", "MinecraftTipView");
              s_atlasSprite.Add("mine1_2", "MinecraftTipView");
              s_atlasSprite.Add("mine1_3", "MinecraftTipView");
              s_atlasSprite.Add("mine1_4", "MinecraftTipView");
              s_atlasSprite.Add("mine1_5", "MinecraftTipView");
              s_atlasSprite.Add("mine1_6", "MinecraftTipView");
              s_atlasSprite.Add("mine2_0", "MinecraftTipView");
              s_atlasSprite.Add("mine2_1", "MinecraftTipView");
              s_atlasSprite.Add("mine2_2", "MinecraftTipView");
              s_atlasSprite.Add("mine2_3", "MinecraftTipView");
              s_atlasSprite.Add("mine2_4", "MinecraftTipView");
              s_atlasSprite.Add("mine2_5", "MinecraftTipView");
              s_atlasSprite.Add("mine2_6", "MinecraftTipView");
              s_atlasSprite.Add("mine3_0", "MinecraftTipView");
              s_atlasSprite.Add("mine3_1", "MinecraftTipView");
              s_atlasSprite.Add("mine3_2", "MinecraftTipView");
              s_atlasSprite.Add("mine3_3", "MinecraftTipView");
              s_atlasSprite.Add("mine3_4", "MinecraftTipView");
              s_atlasSprite.Add("mine3_5", "MinecraftTipView");
              s_atlasSprite.Add("mine3_6", "MinecraftTipView");
              s_atlasSprite.Add("mine4", "MinecraftTipView");
              s_atlasSprite.Add("common_di_biananzhezhao", "MinecraftView");
              s_atlasSprite.Add("kqzd_di", "MinecraftView");
              s_atlasSprite.Add("kqzd_di_kuangming", "MinecraftView");
              s_atlasSprite.Add("kqzd_di_shuangbeiguan", "MinecraftView");
              s_atlasSprite.Add("kqzd_di_shuangbeikai", "MinecraftView");
              s_atlasSprite.Add("kqzd_di_tiaozhantishi", "MinecraftView");
              s_atlasSprite.Add("kqzd_di_xuetiaodi", "MinecraftView");
              s_atlasSprite.Add("kqzd_icon_di", "MinecraftView");
              s_atlasSprite.Add("kqzd_icon_jinrichanchu", "MinecraftView");
              s_atlasSprite.Add("kqzd_icon_kelingjiang", "MinecraftView");
              s_atlasSprite.Add("kqzd_icon_zhandouzhong", "MinecraftView");
              s_atlasSprite.Add("kqzd_icon_zhuzhenduiwu", "MinecraftView");
              s_atlasSprite.Add("kqzd_jindu", "MinecraftView");
              s_atlasSprite.Add("kqzd_jindudi", "MinecraftView");
              s_atlasSprite.Add("kqzd_kuangkuang", "MinecraftView");
              s_atlasSprite.Add("kqzd_shengji1_CN", "MinecraftView");
              s_atlasSprite.Add("kqzd_shengji1_EN", "MinecraftView");
              s_atlasSprite.Add("kqzd_shuaxin", "MinecraftView");
              s_atlasSprite.Add("kqzd_timebg", "MinecraftView");
              s_atlasSprite.Add("kqzd_titleBG", "MinecraftView");
              s_atlasSprite.Add("kqzd_waifaguang", "MinecraftView");
              s_atlasSprite.Add("kqzd_xian_CN", "MinecraftView");
              s_atlasSprite.Add("kqzd_xian_EN", "MinecraftView");
              s_atlasSprite.Add("mine_1", "MinecraftView_NA");
              s_atlasSprite.Add("mine_2", "MinecraftView_NA");
              s_atlasSprite.Add("mine_3", "MinecraftView_NA");
              s_atlasSprite.Add("mine_4", "MinecraftView_NA");
              s_atlasSprite.Add("icon_jinbi_big", "MineRewardSelectView");
              s_atlasSprite.Add("icon_juexingshi_big", "MineRewardSelectView");
              s_atlasSprite.Add("icon_moshi_big", "MineRewardSelectView");
              s_atlasSprite.Add("icon_qiyueshi_big", "MineRewardSelectView");
              s_atlasSprite.Add("icon_shengmingshi_big", "MineRewardSelectView");
              s_atlasSprite.Add("icon_yuangujinhua_big", "MineRewardSelectView");
              s_atlasSprite.Add("kqzd_ziyuandu_1", "MineRewardSelectView");
              s_atlasSprite.Add("kqzd_ziyuandu_2", "MineRewardSelectView");
              s_atlasSprite.Add("kqzd_ziyuandu_3", "MineRewardSelectView");
              s_atlasSprite.Add("kqzd_ziyuandu_4", "MineRewardSelectView");
              s_atlasSprite.Add("kqzd_ziyuandu_5", "MineRewardSelectView");
              s_atlasSprite.Add("kqzd_ziyuandu_xuanzhong", "MineRewardSelectView");
              s_atlasSprite.Add("chengjiu2_mz_CN", "MissionView");
              s_atlasSprite.Add("chengjiu2_mz_EN", "MissionView");
              s_atlasSprite.Add("chengjiu_mz_CN", "MissionView");
              s_atlasSprite.Add("chengjiu_mz_EN", "MissionView");
              s_atlasSprite.Add("gongxun_shuliangdi", "MissionView");
              s_atlasSprite.Add("richang2_mz_CN", "MissionView");
              s_atlasSprite.Add("richang2_mz_EN", "MissionView");
              s_atlasSprite.Add("richang_mz_CN", "MissionView");
              s_atlasSprite.Add("richang_mz_EN", "MissionView");
              s_atlasSprite.Add("ui_zhycbs_001_CN", "MistCallBossView");
              s_atlasSprite.Add("ui_zhycbs_001_EN", "MistCallBossView");
              s_atlasSprite.Add("ui_zhycbs_002", "MistCallBossView");
              s_atlasSprite.Add("ui_zhycbs_003", "MistCallBossView");
              s_atlasSprite.Add("ui_zhycbs_004", "MistCallBossView");
              s_atlasSprite.Add("common_wenzidi", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_bg_gx", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_bg_yh", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_biaoti_gx_CN", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_biaoti_gx_EN", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_biaoti_yh_CN", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_biaoti_yh_EN", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_button_da_CN", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_button_da_EN", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_button_xiao_CN", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_button_xiao_EN", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_button_yuan", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_caimi_jiantou", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_1", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_2", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_3", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_4", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_5", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_6", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_7", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_8", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_9", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_bei", "MistChooseBusinessWindow");
              s_atlasSprite.Add("mwsl_kapai_zheng", "MistChooseBusinessWindow");
              s_atlasSprite.Add("buff_citie", "MistForestBattleUI");
              s_atlasSprite.Add("buff_damage", "MistForestBattleUI");
              s_atlasSprite.Add("buff_defense", "MistForestBattleUI");
              s_atlasSprite.Add("buff_fixed", "MistForestBattleUI");
              s_atlasSprite.Add("buff_huicheng", "MistForestBattleUI");
              s_atlasSprite.Add("buff_hunluan", "MistForestBattleUI");
              s_atlasSprite.Add("buff_Invisible", "MistForestBattleUI");
              s_atlasSprite.Add("buff_mofadun", "MistForestBattleUI");
              s_atlasSprite.Add("buff_speed", "MistForestBattleUI");
              s_atlasSprite.Add("buff_weak", "MistForestBattleUI");
              s_atlasSprite.Add("buff_xiaoshengjuanzhou", "MistForestBattleUI");
              s_atlasSprite.Add("buff_yingshen", "MistForestBattleUI");
              s_atlasSprite.Add("buff_yingyan", "MistForestBattleUI");
              s_atlasSprite.Add("buff_zhaojiling", "MistForestBattleUI");
              s_atlasSprite.Add("buff_zhufujuanzhou ", "MistForestBattleUI");
              s_atlasSprite.Add("common_mwsl_bg_tanchuang", "MistForestBattleUI");
              s_atlasSprite.Add("ditu_icon_1", "MistForestBattleUI");
              s_atlasSprite.Add("ditu_icon_2", "MistForestBattleUI");
              s_atlasSprite.Add("ditu_icon_3", "MistForestBattleUI");
              s_atlasSprite.Add("ditu_icon_4", "MistForestBattleUI");
              s_atlasSprite.Add("ditu_icon_5", "MistForestBattleUI");
              s_atlasSprite.Add("float_dd_di1", "MistForestBattleUI");
              s_atlasSprite.Add("float_di2", "MistForestBattleUI");
              s_atlasSprite.Add("lianjinshi_0_1", "MistForestBattleUI");
              s_atlasSprite.Add("lianjinshi_0_2", "MistForestBattleUI");
              s_atlasSprite.Add("lianjinshi_0_3", "MistForestBattleUI");
              s_atlasSprite.Add("mist_blockgrid_tex_01", "MistForestBattleUI");
              s_atlasSprite.Add("mist_blockgrid_tex_02", "MistForestBattleUI");
              s_atlasSprite.Add("mist_blockgrid_tex_03", "MistForestBattleUI");
              s_atlasSprite.Add("mist_blockgrid_tex_04", "MistForestBattleUI");
              s_atlasSprite.Add("musl_bg_daditu", "MistForestBattleUI");
              s_atlasSprite.Add("musl_bg_xiaoditu", "MistForestBattleUI");
              s_atlasSprite.Add("musl_ditu_guanbi", "MistForestBattleUI");
              s_atlasSprite.Add("musl_ditu_kuang", "MistForestBattleUI");
              s_atlasSprite.Add("musl_jineng_1", "MistForestBattleUI");
              s_atlasSprite.Add("musl_jineng_2", "MistForestBattleUI");
              s_atlasSprite.Add("musl_jineng_3", "MistForestBattleUI");
              s_atlasSprite.Add("musl_jineng_4", "MistForestBattleUI");
              s_atlasSprite.Add("musl_jineng_5", "MistForestBattleUI");
              s_atlasSprite.Add("musl_jineng_6", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_anquanqu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_bg_daojishi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_bg_duihuakuang", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_bg_duihuakuang_jiantou", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_bg_jindutiao2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_bg_jineng", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_bg_touxiang_jindutiao", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_bg_xunluo", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_bobao", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_boss_bg_jindutiao", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_boss_jineng", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_botton_chuangjian", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_botton_weixuanzhong", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_botton_xuanzhong", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_buffdi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_button_duiwu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_button_quanbu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_daojudi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_baoxiangshu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_biaoqingdi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_jlsjindu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_mingzidi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_mingzifenge", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_paihang", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_renwu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_shuangbeikai", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_tishi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_toptouxiang", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_toptouxiang2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_touxiangkuang", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_wode", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_ysjindu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_di_zuduidi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_faguangdi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_fanhui", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_fengexian2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_biaoqing", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_boss", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_boss1", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_bossshijian", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_bossshijian_yishiqu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_bossyaoshi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_boss_kulou", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_boss_yishiqu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_chuangjian", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_duihuakuang", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_duijue1", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_duijue2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_duiwu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_duizhang", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_duizhanzhong", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_duizhanzhong_2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_fangdajing", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_fangdajing2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_fanhui", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_gantanhao", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_heping1", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_heping2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_jinbi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_jinglianshi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_jyg", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_liaotian", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_lueduo1", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_lueduo2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_mubiao", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_paihangbang", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_renwu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_shanghai", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_shengmingshi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_tianjia", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_tiaozhuan", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_tili", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_tongji", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_tuichu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_xiaohuizhang", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_yaogan", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_yaogan2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_zhaohuan_CN", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_zhaohuan_EN", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_icon_zuanshi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_jian", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_jindutiao_hong2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_jineng_1", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_jineng_2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_kuang_biaoqing", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_liaotian_xian", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_renwuwancheng_hongdi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_renwuwancheng_shang", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_renwuwancheng_xia", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_rwwc_CN", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_rwwc_di", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_rwwc_EN", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_shanchu", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_tx_klw", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_tx_slmw", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_tx_srh", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_tx_sxg", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xiaoditu_di", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xiaoditu_diren1", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xiaoditu_diren2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xiaoditu_duiyou1", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xiaoditu_duiyou2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xiaoditu_fanwei", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xiaoditu_mingcheng", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xiaoditu_ziji", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xjiantou", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xuetiao", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xuetiao03", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_xuetiaodi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_yaogan", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_yaogandi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_yaoqingdi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_yaoqingqizi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_zhandou_mz_1", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_zhandou_mz_2", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_zhandou_mz_3", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_zhaohuan_taizi", "MistForestBattleUI");
              s_atlasSprite.Add("mwsl_zhuangtaidi", "MistForestBattleUI");
              s_atlasSprite.Add("uieffect_glow_004", "MistForestBattleUI");
              s_atlasSprite.Add("uieffect_glow_006", "MistForestBattleUI");
              s_atlasSprite.Add("ui_mist_shop01", "MistForestBattleUI");
              s_atlasSprite.Add("ui_mist_shop02", "MistForestBattleUI");
              s_atlasSprite.Add("zhandou_bg_boss", "MistForestBattleUI");
              s_atlasSprite.Add("zhandou_bg_boss1", "MistForestBattleUI");
              s_atlasSprite.Add("common_icon_kaizhan", "MistForestEntry");
              s_atlasSprite.Add("common_icon_kuafupaihang", "MistForestEntry");
              s_atlasSprite.Add("common_icon_suo4", "MistForestEntry");
              s_atlasSprite.Add("mwslrk_di_xiao", "MistForestEntry");
              s_atlasSprite.Add("mwsl_bg_tab", "MistForestEntry");
              s_atlasSprite.Add("mwsl_di_jieshushijian", "MistForestEntry");
              s_atlasSprite.Add("mwsl_di_liebiao", "MistForestEntry");
              s_atlasSprite.Add("mwsl_icon_chakan", "MistForestEntry");
              s_atlasSprite.Add("mwsl_jxz_CN", "MistForestEntry");
              s_atlasSprite.Add("mwsl_jxz_EN", "MistForestEntry");
              s_atlasSprite.Add("mwsl_mask_kapai", "MistForestEntry");
              s_atlasSprite.Add("mwsl_tips_1", "MistForestEntry");
              s_atlasSprite.Add("mwsl_tips_2", "MistForestEntry");
              s_atlasSprite.Add("mwsl_tips_3", "MistForestEntry");
              s_atlasSprite.Add("mwsl_xuanzhong", "MistForestEntry");
              s_atlasSprite.Add("mwsl_ytg_CN", "MistForestEntry");
              s_atlasSprite.Add("mwsl_ytg_EN", "MistForestEntry");
              s_atlasSprite.Add("mwsl_ziyuandu_xuanzhong", "MistForestEntry");
              s_atlasSprite.Add("ui_mist_anniu01", "MistForestEntry");
              s_atlasSprite.Add("ui_mist_anniu02", "MistForestEntry");
              s_atlasSprite.Add("wanchengdubaoxiang", "MistForestEntry");
              s_atlasSprite.Add("mwsl_rukou_1", "MistForestEntry2");
              s_atlasSprite.Add("mwsl_rukou_2", "MistForestEntry2");
              s_atlasSprite.Add("mwsl_rukou_3", "MistForestEntry2");
              s_atlasSprite.Add("mwsl_rukou_4", "MistForestEntry2");
              s_atlasSprite.Add("mwsl_rukou_5", "MistForestEntry2");
              s_atlasSprite.Add("mwsl_bg", "MistForestEntry_NA");
              s_atlasSprite.Add("caodidiaoshu_0_1", "MistForestMap1");
              s_atlasSprite.Add("caodishibei1_0_1", "MistForestMap1");
              s_atlasSprite.Add("caodishibei2_0_1", "MistForestMap1");
              s_atlasSprite.Add("caodishibei3_0_1", "MistForestMap1");
              s_atlasSprite.Add("caodishibei4_0_1", "MistForestMap1");
              s_atlasSprite.Add("caodishibei5_0_1", "MistForestMap1");
              s_atlasSprite.Add("shandong_0_0", "MistForestMap1");
              s_atlasSprite.Add("shandong_0_1", "MistForestMap2");
              s_atlasSprite.Add("xuedidiaoshu0_0_1", "MistForestMap2");
              s_atlasSprite.Add("xuerennpc_0_1", "MistForestMap2");
              s_atlasSprite.Add("baoshi1_0_1", "MistForestMap3");
              s_atlasSprite.Add("baoshi2_0_1", "MistForestMap3");
              s_atlasSprite.Add("baoshi3_0_1", "MistForestMap3");
              s_atlasSprite.Add("common_icon_zhiye_diyu3", "MistForestMap3");
              s_atlasSprite.Add("common_icon_zhiye_manhuang3", "MistForestMap3");
              s_atlasSprite.Add("common_icon_zhiye_shenyuan3", "MistForestMap3");
              s_atlasSprite.Add("common_icon_zhiye_ziran3", "MistForestMap3");
              s_atlasSprite.Add("shamodiaoshu_0_1", "MistForestMap3");
              s_atlasSprite.Add("shibei1_0_1", "MistForestMap3");
              s_atlasSprite.Add("shibei2_0_1", "MistForestMap3");
              s_atlasSprite.Add("shibei_0_1", "MistForestMap3");
              s_atlasSprite.Add("shimendaoju1_0_1", "MistForestMap3");
              s_atlasSprite.Add("shimendaoju2_0_1", "MistForestMap3");
              s_atlasSprite.Add("shimendaoju3_0_1", "MistForestMap3");
              s_atlasSprite.Add("shimendaoju4_0_1", "MistForestMap3");
              s_atlasSprite.Add("shimen_0_0", "MistForestMap3");
              s_atlasSprite.Add("shitai1_0_1", "MistForestMap3");
              s_atlasSprite.Add("huizhang_0_1", "MistForestMap4");
              s_atlasSprite.Add("huoshandiaoshu_0_1", "MistForestMap4");
              s_atlasSprite.Add("lava_lord_warning_circle", "MistForestMap4");
              s_atlasSprite.Add("mianyidaoju_0_1", "MistForestMap4");
              s_atlasSprite.Add("rongdong_0_1", "MistForestMap4");
              s_atlasSprite.Add("shitai2_0_1", "MistForestMap4");
              s_atlasSprite.Add("zhaozediaoshu_0_1", "MistForestMap5");
              s_atlasSprite.Add("mwsl_chaokong_fangxiang", "MistForestNewbie");
              s_atlasSprite.Add("mwsl_chaokong_yuan1", "MistForestNewbie");
              s_atlasSprite.Add("mwsl_chaokong_yuan2", "MistForestNewbie");
              s_atlasSprite.Add("mwsl_zhandou_fangxiang", "MistForestNewbie");
              s_atlasSprite.Add("mwsl_zhandou_shou", "MistForestNewbie");
              s_atlasSprite.Add("zhuagui_button_gengduo", "MistGhostView");
              s_atlasSprite.Add("zhuagui_daojishidi", "MistGhostView");
              s_atlasSprite.Add("zhuagui_huodongjieshu_CN", "MistGhostView");
              s_atlasSprite.Add("zhuagui_huodongjieshu_EN", "MistGhostView");
              s_atlasSprite.Add("zhuagui_icon_gui_1", "MistGhostView");
              s_atlasSprite.Add("zhuagui_icon_gui_2", "MistGhostView");
              s_atlasSprite.Add("zhuagui_icon_gui_3", "MistGhostView");
              s_atlasSprite.Add("zhuagui_icon_jifen", "MistGhostView");
              s_atlasSprite.Add("zhuagui_jiludi", "MistGhostView");
              s_atlasSprite.Add("zhuagui_shijiandi", "MistGhostView");
              s_atlasSprite.Add("zhuagui_shuomingdi", "MistGhostView");
              s_atlasSprite.Add("zhuagui_bg", "MistGhostView_NA");
              s_atlasSprite.Add("dilao", "MistItemShop");
              s_atlasSprite.Add("huifuyaoji", "MistItemShop");
              s_atlasSprite.Add("huntertrap", "MistItemShop");
              s_atlasSprite.Add("Invisible", "MistItemShop");
              s_atlasSprite.Add("mist_delivery", "MistItemShop");
              s_atlasSprite.Add("mist_flash", "MistItemShop");
              s_atlasSprite.Add("mist_neutral", "MistItemShop");
              s_atlasSprite.Add("mist_speed", "MistItemShop");
              s_atlasSprite.Add("mist_speedall", "MistItemShop");
              s_atlasSprite.Add("mist_zuanshiyaoshi", "MistItemShop");
              s_atlasSprite.Add("mwsl_shangdian_daojudi", "MistItemShop");
              s_atlasSprite.Add("purify", "MistItemShop");
              s_atlasSprite.Add("Runaway", "MistItemShop");
              s_atlasSprite.Add("runestone", "MistItemShop");
              s_atlasSprite.Add("yingyanyaoji", "MistItemShop");
              s_atlasSprite.Add("zhufujuanzhou", "MistItemShop");
              s_atlasSprite.Add("migong_caoyuanmigong_CN", "MistMaze");
              s_atlasSprite.Add("migong_caoyuanmigong_EN", "MistMaze");
              s_atlasSprite.Add("migong_icon_libao", "MistMaze");
              s_atlasSprite.Add("migong_icon_suipian2", "MistMaze");
              s_atlasSprite.Add("mwsl_bg_tips", "MistNBTaskView");
              s_atlasSprite.Add("mwsl_biaoti_CN", "MistNBTaskView");
              s_atlasSprite.Add("mwsl_biaoti_EN", "MistNBTaskView");
              s_atlasSprite.Add("mwsl_djs_daojukuang", "MistNBTaskView");
              s_atlasSprite.Add("mwsl_djs_daojukuang_xz", "MistNBTaskView");
              s_atlasSprite.Add("icon_tequanka1", "MonthlyCard");
              s_atlasSprite.Add("icon_tequanka2", "MonthlyCard");
              s_atlasSprite.Add("ui_Monthly_010", "MonthlyCard");
              s_atlasSprite.Add("ui_Monthly_02", "MonthlyCard");
              s_atlasSprite.Add("ui_Monthly_05", "MonthlyCard");
              s_atlasSprite.Add("ui_Monthly_06", "MonthlyCard");
              s_atlasSprite.Add("ui_Monthly_07", "MonthlyCard");
              s_atlasSprite.Add("ui_Monthly_08", "MonthlyCard");
              s_atlasSprite.Add("ui_Monthly_09", "MonthlyCard");
              s_atlasSprite.Add("yk_di1", "MonthlyCard");
              s_atlasSprite.Add("yk_di2", "MonthlyCard");
              s_atlasSprite.Add("yk_di_youxianqi", "MonthlyCard");
              s_atlasSprite.Add("yk_gjyk_CN", "MonthlyCard");
              s_atlasSprite.Add("yk_gjyk_EN", "MonthlyCard");
              s_atlasSprite.Add("yk_icon_gaojiyueka", "MonthlyCard");
              s_atlasSprite.Add("yk_icon_putongyueka", "MonthlyCard");
              s_atlasSprite.Add("yk_shibeifanli1_CN", "MonthlyCard");
              s_atlasSprite.Add("yk_shibeifanli1_EN", "MonthlyCard");
              s_atlasSprite.Add("yk_shibeifanli2_CN", "MonthlyCard");
              s_atlasSprite.Add("yk_shibeifanli2_EN", "MonthlyCard");
              s_atlasSprite.Add("yk_ykbt_CN", "MonthlyCard");
              s_atlasSprite.Add("yk_ykbt_EN", "MonthlyCard");
              s_atlasSprite.Add("xsyd_dian1", "NewbeeIntroImage");
              s_atlasSprite.Add("xsyd_dian2", "NewbeeIntroImage");
              s_atlasSprite.Add("xsyd_dikuang", "NewbeeIntroImage");
              s_atlasSprite.Add("xsyd_kuangqu1_CN", "Newbeekuangqu");
              s_atlasSprite.Add("xsyd_kuangqu1_EN", "Newbeekuangqu");
              s_atlasSprite.Add("xsyd_kuangqu1_TW", "Newbeekuangqu");
              s_atlasSprite.Add("xsyd_kuangqu2_CN", "Newbeekuangqu");
              s_atlasSprite.Add("xsyd_kuangqu2_EN", "Newbeekuangqu");
              s_atlasSprite.Add("xsyd_kuangqu2_TW", "Newbeekuangqu");
              s_atlasSprite.Add("xsyd_kuangqu3_CN", "Newbeekuangqu");
              s_atlasSprite.Add("xsyd_kuangqu3_EN", "Newbeekuangqu");
              s_atlasSprite.Add("xsyd_kuangqu3_TW", "Newbeekuangqu");
              s_atlasSprite.Add("xsyd_mijing1_CN", "Newbeemijing");
              s_atlasSprite.Add("xsyd_mijing1_EN", "Newbeemijing");
              s_atlasSprite.Add("xsyd_mijing1_TW", "Newbeemijing");
              s_atlasSprite.Add("xsyd_mijing2_CN", "Newbeemijing");
              s_atlasSprite.Add("xsyd_mijing2_EN", "Newbeemijing");
              s_atlasSprite.Add("xsyd_mijing2_TW", "Newbeemijing");
              s_atlasSprite.Add("xsyd_mijing3_CN", "Newbeemijing");
              s_atlasSprite.Add("xsyd_mijing3_EN", "Newbeemijing");
              s_atlasSprite.Add("xsyd_mijing3_TW", "Newbeemijing");
              s_atlasSprite.Add("xsyd_miwusenlin2_CN", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin2_EN", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin2_TW", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin3_CN", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin3_EN", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin3_TW", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin4_CN", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin4_EN", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin4_TW", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin_CN", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin_EN", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_miwusenlin_TW", "Newbeemiwusenlin");
              s_atlasSprite.Add("xsyd_yuanzheng1_CN", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng1_EN", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng1_TW", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng2_CN", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng2_EN", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng2_TW", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng3_CN", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng3_EN", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng3_TW", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng4_CN", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng4_EN", "NewbeeTheWar");
              s_atlasSprite.Add("xsyd_yuanzheng4_TW", "NewbeeTheWar");
              s_atlasSprite.Add("yindao_di_tishi", "NewbeeUI");
              s_atlasSprite.Add("yindao_duihuandi", "NewbeeUI");
              s_atlasSprite.Add("yindao_icon_shou", "NewbeeUI");
              s_atlasSprite.Add("yindao_jiantou", "NewbeeUI");
              s_atlasSprite.Add("yindao_jixujiantou", "NewbeeUI");
              s_atlasSprite.Add("yindao_texiaoquan", "NewbeeUI");
              s_atlasSprite.Add("xsyd_ygzh1_CN", "Newbeeygzh");
              s_atlasSprite.Add("xsyd_ygzh1_EN", "Newbeeygzh");
              s_atlasSprite.Add("xsyd_ygzh1_TW", "Newbeeygzh");
              s_atlasSprite.Add("xsyd_ygzh2_CN", "Newbeeygzh");
              s_atlasSprite.Add("xsyd_ygzh2_EN", "Newbeeygzh");
              s_atlasSprite.Add("xsyd_ygzh2_TW", "Newbeeygzh");
              s_atlasSprite.Add("xsyd_yongqishilian1_CN", "Newbeeyqsl");
              s_atlasSprite.Add("xsyd_yongqishilian1_EN", "Newbeeyqsl");
              s_atlasSprite.Add("xsyd_yongqishilian1_TW", "Newbeeyqsl");
              s_atlasSprite.Add("xsyd_yongqishilian2_CN", "Newbeeyqsl");
              s_atlasSprite.Add("xsyd_yongqishilian2_EN", "Newbeeyqsl");
              s_atlasSprite.Add("xsyd_yongqishilian2_TW", "Newbeeyqsl");
              s_atlasSprite.Add("wdrq_di_waidi", "NewEnemyIntrusion");
              s_atlasSprite.Add("wdrq_icon_jifen", "NewEnemyIntrusion");
              s_atlasSprite.Add("wdrq_icon_libao", "NewEnemyIntrusion");
              s_atlasSprite.Add("wdrq_icon_waidi", "NewEnemyIntrusion");
              s_atlasSprite.Add("wdrq_jdt1", "NewEnemyIntrusion");
              s_atlasSprite.Add("wdrq_jdt2", "NewEnemyIntrusion");
              s_atlasSprite.Add("wdrq_tu_CN", "NewEnemyIntrusion");
              s_atlasSprite.Add("wdrq_tu_EN", "NewEnemyIntrusion");
              s_atlasSprite.Add("common_chenghao_1", "NewTitle");
              s_atlasSprite.Add("common_chenghao_2", "NewTitle");
              s_atlasSprite.Add("common_chenghao_3", "NewTitle");
              s_atlasSprite.Add("common_dianfeng_1", "NewTitle");
              s_atlasSprite.Add("common_dianfeng_1_zhezhao", "NewTitle");
              s_atlasSprite.Add("common_dianfeng_2", "NewTitle");
              s_atlasSprite.Add("common_dianfeng_3", "NewTitle");
              s_atlasSprite.Add("common_jingji_1", "NewTitle");
              s_atlasSprite.Add("common_jingji_1_zhezhao", "NewTitle");
              s_atlasSprite.Add("common_jingji_2", "NewTitle");
              s_atlasSprite.Add("common_jingji_3", "NewTitle");
              s_atlasSprite.Add("common_senlin_1", "NewTitle");
              s_atlasSprite.Add("common_senlin_2", "NewTitle");
              s_atlasSprite.Add("common_senlin_3", "NewTitle");
              s_atlasSprite.Add("common_yuanzheng_1", "NewTitle");
              s_atlasSprite.Add("common_yuanzheng_2", "NewTitle");
              s_atlasSprite.Add("common_yuanzheng_3", "NewTitle");
              s_atlasSprite.Add("jjc_chenghao_1", "NewTitle");
              s_atlasSprite.Add("jjc_chenghao_2", "NewTitle");
              s_atlasSprite.Add("jjc_chenghao_3", "NewTitle");
              s_atlasSprite.Add("jjc_chenghao_4", "NewTitle");
              s_atlasSprite.Add("jjc_chenghao_5", "NewTitle");
              s_atlasSprite.Add("jjc_chenghao_6", "NewTitle");
              s_atlasSprite.Add("common_xs_bg_cheng", "OfferReward");
              s_atlasSprite.Add("common_xs_bg_hong", "OfferReward");
              s_atlasSprite.Add("common_xs_bg_lan", "OfferReward");
              s_atlasSprite.Add("common_xs_bg_mingzi", "OfferReward");
              s_atlasSprite.Add("common_xs_bg_xinxi", "OfferReward");
              s_atlasSprite.Add("common_xs_bg_zi", "OfferReward");
              s_atlasSprite.Add("common_xs_xingxing", "OfferReward");
              s_atlasSprite.Add("common_xs_xingxing2", "OfferReward");
              s_atlasSprite.Add("xuanshang_adron_icon", "OfferReward");
              s_atlasSprite.Add("xuanshang_adron_icon02", "OfferReward");
              s_atlasSprite.Add("xuanshang_adron_title", "OfferReward");
              s_atlasSprite.Add("xuanshang_btn_shanchu", "OfferReward");
              s_atlasSprite.Add("xuanshang_frame_info", "OfferReward");
              s_atlasSprite.Add("xuanshang_frame_name", "OfferReward");
              s_atlasSprite.Add("xuanshang_line_fenge", "OfferReward");
              s_atlasSprite.Add("xuanshang_line_fenge02", "OfferReward");
              s_atlasSprite.Add("xuanshang_pata_zi", "OfferReward");
              s_atlasSprite.Add("xuanshang_yeqian_weixuan", "OfferReward");
              s_atlasSprite.Add("cwwt_di_xinxi", "PetDelegate");
              s_atlasSprite.Add("cwwt_di_zuida", "PetDelegate");
              s_atlasSprite.Add("cwwt_gongxi_CN", "PetDelegate");
              s_atlasSprite.Add("cwwt_gongxi_EN", "PetDelegate");
              s_atlasSprite.Add("cwwt_icon_renwudengji", "PetDelegate");
              s_atlasSprite.Add("cwwt_icon_renwudengjixing", "PetDelegate");
              s_atlasSprite.Add("cwwt_shengji1_CN", "PetDelegate");
              s_atlasSprite.Add("cwwt_shengji1_EN", "PetDelegate");
              s_atlasSprite.Add("cwwt_shengji_chibang", "PetDelegate");
              s_atlasSprite.Add("cwwt_shengji_di", "PetDelegate");
              s_atlasSprite.Add("cwwt_wenhao", "PetDelegate");
              s_atlasSprite.Add("grxx_xianshi_biaoqian", "PetDelegate");
              s_atlasSprite.Add("tequandengjitisheng_CN", "PetDelegate");
              s_atlasSprite.Add("tequandengjitisheng_EN", "PetDelegate");
              s_atlasSprite.Add("mlddb_bt_CN", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_bt_EN", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_bz", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_djs1", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_djs2", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_djs3", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_djs_di", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_guanbi", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_jies_CN", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_jies_EN", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_jl", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_ks_anniu", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_ks_btg", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_ks_zz", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_kuang", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_ml_1", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_ml_2", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_ml_3", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_ml_4", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_ml_5", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_phb", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_xingxing", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_xingxingh", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_xingxingz", "PetEscapeActivityView");
              s_atlasSprite.Add("mlddb_yxjm_txk", "PetEscapeActivityView");
              s_atlasSprite.Add("common_di_vip04", "PetFightSettleView");
              s_atlasSprite.Add("eff_jiesuan_zhuti_di", "PetFightSettleView");
              s_atlasSprite.Add("eff_jiesuan_zhuti_jian", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_bg_di_lose", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_bg_lose_text", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_bg_text", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_bg_xinxi", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_bg_xinxi_lose", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_icon_fang", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_icon_xiangqing", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_iocn_zhjt", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_settle_bg_di", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_jieshuzhandou_CN", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_jieshuzhandou_EN", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_CN", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_CN_01", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_CN_02", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_CN_03", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_CN_04", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_CN_05", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_CN_06", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_CN_07", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_EN", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_EN_01", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_EN_02", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_EN_03", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_lose_EN_04", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_ping_CN", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_ping_EN", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_win_CN", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_text_win_EN", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang01", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang02", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang03", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang04", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang04_01", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang04_02", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang04_03", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang05", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang05_01", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang06", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_chibang06_01", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_di", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_di02", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_jian", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_jian02", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_qi01", "PetFightSettleView");
              s_atlasSprite.Add("jiesuan_zhuti_qi02", "PetFightSettleView");
              s_atlasSprite.Add("shibai_fengexian", "PetFightSettleView");
              s_atlasSprite.Add("shibai_tishengkuang", "PetFightSettleView");
              s_atlasSprite.Add("shibai_tishengming", "PetFightSettleView");
              s_atlasSprite.Add("yz_shengli_xingxing1", "PetFightSettleView");
              s_atlasSprite.Add("yz_shengli_xingxing2", "PetFightSettleView");
              s_atlasSprite.Add("danmu_btn_tuichu", "PetFightView");
              s_atlasSprite.Add("uieff_zdzd_eff01", "PetFightView");
              s_atlasSprite.Add("uieff_zdzd_eff02", "PetFightView");
              s_atlasSprite.Add("zhandou_bg_bossjindutiao", "PetFightView");
              s_atlasSprite.Add("zhandou_bg_duihuakuang", "PetFightView");
              s_atlasSprite.Add("zhandou_bg_jindutiao_xiao", "PetFightView");
              s_atlasSprite.Add("zhandou_bg_molingtouxiang_xiao", "PetFightView");
              s_atlasSprite.Add("zhandou_button_1bei", "PetFightView");
              s_atlasSprite.Add("zhandou_button_2bei", "PetFightView");
              s_atlasSprite.Add("zhandou_button_tiaoguo", "PetFightView");
              s_atlasSprite.Add("zhandou_button_touxiang", "PetFightView");
              s_atlasSprite.Add("zhandou_button_zhuzhen", "PetFightView");
              s_atlasSprite.Add("zhandou_button_zidong", "PetFightView");
              s_atlasSprite.Add("zhandou_button_zidongzhong", "PetFightView");
              s_atlasSprite.Add("zhandou_difangshengyu", "PetFightView");
              s_atlasSprite.Add("zhandou_di_difang", "PetFightView");
              s_atlasSprite.Add("zhandou_di_difang2", "PetFightView");
              s_atlasSprite.Add("zhandou_di_kapai2", "PetFightView");
              s_atlasSprite.Add("zhandou_di_shijian", "PetFightView");
              s_atlasSprite.Add("zhandou_di_tishi", "PetFightView");
              s_atlasSprite.Add("zhandou_di_tishijian", "PetFightView");
              s_atlasSprite.Add("zhandou_di_wofang", "PetFightView");
              s_atlasSprite.Add("zhandou_di_wofang2", "PetFightView");
              s_atlasSprite.Add("zhandou_di_xuanxiang", "PetFightView");
              s_atlasSprite.Add("zhandou_di_xuanxiang2", "PetFightView");
              s_atlasSprite.Add("zhandou_di_xuanxiang3", "PetFightView");
              s_atlasSprite.Add("zhandou_di_xuanxiangjian", "PetFightView");
              s_atlasSprite.Add("zhandou_di_xuetiao", "PetFightView");
              s_atlasSprite.Add("zhandou_di_xuetiao1", "PetFightView");
              s_atlasSprite.Add("zhandou_duihuakuang", "PetFightView");
              s_atlasSprite.Add("zhandou_jindutiao_boss", "PetFightView");
              s_atlasSprite.Add("zhandou_jindutiao_boss_texiao", "PetFightView");
              s_atlasSprite.Add("zhandou_jindutiao_xiao", "PetFightView");
              s_atlasSprite.Add("zhandou_jingshi", "PetFightView");
              s_atlasSprite.Add("zhandou_mz_1", "PetFightView");
              s_atlasSprite.Add("zhandou_mz_2", "PetFightView");
              s_atlasSprite.Add("zhandou_mz_3", "PetFightView");
              s_atlasSprite.Add("zhandou_mz_kaishi_CN", "PetFightView");
              s_atlasSprite.Add("zhandou_mz_kaishi_EN", "PetFightView");
              s_atlasSprite.Add("zhandou_ruchangji_CN", "PetFightView");
              s_atlasSprite.Add("zhandou_ruchangji_EN", "PetFightView");
              s_atlasSprite.Add("zhandou_shuliangdi", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_bossxuetiao", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_di", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_di1", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_di2", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_di3", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_di4", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_difangcanxue", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_difangxuetiao", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_gezi", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_jidicanxue", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_jidixuetiao", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_nuqi", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_pinzhi_bai", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_pinzhi_cheng", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_pinzhi_di", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_pinzhi_hong", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_pinzhi_jia", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_pinzhi_lan", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_pinzhi_lv", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_pinzhi_zi", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_wofangcanxue", "PetFightView");
              s_atlasSprite.Add("zhandou_xuetiao_wofangxuetiao", "PetFightView");
              s_atlasSprite.Add("hadisi_fazhen", "PetTreasureView");
              s_atlasSprite.Add("hadis_button_gongfeng", "PetTreasureView");
              s_atlasSprite.Add("hads_baozang_CN", "PetTreasureView");
              s_atlasSprite.Add("hads_baozang_EN", "PetTreasureView");
              s_atlasSprite.Add("hads_button_guanbi", "PetTreasureView");
              s_atlasSprite.Add("hads_di", "PetTreasureView");
              s_atlasSprite.Add("hads_di_baoshi", "PetTreasureView");
              s_atlasSprite.Add("hads_faguangdi", "PetTreasureView");
              s_atlasSprite.Add("hads_gongfengmoling_CN", "PetTreasureView");
              s_atlasSprite.Add("hads_gongfengmoling_EN", "PetTreasureView");
              s_atlasSprite.Add("hads_hadisidi", "PetTreasureView");
              s_atlasSprite.Add("hads_hadisihuo", "PetTreasureView");
              s_atlasSprite.Add("hads_hadisijuese", "PetTreasureView");
              s_atlasSprite.Add("hads_huodongshijiandi", "PetTreasureView");
              s_atlasSprite.Add("hads_jiludi", "PetTreasureView");
              s_atlasSprite.Add("hads_qipaodi", "PetTreasureView");
              s_atlasSprite.Add("mljl_button_guanbi", "PetTurntableView");
              s_atlasSprite.Add("mljl_button_weixuan", "PetTurntableView");
              s_atlasSprite.Add("mljl_button_yixuan", "PetTurntableView");
              s_atlasSprite.Add("mljl_di", "PetTurntableView");
              s_atlasSprite.Add("mljl_di_gl", "PetTurntableView");
              s_atlasSprite.Add("mljl_di_jl", "PetTurntableView");
              s_atlasSprite.Add("mljl_di_paihang", "PetTurntableView");
              s_atlasSprite.Add("mljl_jifen", "PetTurntableView");
              s_atlasSprite.Add("mljl_mingzidi", "PetTurntableView");
              s_atlasSprite.Add("mljl_molingjianglin_CN", "PetTurntableView");
              s_atlasSprite.Add("mljl_molingjianglin_EN", "PetTurntableView");
              s_atlasSprite.Add("mwjl_button_yulan", "PetTurntableView");
              s_atlasSprite.Add("baixian_00000", "PetView");
              s_atlasSprite.Add("common_di_jinengzhuangshi", "PetView");
              s_atlasSprite.Add("common_di_mingcheng", "PetView");
              s_atlasSprite.Add("common_di_mingzi", "PetView");
              s_atlasSprite.Add("common_di_tipsbiaoti", "PetView");
              s_atlasSprite.Add("common_di_zhanli", "PetView");
              s_atlasSprite.Add("common_fuzhuml_CN", "PetView");
              s_atlasSprite.Add("common_fuzhuml_EN", "PetView");
              s_atlasSprite.Add("common_icon_dengji", "PetView");
              s_atlasSprite.Add("common_icon_jiban1", "PetView");
              s_atlasSprite.Add("common_icon_jiban2", "PetView");
              s_atlasSprite.Add("common_icon_jiechu_1", "PetView");
              s_atlasSprite.Add("common_icon_jiechu_2", "PetView");
              s_atlasSprite.Add("common_icon_xingchen", "PetView");
              s_atlasSprite.Add("common_icon_zhiyedi", "PetView");
              s_atlasSprite.Add("common_jiantou_xiajiang", "PetView");
              s_atlasSprite.Add("common_jiban_jia", "PetView");
              s_atlasSprite.Add("common_jiban_jinengkuang", "PetView");
              s_atlasSprite.Add("common_jiban_jineng_mask", "PetView");
              s_atlasSprite.Add("common_meigeml_CN", "PetView");
              s_atlasSprite.Add("common_meigeml_EN", "PetView");
              s_atlasSprite.Add("common_mz_zl_CN", "PetView");
              s_atlasSprite.Add("common_mz_zl_EN", "PetView");
              s_atlasSprite.Add("common_tankeml_CN", "PetView");
              s_atlasSprite.Add("common_tankeml_EN", "PetView");
              s_atlasSprite.Add("common_yuanchengml_CN", "PetView");
              s_atlasSprite.Add("common_yuanchengml_EN", "PetView");
              s_atlasSprite.Add("common_zhanshiml_CN", "PetView");
              s_atlasSprite.Add("common_zhanshiml_EN", "PetView");
              s_atlasSprite.Add("cwfs_fengexian", "PetView");
              s_atlasSprite.Add("cwsp_fenge", "PetView");
              s_atlasSprite.Add("cwsp_gz", "PetView");
              s_atlasSprite.Add("cwsp_ml", "PetView");
              s_atlasSprite.Add("cwsp_tishidi", "PetView");
              s_atlasSprite.Add("cwsp_tishidig", "PetView");
              s_atlasSprite.Add("cw_button_juexing", "PetView");
              s_atlasSprite.Add("cw_di_bsjj", "PetView");
              s_atlasSprite.Add("cw_di_bsxiangqian", "PetView");
              s_atlasSprite.Add("cw_di_fuwenbeijing", "PetView");
              s_atlasSprite.Add("cw_di_fuwenxiangqiankong1", "PetView");
              s_atlasSprite.Add("cw_di_fuwenxiangqiankong2", "PetView");
              s_atlasSprite.Add("cw_di_fuwenxiangqiankong3", "PetView");
              s_atlasSprite.Add("cw_di_fuwenxiangqiankong4", "PetView");
              s_atlasSprite.Add("cw_di_hui", "PetView");
              s_atlasSprite.Add("cw_di_juexing", "PetView");
              s_atlasSprite.Add("cw_di_shuxing", "PetView");
              s_atlasSprite.Add("cw_di_weizhishuijing", "PetView");
              s_atlasSprite.Add("cw_fenge", "PetView");
              s_atlasSprite.Add("cw_gongmdi", "PetView");
              s_atlasSprite.Add("cw_gongmdi2", "PetView");
              s_atlasSprite.Add("cw_gongming_liang", "PetView");
              s_atlasSprite.Add("cw_gongming_liang_an", "PetView");
              s_atlasSprite.Add("cw_gongm_biaotidi", "PetView");
              s_atlasSprite.Add("cw_icon_baoji", "PetView");
              s_atlasSprite.Add("cw_icon_baoshang", "PetView");
              s_atlasSprite.Add("cw_icon_baoshi1", "PetView");
              s_atlasSprite.Add("cw_icon_baoshi2", "PetView");
              s_atlasSprite.Add("cw_icon_fangsheng1", "PetView");
              s_atlasSprite.Add("cw_icon_fangsheng2", "PetView");
              s_atlasSprite.Add("cw_icon_fangyu", "PetView");
              s_atlasSprite.Add("cw_icon_fuwen1", "PetView");
              s_atlasSprite.Add("cw_icon_fuwen2", "PetView");
              s_atlasSprite.Add("cw_icon_gongji", "PetView");
              s_atlasSprite.Add("cw_icon_gongming1", "PetView");
              s_atlasSprite.Add("cw_icon_gongming2", "PetView");
              s_atlasSprite.Add("cw_icon_jiantou", "PetView");
              s_atlasSprite.Add("cw_icon_jinjie1", "PetView");
              s_atlasSprite.Add("cw_icon_jinjie2", "PetView");
              s_atlasSprite.Add("cw_icon_juexing1", "PetView");
              s_atlasSprite.Add("cw_icon_juexing2", "PetView");
              s_atlasSprite.Add("cw_icon_mingwen1", "PetView");
              s_atlasSprite.Add("cw_icon_mingwen2", "PetView");
              s_atlasSprite.Add("cw_icon_mingzhong", "PetView");
              s_atlasSprite.Add("cw_icon_mubiao", "PetView");
              s_atlasSprite.Add("cw_icon_shanbi", "PetView");
              s_atlasSprite.Add("cw_icon_shengming", "PetView");
              s_atlasSprite.Add("cw_icon_shengping", "PetView");
              s_atlasSprite.Add("cw_icon_shudu", "PetView");
              s_atlasSprite.Add("cw_icon_shuxing1", "PetView");
              s_atlasSprite.Add("cw_icon_shuxing2", "PetView");
              s_atlasSprite.Add("cw_icon_suipian1", "PetView");
              s_atlasSprite.Add("cw_icon_suipian2", "PetView");
              s_atlasSprite.Add("cw_icon_sxzl", "PetView");
              s_atlasSprite.Add("cw_icon_tujian1", "PetView");
              s_atlasSprite.Add("cw_icon_tujian2", "PetView");
              s_atlasSprite.Add("cw_icon_xiaosuo", "PetView");
              s_atlasSprite.Add("cw_jinduqiu", "PetView");
              s_atlasSprite.Add("cw_jinengdengjidi", "PetView");
              s_atlasSprite.Add("cw_juexing_bg", "PetView");
              s_atlasSprite.Add("cw_juexing_bg1", "PetView");
              s_atlasSprite.Add("cw_juexing_bg2", "PetView");
              s_atlasSprite.Add("cw_juexing_bg2_h", "PetView");
              s_atlasSprite.Add("cw_juexing_bg2_lv", "PetView");
              s_atlasSprite.Add("cw_juexing_bg5", "PetView");
              s_atlasSprite.Add("cw_juexing_bg_glow1", "PetView");
              s_atlasSprite.Add("cw_leixingdi", "PetView");
              s_atlasSprite.Add("cw_mingwen_d2", "PetView");
              s_atlasSprite.Add("cw_mingwen_k", "PetView");
              s_atlasSprite.Add("cw_mz_bishaji_CN", "PetView");
              s_atlasSprite.Add("cw_mz_bishaji_EN", "PetView");
              s_atlasSprite.Add("cw_mz_jinhuaji_CN", "PetView");
              s_atlasSprite.Add("cw_mz_jinhuaji_EN", "PetView");
              s_atlasSprite.Add("cw_mz_ruchangji_CN", "PetView");
              s_atlasSprite.Add("cw_mz_ruchangji_EN", "PetView");
              s_atlasSprite.Add("cw_pinzhi_chuanshuo1", "PetView");
              s_atlasSprite.Add("cw_pinzhi_chuanshuo2", "PetView");
              s_atlasSprite.Add("cw_pinzhi_jingying1", "PetView");
              s_atlasSprite.Add("cw_pinzhi_jingying2", "PetView");
              s_atlasSprite.Add("cw_pinzhi_lv1", "PetView");
              s_atlasSprite.Add("cw_pinzhi_putong1", "PetView");
              s_atlasSprite.Add("cw_pinzhi_shishi1", "PetView");
              s_atlasSprite.Add("cw_pinzhi_shishi2", "PetView");
              s_atlasSprite.Add("cw_pinzhi_xiyou1", "PetView");
              s_atlasSprite.Add("cw_pinzhi_xiyou2", "PetView");
              s_atlasSprite.Add("cw_xingcdi", "PetView");
              s_atlasSprite.Add("cw_zhiwei_fuzhu", "PetView");
              s_atlasSprite.Add("cw_zhiwei_tanke", "PetView");
              s_atlasSprite.Add("cw_zhiwei_yuancheng", "PetView");
              s_atlasSprite.Add("cw_zhiwei_zhanshi", "PetView");
              s_atlasSprite.Add("cw_zuduizhong", "PetView");
              s_atlasSprite.Add("fx_quan_Image", "PetView");
              s_atlasSprite.Add("grxx_ceng", "PetView");
              s_atlasSprite.Add("grxx_lan", "PetView");
              s_atlasSprite.Add("grxx_lv", "PetView");
              s_atlasSprite.Add("grxx_zi", "PetView");
              s_atlasSprite.Add("jiban_bg", "PetView");
              s_atlasSprite.Add("jiban_di_huawen", "PetView");
              s_atlasSprite.Add("jiban_di_xinxi", "PetView");
              s_atlasSprite.Add("jiban_mask", "PetView");
              s_atlasSprite.Add("jinhua_bg_mask", "PetView");
              s_atlasSprite.Add("jinhua_kuang", "PetView");
              s_atlasSprite.Add("jinjie_zhiyedi", "PetView");
              s_atlasSprite.Add("jinjie_zhiyedi_xuanz", "PetView");
              s_atlasSprite.Add("juexingchenggong_di", "PetView");
              s_atlasSprite.Add("juexingchenggong_mz_CN", "PetView");
              s_atlasSprite.Add("juexingchenggong_mz_EN", "PetView");
              s_atlasSprite.Add("juexingshibai_mz_juexing_CN", "PetView");
              s_atlasSprite.Add("juexingshibai_mz_juexing_EN", "PetView");
              s_atlasSprite.Add("moling_bg_xinxi", "PetView");
              s_atlasSprite.Add("moling_icon_jinhua", "PetView");
              s_atlasSprite.Add("moling_zuiqiangzhanli_CN", "PetView");
              s_atlasSprite.Add("moling_zuiqiangzhanli_EN", "PetView");
              s_atlasSprite.Add("qiu1", "PetView");
              s_atlasSprite.Add("qiu2", "PetView");
              s_atlasSprite.Add("qq", "PetView");
              s_atlasSprite.Add("taozhuangjihuochenggong_CN", "PetView");
              s_atlasSprite.Add("taozhuangjihuochenggong_EN", "PetView");
              s_atlasSprite.Add("taozhuangjihuochenggong_glow_CN", "PetView");
              s_atlasSprite.Add("taozhuangjihuochenggong_glow_EN", "PetView");
              s_atlasSprite.Add("uieff_jxcg_glow_CN", "PetView");
              s_atlasSprite.Add("uieff_jxcg_glow_EN", "PetView");
              s_atlasSprite.Add("wuqi_bg_tishi", "PetView");
              s_atlasSprite.Add("wuqi_hecheng_bg", "PetView");
              s_atlasSprite.Add("xinjinneg_di1", "PetView");
              s_atlasSprite.Add("xinjinneg_di2", "PetView");
              s_atlasSprite.Add("xinjinneg_di3", "PetView");
              s_atlasSprite.Add("xinjinneg_di4", "PetView");
              s_atlasSprite.Add("xinjinneg_zi_CN", "PetView");
              s_atlasSprite.Add("xinjinneg_zi_EN", "PetView");
              s_atlasSprite.Add("yidacheng_CN", "PetView");
              s_atlasSprite.Add("yidacheng_EN", "PetView");
              s_atlasSprite.Add("common_xld_bg_1", "PetView_NA");
              s_atlasSprite.Add("ui_Killshot_4032_tex001", "PetWarcryEffectBg");
              s_atlasSprite.Add("ui_Killshot_4032_tex002", "PetWarcryEffectBg");
              s_atlasSprite.Add("zhandou_bqds_di", "PetWarcryEffectBg");
              s_atlasSprite.Add("zhandou_cszg_di", "PetWarcryEffectBg");
              s_atlasSprite.Add("zhandou_sjr_di", "PetWarcryEffectBg");
              s_atlasSprite.Add("zhandou_wejl_di", "PetWarcryEffectBg");
              s_atlasSprite.Add("zhandou_bqds_dh_CN", "PetWarcryEffectWord");
              s_atlasSprite.Add("zhandou_bqds_dh_EN", "PetWarcryEffectWord");
              s_atlasSprite.Add("zhandou_cszg_dh_CN", "PetWarcryEffectWord");
              s_atlasSprite.Add("zhandou_cszg_dh_EN", "PetWarcryEffectWord");
              s_atlasSprite.Add("zhandou_sjr_dh_CN", "PetWarcryEffectWord");
              s_atlasSprite.Add("zhandou_sjr_dh_EN", "PetWarcryEffectWord");
              s_atlasSprite.Add("zhandou_wejl_dh_CN", "PetWarcryEffectWord");
              s_atlasSprite.Add("zhandou_wejl_dh_EN", "PetWarcryEffectWord");
              s_atlasSprite.Add("hd_bg_jffb_glow1", "PointInstance");
              s_atlasSprite.Add("hd_bianwen", "PointInstance");
              s_atlasSprite.Add("hd_huodongfuben_suo", "PointInstance");
              s_atlasSprite.Add("hd_icon_integral", "PointInstance");
              s_atlasSprite.Add("hd_icon_xian2", "PointInstance");
              s_atlasSprite.Add("hd_bg_jffb", "PointInstance_NA");
              s_atlasSprite.Add("tongyong_button_guanbi", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_button", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_cai1", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_cai2", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_cai3", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_cai4", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_chaozhi_CN", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_chaozhi_EN", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_di", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_jiangli", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_ren", "PopupMissionWindow");
              s_atlasSprite.Add("tongyong_fanli_shijian", "PopupMissionWindow");
              s_atlasSprite.Add("beizhan_di_jineng", "PrepareWar");
              s_atlasSprite.Add("beizhan_di_yizhufang", "PrepareWar");
              s_atlasSprite.Add("beizhan_jdt", "PrepareWar");
              s_atlasSprite.Add("beizhan_jdt2", "PrepareWar");
              s_atlasSprite.Add("beizhan_jineng1_CN", "PrepareWar");
              s_atlasSprite.Add("beizhan_jineng1_EN", "PrepareWar");
              s_atlasSprite.Add("beizhan_jineng2_CN", "PrepareWar");
              s_atlasSprite.Add("beizhan_jineng2_EN", "PrepareWar");
              s_atlasSprite.Add("beizhan_jineng_miaoshu", "PrepareWar");
              s_atlasSprite.Add("beizhan_Team1_CN", "PrepareWar");
              s_atlasSprite.Add("beizhan_Team1_EN", "PrepareWar");
              s_atlasSprite.Add("beizhan_Team2_CN", "PrepareWar");
              s_atlasSprite.Add("beizhan_Team2_EN", "PrepareWar");
              s_atlasSprite.Add("beizhan_Team3_CN", "PrepareWar");
              s_atlasSprite.Add("beizhan_Team3_EN", "PrepareWar");
              s_atlasSprite.Add("common_di_biaoti1", "PrepareWar");
              s_atlasSprite.Add("common_di_jineng2_xuanzhong", "PrepareWar");
              s_atlasSprite.Add("jiban_di_jiantou_hong", "PrepareWar");
              s_atlasSprite.Add("jiban_di_jiantou_huang", "PrepareWar");
              s_atlasSprite.Add("jiban_di_jiantou_lv", "PrepareWar");
              s_atlasSprite.Add("jiban_di_jiantou_zi", "PrepareWar");
              s_atlasSprite.Add("jingjichang_beizhan_shufengex", "PrepareWar");
              s_atlasSprite.Add("jingjichang_beizhan_weixuanzhong", "PrepareWar");
              s_atlasSprite.Add("jingjichang_beizhan_xuanzhong", "PrepareWar");
              s_atlasSprite.Add("tequan_dizuo_hong", "PrivilegeCard");
              s_atlasSprite.Add("tequan_dizuo_huang", "PrivilegeCard");
              s_atlasSprite.Add("tequan_di_hong", "PrivilegeCard");
              s_atlasSprite.Add("tequan_di_huang", "PrivilegeCard");
              s_atlasSprite.Add("tequan_frame_hong", "PrivilegeCard");
              s_atlasSprite.Add("tequan_frame_huang", "PrivilegeCard");
              s_atlasSprite.Add("tequan_frame_name_hong", "PrivilegeCard");
              s_atlasSprite.Add("tequan_frame_name_huang", "PrivilegeCard");
              s_atlasSprite.Add("tequan_icon_lan", "PrivilegeCard");
              s_atlasSprite.Add("tequan_icon_lv", "PrivilegeCard");
              s_atlasSprite.Add("common_huizhang_1", "QualifyingView");
              s_atlasSprite.Add("common_huizhang_2", "QualifyingView");
              s_atlasSprite.Add("common_huizhang_3", "QualifyingView");
              s_atlasSprite.Add("common_huizhang_4", "QualifyingView");
              s_atlasSprite.Add("common_huizhang_5", "QualifyingView");
              s_atlasSprite.Add("common_huizhang_6", "QualifyingView");
              s_atlasSprite.Add("common_huizhang_7", "QualifyingView");
              s_atlasSprite.Add("pipei_dizuo_jingji", "QualifyingView");
              s_atlasSprite.Add("pipei_flag", "QualifyingView");
              s_atlasSprite.Add("pipei_frame_buff", "QualifyingView");
              s_atlasSprite.Add("pipei_frame_dengdai", "QualifyingView");
              s_atlasSprite.Add("pipei_frame_icon", "QualifyingView");
              s_atlasSprite.Add("pipei_frame_jiesuan", "QualifyingView");
              s_atlasSprite.Add("pipei_frame_name", "QualifyingView");
              s_atlasSprite.Add("pipei_frame_room", "QualifyingView");
              s_atlasSprite.Add("pipei_frame_shengli", "QualifyingView");
              s_atlasSprite.Add("pipei_frame_title", "QualifyingView");
              s_atlasSprite.Add("pipei_frame_zhandou", "QualifyingView");
              s_atlasSprite.Add("pipei_icon_paiming", "QualifyingView");
              s_atlasSprite.Add("pipei_line_fenge", "QualifyingView");
              s_atlasSprite.Add("pipei_text_tishi", "QualifyingView");
              s_atlasSprite.Add("pipei_yeqian_01", "QualifyingView");
              s_atlasSprite.Add("pipei_yeqian_02", "QualifyingView");
              s_atlasSprite.Add("ppjjc_duanwei_xz", "QualifyingView");
              s_atlasSprite.Add("ppjjc_icon_duanwei", "QualifyingView");
              s_atlasSprite.Add("ppjjc_jiangli2_CN", "QualifyingView");
              s_atlasSprite.Add("ppjjc_jiangli2_EN", "QualifyingView");
              s_atlasSprite.Add("ppjjc_jiangli_CN", "QualifyingView");
              s_atlasSprite.Add("ppjjc_jiangli_EN", "QualifyingView");
              s_atlasSprite.Add("ppjjc_jiangli_guang", "QualifyingView");
              s_atlasSprite.Add("ppjjc_pipeizhong_CN", "QualifyingView");
              s_atlasSprite.Add("ppjjc_pipeizhong_EN", "QualifyingView");
              s_atlasSprite.Add("ppjjc_pip_di_1", "QualifyingView");
              s_atlasSprite.Add("ppjjc_pip_di_2", "QualifyingView");
              s_atlasSprite.Add("ppjjc_qizi", "QualifyingView");
              s_atlasSprite.Add("ppjjc_qizibt", "QualifyingView");
              s_atlasSprite.Add("ppjjc_qizi_fenge", "QualifyingView");
              s_atlasSprite.Add("ppjjc_saijixianding_CN", "QualifyingView");
              s_atlasSprite.Add("ppjjc_saijixianding_EN", "QualifyingView");
              s_atlasSprite.Add("ppjjc_zhanshenzhidun_CN", "QualifyingView");
              s_atlasSprite.Add("ppjjc_zhanshenzhidun_EN", "QualifyingView");
              s_atlasSprite.Add("ppjj_duanwei2_CN", "QualifyingView");
              s_atlasSprite.Add("ppjj_duanwei2_EN", "QualifyingView");
              s_atlasSprite.Add("ppjj_duanwei_CN", "QualifyingView");
              s_atlasSprite.Add("ppjj_duanwei_EN", "QualifyingView");
              s_atlasSprite.Add("ppjjc_bg", "QualifyingView_NA");
              s_atlasSprite.Add("ppjjc_duanwei_di", "QualifyingView_NA");
              s_atlasSprite.Add("ppjjc_jiangli_di", "QualifyingView_NA");
              s_atlasSprite.Add("hd_zlphb_CN", "RankActivityPage");
              s_atlasSprite.Add("hd_zlphb_EN", "RankActivityPage");
              s_atlasSprite.Add("yz_zhanqian_biaotizs", "ReadyFightViewNew");
              s_atlasSprite.Add("yz_zhanqian_di", "ReadyFightViewNew");
              s_atlasSprite.Add("yz_zhanqian_di_hong", "ReadyFightViewNew");
              s_atlasSprite.Add("yz_zhanqian_di_hong2", "ReadyFightViewNew");
              s_atlasSprite.Add("yz_zhanqian_di_hong3", "ReadyFightViewNew");
              s_atlasSprite.Add("yz_zhanqian_di_lan", "ReadyFightViewNew");
              s_atlasSprite.Add("yz_zhanqian_di_lan2", "ReadyFightViewNew");
              s_atlasSprite.Add("yz_zhanqian_di_lan3", "ReadyFightViewNew");
              s_atlasSprite.Add("yz_zhanqian_di_shaixuan", "ReadyFightViewNew");
              s_atlasSprite.Add("yz_zhanqian_lianzi", "ReadyFightViewNew");
              s_atlasSprite.Add("yz_zhanqian_tilidi", "ReadyFightViewNew");
              s_atlasSprite.Add("czfl_di", "RechargeRebate");
              s_atlasSprite.Add("czfl_di1", "RechargeRebate");
              s_atlasSprite.Add("czfl_di1_glow", "RechargeRebate");
              s_atlasSprite.Add("czfl_di2", "RechargeRebate");
              s_atlasSprite.Add("czfl_di3", "RechargeRebate");
              s_atlasSprite.Add("czfl_mz1_CN", "RechargeRebate");
              s_atlasSprite.Add("czfl_mz1_EN", "RechargeRebate");
              s_atlasSprite.Add("czfl_mz_CN", "RechargeRebate");
              s_atlasSprite.Add("czfl_mz_EN", "RechargeRebate");
              s_atlasSprite.Add("chongzhi_button", "RechargeView");
              s_atlasSprite.Add("chongzhi_button1", "RechargeView");
              s_atlasSprite.Add("chongzhi_button_free", "RechargeView");
              s_atlasSprite.Add("chongzhi_button_gn", "RechargeView");
              s_atlasSprite.Add("chongzhi_di", "RechargeView");
              s_atlasSprite.Add("chongzhi_di_bg1", "RechargeView");
              s_atlasSprite.Add("chongzhi_di_bg2", "RechargeView");
              s_atlasSprite.Add("chongzhi_di_bg3", "RechargeView");
              s_atlasSprite.Add("chongzhi_di_bg4", "RechargeView");
              s_atlasSprite.Add("chongzhi_di_tishi", "RechargeView");
              s_atlasSprite.Add("chongzhi_di_zhezhao", "RechargeView");
              s_atlasSprite.Add("chongzhi_icon_mojing_1", "RechargeView");
              s_atlasSprite.Add("chongzhi_icon_mojing_2", "RechargeView");
              s_atlasSprite.Add("chongzhi_icon_mojing_3", "RechargeView");
              s_atlasSprite.Add("chongzhi_icon_mojing_4", "RechargeView");
              s_atlasSprite.Add("chongzhi_icon_mojing_5", "RechargeView");
              s_atlasSprite.Add("chongzhi_icon_mojing_6", "RechargeView");
              s_atlasSprite.Add("chongzhi_icon_mojing_7", "RechargeView");
              s_atlasSprite.Add("chongzhi_icon_mojing_8", "RechargeView");
              s_atlasSprite.Add("chongzhi_kuangk1", "RechargeView");
              s_atlasSprite.Add("chongzhi_kuangk2", "RechargeView");
              s_atlasSprite.Add("chongzhi_libao_di", "RechargeView");
              s_atlasSprite.Add("chongzhi_libao_di_zhezhao", "RechargeView");
              s_atlasSprite.Add("chongzhi_ren", "RechargeView");
              s_atlasSprite.Add("chongzhi_ren1", "RechargeView");
              s_atlasSprite.Add("chongzhi_ren2", "RechargeView");
              s_atlasSprite.Add("chongzhi_ren3", "RechargeView");
              s_atlasSprite.Add("chongzhi_shouqin", "RechargeView");
              s_atlasSprite.Add("chongzhi_yk_1", "RechargeView");
              s_atlasSprite.Add("chongzhi_yk_2", "RechargeView");
              s_atlasSprite.Add("czfl_bg", "RechargeView");
              s_atlasSprite.Add("lb_mf_CN", "RechargeView");
              s_atlasSprite.Add("lb_mf_EN", "RechargeView");
              s_atlasSprite.Add("lb_mlrx_CN", "RechargeView");
              s_atlasSprite.Add("lb_mlrx_EN", "RechargeView");
              s_atlasSprite.Add("lb_xsfw_CN", "RechargeView");
              s_atlasSprite.Add("lb_xsfw_EN", "RechargeView");
              s_atlasSprite.Add("lb_xsml_CN", "RechargeView");
              s_atlasSprite.Add("lb_xsml_EN", "RechargeView");
              s_atlasSprite.Add("lb_xsqy_CN", "RechargeView");
              s_atlasSprite.Add("lb_xsqy_EN", "RechargeView");
              s_atlasSprite.Add("lb_xszh_CN", "RechargeView");
              s_atlasSprite.Add("lb_xszh_EN", "RechargeView");
              s_atlasSprite.Add("shangcheng1_zc_CN", "RechargeView");
              s_atlasSprite.Add("shangcheng1_zc_EN", "RechargeView");
              s_atlasSprite.Add("shangcheng_bg_banner", "RechargeView");
              s_atlasSprite.Add("shangcheng_bg_daoju", "RechargeView");
              s_atlasSprite.Add("shangcheng_bg_dengji", "RechargeView");
              s_atlasSprite.Add("shangcheng_bg_fanbei", "RechargeView");
              s_atlasSprite.Add("shangcheng_bg_xinxi", "RechargeView");
              s_atlasSprite.Add("shangcheng_button_huang", "RechargeView");
              s_atlasSprite.Add("shangcheng_cwzgd_CN", "RechargeView");
              s_atlasSprite.Add("shangcheng_cwzgd_EN", "RechargeView");
              s_atlasSprite.Add("shangcheng_guang", "RechargeView");
              s_atlasSprite.Add("shangcheng_icon_vip", "RechargeView");
              s_atlasSprite.Add("shangcheng_scfb_CN", "RechargeView");
              s_atlasSprite.Add("shangcheng_scfb_EN", "RechargeView");
              s_atlasSprite.Add("shangcheng_tequan_CN", "RechargeView");
              s_atlasSprite.Add("shangcheng_tequan_EN", "RechargeView");
              s_atlasSprite.Add("shangcheng_tq_CN", "RechargeView");
              s_atlasSprite.Add("shangcheng_tq_EN", "RechargeView");
              s_atlasSprite.Add("shangcheng_zc_CN", "RechargeView");
              s_atlasSprite.Add("shangcheng_zc_EN", "RechargeView");
              s_atlasSprite.Add("yk_cz1_CN", "RechargeView");
              s_atlasSprite.Add("yk_cz1_EN", "RechargeView");
              s_atlasSprite.Add("yk_cz_CN", "RechargeView");
              s_atlasSprite.Add("yk_cz_EN", "RechargeView");
              s_atlasSprite.Add("yk_lb1_CN", "RechargeView");
              s_atlasSprite.Add("yk_lb1_EN", "RechargeView");
              s_atlasSprite.Add("yk_lb_CN", "RechargeView");
              s_atlasSprite.Add("yk_lb_EN", "RechargeView");
              s_atlasSprite.Add("yk_tq1_CN", "RechargeView");
              s_atlasSprite.Add("yk_tq1_EN", "RechargeView");
              s_atlasSprite.Add("yk_tqk1_CN", "RechargeView");
              s_atlasSprite.Add("yk_tqk1_EN", "RechargeView");
              s_atlasSprite.Add("yk_tqk_CN", "RechargeView");
              s_atlasSprite.Add("yk_tqk_EN", "RechargeView");
              s_atlasSprite.Add("yk_tq_CN", "RechargeView");
              s_atlasSprite.Add("yk_tq_EN", "RechargeView");
              s_atlasSprite.Add("yk_yk1_CN", "RechargeView");
              s_atlasSprite.Add("yk_yk1_EN", "RechargeView");
              s_atlasSprite.Add("yk_yk_CN", "RechargeView");
              s_atlasSprite.Add("yk_yk_EN", "RechargeView");
              s_atlasSprite.Add("zhifu_weixin", "RechargeView");
              s_atlasSprite.Add("zhifu_zhifubao", "RechargeView");
              s_atlasSprite.Add("chongzhi_di_bg", "RechargeView_NA");
              s_atlasSprite.Add("chongzhi_kuangk", "RechargeView_NA");
              s_atlasSprite.Add("ryzl_bantoudi", "RedPacketView");
              s_atlasSprite.Add("ryzl_dabohongbaoyu_CN", "RedPacketView");
              s_atlasSprite.Add("ryzl_dabohongbaoyu_EN", "RedPacketView");
              s_atlasSprite.Add("ryzl_daojishiguang", "RedPacketView");
              s_atlasSprite.Add("ryzl_guangxian", "RedPacketView");
              s_atlasSprite.Add("ryzl_hongbaoyudi", "RedPacketView");
              s_atlasSprite.Add("ryzl_hongbaoyu_button", "RedPacketView");
              s_atlasSprite.Add("zyfb_fengexian", "ResourceBattleView");
              s_atlasSprite.Add("zyfb_fubenfuwen", "ResourceBattleView");
              s_atlasSprite.Add("zyfb_fubenjuexing", "ResourceBattleView");
              s_atlasSprite.Add("zyfb_fubenmoshi", "ResourceBattleView");
              s_atlasSprite.Add("zyfb_fuben_linghun", "ResourceBattleView");
              s_atlasSprite.Add("zyfb_fuben_shengming", "ResourceBattleView");
              s_atlasSprite.Add("zyfb_zhezhao", "ResourceBattleView");
              s_atlasSprite.Add("zyfb_bg", "ResourceBattleView_NA");
              s_atlasSprite.Add("common_button_bianji", "RoleInfo");
              s_atlasSprite.Add("common_di_vip", "RoleInfo");
              s_atlasSprite.Add("common_di_vip3", "RoleInfo");
              s_atlasSprite.Add("eff_common_di_vip_01", "RoleInfo");
              s_atlasSprite.Add("fankui2_mz_CN", "RoleInfo");
              s_atlasSprite.Add("fankui_mz_CN", "RoleInfo");
              s_atlasSprite.Add("grxx_diyiming_jiangbei", "RoleInfo");
              s_atlasSprite.Add("grxx_di_cheng", "RoleInfo");
              s_atlasSprite.Add("grxx_di_dengji", "RoleInfo");
              s_atlasSprite.Add("grxx_di_hong", "RoleInfo");
              s_atlasSprite.Add("grxx_di_lan", "RoleInfo");
              s_atlasSprite.Add("grxx_di_touxiangk", "RoleInfo");
              s_atlasSprite.Add("grxx_di_touxiangkuang", "RoleInfo");
              s_atlasSprite.Add("grxx_di_zi", "RoleInfo");
              s_atlasSprite.Add("grxx_fengexian", "RoleInfo");
              s_atlasSprite.Add("grxx_icon_duihuan", "RoleInfo");
              s_atlasSprite.Add("grxx_icon_gantanhao", "RoleInfo");
              s_atlasSprite.Add("grxx_icon_jiemian", "RoleInfo");
              s_atlasSprite.Add("grxx_icon_kefu", "RoleInfo");
              s_atlasSprite.Add("grxx_icon_renzhengchenggong", "RoleInfo");
              s_atlasSprite.Add("grxx_icon_tuisong", "RoleInfo");
              s_atlasSprite.Add("grxx_icon_yinxiao", "RoleInfo");
              s_atlasSprite.Add("grxx_icon_yinyue", "RoleInfo");
              s_atlasSprite.Add("grxx_icon_yuyan", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_chenghao2_CN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_chenghao2_EN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_chenghao_CN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_chenghao_EN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_huobankongjian_CN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_huobankongjian_EN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_touxiang2_CN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_touxiang2_EN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_touxiangkuang2_CN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_touxiangkuang2_EN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_touxiangkuang_CN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_touxiangkuang_EN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_touxiang_CN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_touxiang_EN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_xitongshezhi_CN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_xitongshezhi_EN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_zhanghaoshezhi_CN", "RoleInfo");
              s_atlasSprite.Add("grxx_mz_zhanghaoshezhi_EN", "RoleInfo");
              s_atlasSprite.Add("grxx_xuankuang", "RoleInfo");
              s_atlasSprite.Add("grxx_xuankuangdi", "RoleInfo");
              s_atlasSprite.Add("leitai_fengexian", "RoleInfo");
              s_atlasSprite.Add("leitai_frame_changci", "RoleInfo");
              s_atlasSprite.Add("leitai_frame_dian", "RoleInfo");
              s_atlasSprite.Add("leitai_frame_info", "RoleInfo");
              s_atlasSprite.Add("leitai_frame_info02", "RoleInfo");
              s_atlasSprite.Add("leitai_frame_rongyu", "RoleInfo");
              s_atlasSprite.Add("leitai_text_01_CN", "RoleInfo");
              s_atlasSprite.Add("leitai_text_01_EN", "RoleInfo");
              s_atlasSprite.Add("leitai_text_02_CN", "RoleInfo");
              s_atlasSprite.Add("leitai_text_02_EN", "RoleInfo");
              s_atlasSprite.Add("leitai_xinxi_bg", "RoleInfo");
              s_atlasSprite.Add("shezhi2_mz_CN", "RoleInfo");
              s_atlasSprite.Add("shezhi2_mz_EN", "RoleInfo");
              s_atlasSprite.Add("shezhi_mz_CN", "RoleInfo");
              s_atlasSprite.Add("shezhi_mz_EN", "RoleInfo");
              s_atlasSprite.Add("xinxi2_mz_CN", "RoleInfo");
              s_atlasSprite.Add("xinxi2_mz_EN", "RoleInfo");
              s_atlasSprite.Add("xinxi_mz_CN", "RoleInfo");
              s_atlasSprite.Add("xinxi_mz_EN", "RoleInfo");
              s_atlasSprite.Add("czgj_jiesuo_ren_3", "RolelvUP");
              s_atlasSprite.Add("czgj_jueseshengji_CN", "RolelvUP");
              s_atlasSprite.Add("czgj_jueseshengji_EN", "RolelvUP");
              s_atlasSprite.Add("fwmz_bg_gx1", "RuneTreasure");
              s_atlasSprite.Add("fwmz_bg_gx2", "RuneTreasure");
              s_atlasSprite.Add("fwmz_bg_gx3", "RuneTreasure");
              s_atlasSprite.Add("fwmz_bg_xx1", "RuneTreasure");
              s_atlasSprite.Add("fwmz_bg_xx2", "RuneTreasure");
              s_atlasSprite.Add("fwmz_bg_xx3", "RuneTreasure");
              s_atlasSprite.Add("fwmz_bg_xx4", "RuneTreasure");
              s_atlasSprite.Add("fwmz_bt", "RuneTreasure");
              s_atlasSprite.Add("fwmz_di_chengfw", "RuneTreasure");
              s_atlasSprite.Add("fwmz_di_cishu1", "RuneTreasure");
              s_atlasSprite.Add("fwmz_di_cishu2", "RuneTreasure");
              s_atlasSprite.Add("fwmz_di_fuwen", "RuneTreasure");
              s_atlasSprite.Add("fwmz_di_hongfw", "RuneTreasure");
              s_atlasSprite.Add("fwmz_di_lanfw", "RuneTreasure");
              s_atlasSprite.Add("fwmz_di_liebiao", "RuneTreasure");
              s_atlasSprite.Add("fwmz_di_lvfw", "RuneTreasure");
              s_atlasSprite.Add("fwmz_di_zifw", "RuneTreasure");
              s_atlasSprite.Add("fwmz_guang", "RuneTreasure");
              s_atlasSprite.Add("fwmz_icon_fl", "RuneTreasure");
              s_atlasSprite.Add("fwmz_jdt1", "RuneTreasure");
              s_atlasSprite.Add("fwmz_jdt2", "RuneTreasure");
              s_atlasSprite.Add("fwmz_mz_CN", "RuneTreasure");
              s_atlasSprite.Add("fwmz_mz_EN", "RuneTreasure");
              s_atlasSprite.Add("fwmz_bg", "RuneTreasure_NA");
              s_atlasSprite.Add("ggl_guajiangqu", "ScratchFunPage");
              s_atlasSprite.Add("ggl_guajiangqudi", "ScratchFunPage");
              s_atlasSprite.Add("hd_bobaodi", "ScratchFunPage");
              s_atlasSprite.Add("hd_guaguale_CN", "ScratchFunPage");
              s_atlasSprite.Add("hd_guaguale_EN", "ScratchFunPage");
              s_atlasSprite.Add("yindao_sanxuanyi_kapai1", "SelectOnePetView");
              s_atlasSprite.Add("yindao_sanxuanyi_kapai2", "SelectOnePetView");
              s_atlasSprite.Add("yindao_sanxuanyi_kapai3", "SelectOnePetView");
              s_atlasSprite.Add("yindao_sanxuanyi_xuanzhong", "SelectOnePetView");
              s_atlasSprite.Add("yindao_sanxuanyi_zhiyedi", "SelectOnePetView");
              s_atlasSprite.Add("qiandao_baoxiang", "SevenDaySignIn");
              s_atlasSprite.Add("qiandao_bg_guangxiao", "SevenDaySignIn");
              s_atlasSprite.Add("qiandao_biaoti_CN", "SevenDaySignIn");
              s_atlasSprite.Add("qiandao_biaoti_EN", "SevenDaySignIn");
              s_atlasSprite.Add("qiandao_di14tian_CN", "SevenDaySignIn");
              s_atlasSprite.Add("qiandao_di14tian_EN", "SevenDaySignIn");
              s_atlasSprite.Add("qiandao_di7tian_CN", "SevenDaySignIn");
              s_atlasSprite.Add("qiandao_di7tian_EN", "SevenDaySignIn");
              s_atlasSprite.Add("qiandao_kapai", "SevenDaySignIn");
              s_atlasSprite.Add("qiandao_molingbaoxiang_CN", "SevenDaySignIn");
              s_atlasSprite.Add("qiandao_molingbaoxiang_EN", "SevenDaySignIn");
              s_atlasSprite.Add("qrqd_button", "SevenDaySignIn");
              s_atlasSprite.Add("qrqd_CN", "SevenDaySignIn");
              s_atlasSprite.Add("qrqd_di2", "SevenDaySignIn");
              s_atlasSprite.Add("qrqd_di3", "SevenDaySignIn");
              s_atlasSprite.Add("qrqd_di_fazhen", "SevenDaySignIn");
              s_atlasSprite.Add("qrqd_EN", "SevenDaySignIn");
              s_atlasSprite.Add("shengyuanshuxing_bg", "Shengyuanshuxing_NA");
              s_atlasSprite.Add("shengyuanzhanshi_bg", "Shengyuanzhanshi_NA");
              s_atlasSprite.Add("heianshichang2_mz_CN", "Shoping");
              s_atlasSprite.Add("heianshichang2_mz_EN", "Shoping");
              s_atlasSprite.Add("heianshichang_mz_CN", "Shoping");
              s_atlasSprite.Add("heianshichang_mz_EN", "Shoping");
              s_atlasSprite.Add("huodongshangdian1_mz_CN", "Shoping");
              s_atlasSprite.Add("huodongshangdian1_mz_EN", "Shoping");
              s_atlasSprite.Add("huodongshangdian2_mz_CN", "Shoping");
              s_atlasSprite.Add("huodongshangdian2_mz_EN", "Shoping");
              s_atlasSprite.Add("jingjishangdian1_mz_CN", "Shoping");
              s_atlasSprite.Add("jingjishangdian1_mz_EN", "Shoping");
              s_atlasSprite.Add("jingjishangdian2_mz_CN", "Shoping");
              s_atlasSprite.Add("jingjishangdian2_mz_EN", "Shoping");
              s_atlasSprite.Add("jingpinshangdian1_mz_CN", "Shoping");
              s_atlasSprite.Add("jingpinshangdian1_mz_EN", "Shoping");
              s_atlasSprite.Add("jingpinshangdian2_mz_CN", "Shoping");
              s_atlasSprite.Add("jingpinshangdian2_mz_EN", "Shoping");
              s_atlasSprite.Add("leitaishangdian_di_vip", "Shoping");
              s_atlasSprite.Add("lfxw_daojishi", "Shoping");
              s_atlasSprite.Add("lfxw_di_shengyu", "Shoping");
              s_atlasSprite.Add("lfxw_di_tejai", "Shoping");
              s_atlasSprite.Add("lfxw_icon_xiyou_CN", "Shoping");
              s_atlasSprite.Add("lfxw_icon_xiyou_EN", "Shoping");
              s_atlasSprite.Add("liufangxiaowu2_mz_CN", "Shoping");
              s_atlasSprite.Add("liufangxiaowu2_mz_EN", "Shoping");
              s_atlasSprite.Add("liufangxiaowu_mz_CN", "Shoping");
              s_atlasSprite.Add("liufangxiaowu_mz_EN", "Shoping");
              s_atlasSprite.Add("molingshichang2_mz_CN", "Shoping");
              s_atlasSprite.Add("molingshichang2_mz_EN", "Shoping");
              s_atlasSprite.Add("molingshichang_mz_CN", "Shoping");
              s_atlasSprite.Add("molingshichang_mz_EN", "Shoping");
              s_atlasSprite.Add("mwsl_shop_di_liebiao", "Shoping");
              s_atlasSprite.Add("xukongshangdian2_mz_CN", "Shoping");
              s_atlasSprite.Add("xukongshangdian2_mz_EN", "Shoping");
              s_atlasSprite.Add("xukongshangdian_mz_CN", "Shoping");
              s_atlasSprite.Add("xukongshangdian_mz_EN", "Shoping");
              s_atlasSprite.Add("yongqishichang2_mz_CN", "Shoping");
              s_atlasSprite.Add("yongqishichang2_mz_EN", "Shoping");
              s_atlasSprite.Add("yongqishichang_mz_CN", "Shoping");
              s_atlasSprite.Add("yongqishichang_mz_EN", "Shoping");
              s_atlasSprite.Add("yuanzhengshangdian2_mz_CN", "Shoping");
              s_atlasSprite.Add("yuanzhengshangdian2_mz_EN", "Shoping");
              s_atlasSprite.Add("yuanzhengshangdian_mz_CN", "Shoping");
              s_atlasSprite.Add("yuanzhengshangdian_mz_EN", "Shoping");
              s_atlasSprite.Add("lfxw_di", "Shoping_NA");
              s_atlasSprite.Add("common_button_tiaozhan", "ShuraArenaView");
              s_atlasSprite.Add("common_icon_bofang", "ShuraArenaView");
              s_atlasSprite.Add("common_icon_shengli_CN", "ShuraArenaView");
              s_atlasSprite.Add("common_icon_shengli_EN", "ShuraArenaView");
              s_atlasSprite.Add("common_icon_sibai_CN", "ShuraArenaView");
              s_atlasSprite.Add("common_icon_sibai_EN", "ShuraArenaView");
              s_atlasSprite.Add("mfwz_1", "ShuraArenaView");
              s_atlasSprite.Add("mfwz_2", "ShuraArenaView");
              s_atlasSprite.Add("mfwz_pwts_CN", "ShuraArenaView");
              s_atlasSprite.Add("mfwz_pwts_EN", "ShuraArenaView");
              s_atlasSprite.Add("mfwz_pwxj_CN", "ShuraArenaView");
              s_atlasSprite.Add("mfwz_pwxj_EN", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_adron_dizuo01", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_adron_dizuo02", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_adron_dizuo03", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_adron_dizuo04", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_adron_quyu01", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_adron_quyu02", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_adron_quyu03", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_adron_rukou", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_adron_xiaoquyu02", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_btn_tiaozhan", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_flag_xinxi", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_info02", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_jiacheng", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_name", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_paihang", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_paihang02", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_quyu01", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_quyu02", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_quyu03", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_rukou", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_talk01", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_talk02", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_frame_zhuli", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_icon_zhuli", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_line_fenge", "ShuraArenaView");
              s_atlasSprite.Add("wangzuoo_mengban_xiaoquyu02", "ShuraArenaView");
              s_atlasSprite.Add("wangzuo_button_tiaozhan", "ShuraArenaView");
              s_atlasSprite.Add("wangzuo_frame_icon", "ShuraArenaView");
              s_atlasSprite.Add("wangzuo_frame_title", "ShuraArenaView");
              s_atlasSprite.Add("xiuluojianyu_zhedang_00", "ShuraArenaView");
              s_atlasSprite.Add("xlxlc_guang", "ShuraArenaView");
              s_atlasSprite.Add("xlxlc_icon_jilu", "ShuraArenaView");
              s_atlasSprite.Add("xlxlc_icon_zrzs", "ShuraArenaView");
              s_atlasSprite.Add("xlxlc_TAB", "ShuraArenaView");
              s_atlasSprite.Add("xlxlc_TAB_xz", "ShuraArenaView");
              s_atlasSprite.Add("xlxlc_touxiang_1", "ShuraArenaView");
              s_atlasSprite.Add("xlxlc_touxiang_bg", "ShuraArenaView");
              s_atlasSprite.Add("xuyuan_jindu_dian", "ShuraArenaView");
              s_atlasSprite.Add("wangzuo_bg", "ShuraArenaView_NA");
              s_atlasSprite.Add("diyu_1", "SkillIcon");
              s_atlasSprite.Add("diyu_2", "SkillIcon");
              s_atlasSprite.Add("diyu_3", "SkillIcon");
              s_atlasSprite.Add("diyu_4", "SkillIcon");
              s_atlasSprite.Add("diyu_5", "SkillIcon");
              s_atlasSprite.Add("diyu_6", "SkillIcon");
              s_atlasSprite.Add("diyu_high_1", "SkillIcon");
              s_atlasSprite.Add("diyu_high_2", "SkillIcon");
              s_atlasSprite.Add("diyu_high_3", "SkillIcon");
              s_atlasSprite.Add("diyu_high_4", "SkillIcon");
              s_atlasSprite.Add("diyu_high_5", "SkillIcon");
              s_atlasSprite.Add("diyu_high_6", "SkillIcon");
              s_atlasSprite.Add("diyu_high_7", "SkillIcon");
              s_atlasSprite.Add("manhuang_1", "SkillIcon");
              s_atlasSprite.Add("manhuang_2", "SkillIcon");
              s_atlasSprite.Add("manhuang_3", "SkillIcon");
              s_atlasSprite.Add("manhuang_high_1", "SkillIcon");
              s_atlasSprite.Add("manhuang_high_10", "SkillIcon");
              s_atlasSprite.Add("manhuang_high_2", "SkillIcon");
              s_atlasSprite.Add("manhuang_high_3", "SkillIcon");
              s_atlasSprite.Add("manhuang_high_4", "SkillIcon");
              s_atlasSprite.Add("manhuang_high_5", "SkillIcon");
              s_atlasSprite.Add("manhuang_high_6", "SkillIcon");
              s_atlasSprite.Add("manhuang_high_7", "SkillIcon");
              s_atlasSprite.Add("manhuang_high_8", "SkillIcon");
              s_atlasSprite.Add("manhuang_high_9", "SkillIcon");
              s_atlasSprite.Add("shenyuan_1", "SkillIcon");
              s_atlasSprite.Add("shenyuan_2", "SkillIcon");
              s_atlasSprite.Add("shenyuan_3", "SkillIcon");
              s_atlasSprite.Add("shenyuan_4", "SkillIcon");
              s_atlasSprite.Add("shenyuan_5", "SkillIcon");
              s_atlasSprite.Add("shenyuan_high_1", "SkillIcon");
              s_atlasSprite.Add("shenyuan_high_2", "SkillIcon");
              s_atlasSprite.Add("shenyuan_high_3", "SkillIcon");
              s_atlasSprite.Add("shenyuan_high_4", "SkillIcon");
              s_atlasSprite.Add("shenyuan_high_5", "SkillIcon");
              s_atlasSprite.Add("shenyuan_high_6", "SkillIcon");
              s_atlasSprite.Add("shenyuan_high_7", "SkillIcon");
              s_atlasSprite.Add("shenyuan_high_8", "SkillIcon");
              s_atlasSprite.Add("skill1_1000", "SkillIcon");
              s_atlasSprite.Add("skill1_1001", "SkillIcon");
              s_atlasSprite.Add("skill1_1002", "SkillIcon");
              s_atlasSprite.Add("skill1_1003", "SkillIcon");
              s_atlasSprite.Add("skill1_1004", "SkillIcon");
              s_atlasSprite.Add("skill1_1005", "SkillIcon");
              s_atlasSprite.Add("skill1_1006", "SkillIcon");
              s_atlasSprite.Add("skill1_1007", "SkillIcon");
              s_atlasSprite.Add("skill1_1008", "SkillIcon");
              s_atlasSprite.Add("skill1_1009", "SkillIcon");
              s_atlasSprite.Add("skill1_1010", "SkillIcon");
              s_atlasSprite.Add("skill1_1011", "SkillIcon");
              s_atlasSprite.Add("skill1_1012", "SkillIcon");
              s_atlasSprite.Add("skill1_1013", "SkillIcon");
              s_atlasSprite.Add("skill1_1014", "SkillIcon");
              s_atlasSprite.Add("skill1_1015", "SkillIcon");
              s_atlasSprite.Add("skill1_1016", "SkillIcon");
              s_atlasSprite.Add("skill1_1017", "SkillIcon");
              s_atlasSprite.Add("skill1_2000", "SkillIcon");
              s_atlasSprite.Add("skill1_2001", "SkillIcon");
              s_atlasSprite.Add("skill1_2002", "SkillIcon");
              s_atlasSprite.Add("skill1_2003", "SkillIcon");
              s_atlasSprite.Add("skill1_2004", "SkillIcon");
              s_atlasSprite.Add("skill1_2005", "SkillIcon");
              s_atlasSprite.Add("skill1_2006", "SkillIcon");
              s_atlasSprite.Add("skill1_2007", "SkillIcon");
              s_atlasSprite.Add("skill1_2008", "SkillIcon");
              s_atlasSprite.Add("skill1_2009", "SkillIcon");
              s_atlasSprite.Add("skill1_2010", "SkillIcon");
              s_atlasSprite.Add("skill1_2011", "SkillIcon");
              s_atlasSprite.Add("skill1_2012", "SkillIcon");
              s_atlasSprite.Add("skill1_2013", "SkillIcon");
              s_atlasSprite.Add("skill1_2014", "SkillIcon");
              s_atlasSprite.Add("skill1_2015", "SkillIcon");
              s_atlasSprite.Add("skill1_2016", "SkillIcon");
              s_atlasSprite.Add("skill1_2017", "SkillIcon");
              s_atlasSprite.Add("skill1_2018", "SkillIcon");
              s_atlasSprite.Add("skill1_2019", "SkillIcon");
              s_atlasSprite.Add("skill1_3000", "SkillIcon");
              s_atlasSprite.Add("skill1_3001", "SkillIcon");
              s_atlasSprite.Add("skill1_3003", "SkillIcon");
              s_atlasSprite.Add("skill1_3004", "SkillIcon");
              s_atlasSprite.Add("skill1_3005", "SkillIcon");
              s_atlasSprite.Add("skill1_3006", "SkillIcon");
              s_atlasSprite.Add("skill1_3007", "SkillIcon");
              s_atlasSprite.Add("skill1_3008", "SkillIcon");
              s_atlasSprite.Add("skill1_3009", "SkillIcon");
              s_atlasSprite.Add("skill1_3010", "SkillIcon");
              s_atlasSprite.Add("skill1_3011", "SkillIcon");
              s_atlasSprite.Add("skill1_3012", "SkillIcon");
              s_atlasSprite.Add("skill1_3013", "SkillIcon");
              s_atlasSprite.Add("skill1_3014", "SkillIcon");
              s_atlasSprite.Add("skill1_3015", "SkillIcon");
              s_atlasSprite.Add("skill1_3016", "SkillIcon");
              s_atlasSprite.Add("skill1_3017", "SkillIcon");
              s_atlasSprite.Add("skill1_3018", "SkillIcon");
              s_atlasSprite.Add("skill1_3019", "SkillIcon");
              s_atlasSprite.Add("skill1_3020", "SkillIcon");
              s_atlasSprite.Add("skill1_3021", "SkillIcon");
              s_atlasSprite.Add("skill1_4000", "SkillIcon");
              s_atlasSprite.Add("skill1_4001", "SkillIcon");
              s_atlasSprite.Add("skill1_4002", "SkillIcon");
              s_atlasSprite.Add("skill1_4003", "SkillIcon");
              s_atlasSprite.Add("skill1_4004", "SkillIcon");
              s_atlasSprite.Add("skill1_4005", "SkillIcon");
              s_atlasSprite.Add("skill1_4006", "SkillIcon");
              s_atlasSprite.Add("skill1_4007", "SkillIcon");
              s_atlasSprite.Add("skill1_4008", "SkillIcon");
              s_atlasSprite.Add("skill1_4009", "SkillIcon");
              s_atlasSprite.Add("skill1_4010", "SkillIcon");
              s_atlasSprite.Add("skill1_4011", "SkillIcon");
              s_atlasSprite.Add("skill1_4012", "SkillIcon");
              s_atlasSprite.Add("skill1_4013", "SkillIcon");
              s_atlasSprite.Add("skill1_4014", "SkillIcon");
              s_atlasSprite.Add("skill1_4015", "SkillIcon");
              s_atlasSprite.Add("skill1_4016", "SkillIcon");
              s_atlasSprite.Add("skill1_4017", "SkillIcon");
              s_atlasSprite.Add("skill1_4018", "SkillIcon");
              s_atlasSprite.Add("skill1_4019", "SkillIcon");
              s_atlasSprite.Add("skill1_4020", "SkillIcon");
              s_atlasSprite.Add("skill1_4021", "SkillIcon");
              s_atlasSprite.Add("skill1_4022", "SkillIcon");
              s_atlasSprite.Add("skill1_4023", "SkillIcon");
              s_atlasSprite.Add("skill1_4024", "SkillIcon");
              s_atlasSprite.Add("skill1_4025", "SkillIcon");
              s_atlasSprite.Add("skill1_4026", "SkillIcon");
              s_atlasSprite.Add("skill1_4027", "SkillIcon");
              s_atlasSprite.Add("skill1_4028", "SkillIcon");
              s_atlasSprite.Add("skill1_4029", "SkillIcon");
              s_atlasSprite.Add("skill1_4030", "SkillIcon");
              s_atlasSprite.Add("skill1_4031", "SkillIcon");
              s_atlasSprite.Add("skill1_4032", "SkillIcon");
              s_atlasSprite.Add("skill1_4033", "SkillIcon");
              s_atlasSprite.Add("skill1_4034", "SkillIcon");
              s_atlasSprite.Add("skill1_4035", "SkillIcon");
              s_atlasSprite.Add("skill1_4036", "SkillIcon");
              s_atlasSprite.Add("skill1_4037", "SkillIcon");
              s_atlasSprite.Add("skill1_4038", "SkillIcon");
              s_atlasSprite.Add("skill1_4039", "SkillIcon");
              s_atlasSprite.Add("skill1_4040", "SkillIcon");
              s_atlasSprite.Add("skill2_1000", "SkillIcon");
              s_atlasSprite.Add("skill2_1001", "SkillIcon");
              s_atlasSprite.Add("skill2_1002", "SkillIcon");
              s_atlasSprite.Add("skill2_1003", "SkillIcon");
              s_atlasSprite.Add("skill2_1004", "SkillIcon");
              s_atlasSprite.Add("skill2_1005", "SkillIcon");
              s_atlasSprite.Add("skill2_1006", "SkillIcon");
              s_atlasSprite.Add("skill2_1007", "SkillIcon");
              s_atlasSprite.Add("skill2_1008", "SkillIcon");
              s_atlasSprite.Add("skill2_1009", "SkillIcon");
              s_atlasSprite.Add("skill2_1010", "SkillIcon");
              s_atlasSprite.Add("skill2_1011", "SkillIcon");
              s_atlasSprite.Add("skill2_1012", "SkillIcon");
              s_atlasSprite.Add("skill2_1013", "SkillIcon");
              s_atlasSprite.Add("skill2_1014", "SkillIcon");
              s_atlasSprite.Add("skill2_1015", "SkillIcon");
              s_atlasSprite.Add("skill2_1016", "SkillIcon");
              s_atlasSprite.Add("skill2_1017", "SkillIcon");
              s_atlasSprite.Add("skill2_2000", "SkillIcon");
              s_atlasSprite.Add("skill2_2001", "SkillIcon");
              s_atlasSprite.Add("skill2_2002", "SkillIcon");
              s_atlasSprite.Add("skill2_2003", "SkillIcon");
              s_atlasSprite.Add("skill2_2004", "SkillIcon");
              s_atlasSprite.Add("skill2_2005", "SkillIcon");
              s_atlasSprite.Add("skill2_2006", "SkillIcon");
              s_atlasSprite.Add("skill2_2007", "SkillIcon");
              s_atlasSprite.Add("skill2_2008", "SkillIcon");
              s_atlasSprite.Add("skill2_2009", "SkillIcon");
              s_atlasSprite.Add("skill2_2010", "SkillIcon");
              s_atlasSprite.Add("skill2_2011", "SkillIcon");
              s_atlasSprite.Add("skill2_2012", "SkillIcon");
              s_atlasSprite.Add("skill2_2013", "SkillIcon");
              s_atlasSprite.Add("skill2_2014", "SkillIcon");
              s_atlasSprite.Add("skill2_2015", "SkillIcon");
              s_atlasSprite.Add("skill2_2016", "SkillIcon");
              s_atlasSprite.Add("skill2_2017", "SkillIcon");
              s_atlasSprite.Add("skill2_2018", "SkillIcon");
              s_atlasSprite.Add("skill2_2019", "SkillIcon");
              s_atlasSprite.Add("skill2_3000", "SkillIcon");
              s_atlasSprite.Add("skill2_3001", "SkillIcon");
              s_atlasSprite.Add("skill2_3002", "SkillIcon");
              s_atlasSprite.Add("skill2_3003", "SkillIcon");
              s_atlasSprite.Add("skill2_3004", "SkillIcon");
              s_atlasSprite.Add("skill2_3005", "SkillIcon");
              s_atlasSprite.Add("skill2_3006", "SkillIcon");
              s_atlasSprite.Add("skill2_3007", "SkillIcon");
              s_atlasSprite.Add("skill2_3008", "SkillIcon");
              s_atlasSprite.Add("skill2_3009", "SkillIcon");
              s_atlasSprite.Add("skill2_3010", "SkillIcon");
              s_atlasSprite.Add("skill2_3011", "SkillIcon");
              s_atlasSprite.Add("skill2_3012", "SkillIcon");
              s_atlasSprite.Add("skill2_3013", "SkillIcon");
              s_atlasSprite.Add("skill2_3014", "SkillIcon");
              s_atlasSprite.Add("skill2_3015", "SkillIcon");
              s_atlasSprite.Add("skill2_3016", "SkillIcon");
              s_atlasSprite.Add("skill2_3017", "SkillIcon");
              s_atlasSprite.Add("skill2_3018", "SkillIcon");
              s_atlasSprite.Add("skill2_3019", "SkillIcon");
              s_atlasSprite.Add("skill2_3020", "SkillIcon");
              s_atlasSprite.Add("skill2_3021", "SkillIcon");
              s_atlasSprite.Add("skill2_4000", "SkillIcon");
              s_atlasSprite.Add("skill2_4001", "SkillIcon");
              s_atlasSprite.Add("skill2_4002", "SkillIcon");
              s_atlasSprite.Add("skill2_4003", "SkillIcon");
              s_atlasSprite.Add("skill2_4004", "SkillIcon");
              s_atlasSprite.Add("skill2_4005", "SkillIcon");
              s_atlasSprite.Add("skill2_4006", "SkillIcon");
              s_atlasSprite.Add("skill2_4007", "SkillIcon");
              s_atlasSprite.Add("skill2_4008", "SkillIcon");
              s_atlasSprite.Add("skill2_4009", "SkillIcon");
              s_atlasSprite.Add("skill2_4010", "SkillIcon");
              s_atlasSprite.Add("skill2_4011", "SkillIcon");
              s_atlasSprite.Add("skill2_4012", "SkillIcon");
              s_atlasSprite.Add("skill2_4013", "SkillIcon");
              s_atlasSprite.Add("skill2_4014", "SkillIcon");
              s_atlasSprite.Add("skill2_4015", "SkillIcon");
              s_atlasSprite.Add("skill2_4016", "SkillIcon");
              s_atlasSprite.Add("skill2_4017", "SkillIcon");
              s_atlasSprite.Add("skill2_4018", "SkillIcon");
              s_atlasSprite.Add("skill2_4019", "SkillIcon");
              s_atlasSprite.Add("skill2_4020", "SkillIcon");
              s_atlasSprite.Add("skill2_4021", "SkillIcon");
              s_atlasSprite.Add("skill2_4022", "SkillIcon");
              s_atlasSprite.Add("skill2_4023", "SkillIcon");
              s_atlasSprite.Add("skill2_4024", "SkillIcon");
              s_atlasSprite.Add("skill2_4025", "SkillIcon");
              s_atlasSprite.Add("skill2_4026", "SkillIcon");
              s_atlasSprite.Add("skill2_4027", "SkillIcon");
              s_atlasSprite.Add("skill2_4028", "SkillIcon");
              s_atlasSprite.Add("skill2_4029", "SkillIcon");
              s_atlasSprite.Add("skill2_4030", "SkillIcon");
              s_atlasSprite.Add("skill2_4031", "SkillIcon");
              s_atlasSprite.Add("skill2_4032", "SkillIcon");
              s_atlasSprite.Add("skill2_4033", "SkillIcon");
              s_atlasSprite.Add("skill2_4034", "SkillIcon");
              s_atlasSprite.Add("skill2_4035", "SkillIcon");
              s_atlasSprite.Add("skill2_4036", "SkillIcon");
              s_atlasSprite.Add("skill2_4037", "SkillIcon");
              s_atlasSprite.Add("skill2_4038", "SkillIcon");
              s_atlasSprite.Add("skill2_4039", "SkillIcon");
              s_atlasSprite.Add("skill2_4040", "SkillIcon");
              s_atlasSprite.Add("skill3_2000", "SkillIcon");
              s_atlasSprite.Add("skill3_2001", "SkillIcon");
              s_atlasSprite.Add("skill3_2003", "SkillIcon");
              s_atlasSprite.Add("skill3_2004", "SkillIcon");
              s_atlasSprite.Add("skill3_2005", "SkillIcon");
              s_atlasSprite.Add("skill3_2006", "SkillIcon");
              s_atlasSprite.Add("skill3_2007", "SkillIcon");
              s_atlasSprite.Add("skill3_2008", "SkillIcon");
              s_atlasSprite.Add("skill3_2009", "SkillIcon");
              s_atlasSprite.Add("skill3_2010", "SkillIcon");
              s_atlasSprite.Add("skill3_2011", "SkillIcon");
              s_atlasSprite.Add("skill3_2012", "SkillIcon");
              s_atlasSprite.Add("skill3_2013", "SkillIcon");
              s_atlasSprite.Add("skill3_2014", "SkillIcon");
              s_atlasSprite.Add("skill3_2015", "SkillIcon");
              s_atlasSprite.Add("skill3_2016", "SkillIcon");
              s_atlasSprite.Add("skill3_2017", "SkillIcon");
              s_atlasSprite.Add("skill3_2018", "SkillIcon");
              s_atlasSprite.Add("skill3_2019", "SkillIcon");
              s_atlasSprite.Add("skill3_3000", "SkillIcon");
              s_atlasSprite.Add("skill3_3001", "SkillIcon");
              s_atlasSprite.Add("skill3_3003", "SkillIcon");
              s_atlasSprite.Add("skill3_3004", "SkillIcon");
              s_atlasSprite.Add("skill3_3005", "SkillIcon");
              s_atlasSprite.Add("skill3_3006", "SkillIcon");
              s_atlasSprite.Add("skill3_3007", "SkillIcon");
              s_atlasSprite.Add("skill3_3008", "SkillIcon");
              s_atlasSprite.Add("skill3_3009", "SkillIcon");
              s_atlasSprite.Add("skill3_3010", "SkillIcon");
              s_atlasSprite.Add("skill3_3011", "SkillIcon");
              s_atlasSprite.Add("skill3_3012", "SkillIcon");
              s_atlasSprite.Add("skill3_3013", "SkillIcon");
              s_atlasSprite.Add("skill3_3014", "SkillIcon");
              s_atlasSprite.Add("skill3_3015", "SkillIcon");
              s_atlasSprite.Add("skill3_3016", "SkillIcon");
              s_atlasSprite.Add("skill3_3017", "SkillIcon");
              s_atlasSprite.Add("skill3_3018", "SkillIcon");
              s_atlasSprite.Add("skill3_3019", "SkillIcon");
              s_atlasSprite.Add("skill3_3020", "SkillIcon");
              s_atlasSprite.Add("skill3_3021", "SkillIcon");
              s_atlasSprite.Add("skill3_4000", "SkillIcon");
              s_atlasSprite.Add("skill3_4001", "SkillIcon");
              s_atlasSprite.Add("skill3_4002", "SkillIcon");
              s_atlasSprite.Add("skill3_4003", "SkillIcon");
              s_atlasSprite.Add("skill3_4004", "SkillIcon");
              s_atlasSprite.Add("skill3_4005", "SkillIcon");
              s_atlasSprite.Add("skill3_4006", "SkillIcon");
              s_atlasSprite.Add("skill3_4007", "SkillIcon");
              s_atlasSprite.Add("skill3_4008", "SkillIcon");
              s_atlasSprite.Add("skill3_4009", "SkillIcon");
              s_atlasSprite.Add("skill3_4010", "SkillIcon");
              s_atlasSprite.Add("skill3_4011", "SkillIcon");
              s_atlasSprite.Add("skill3_4012", "SkillIcon");
              s_atlasSprite.Add("skill3_4013", "SkillIcon");
              s_atlasSprite.Add("skill3_4014", "SkillIcon");
              s_atlasSprite.Add("skill3_4015", "SkillIcon");
              s_atlasSprite.Add("skill3_4016", "SkillIcon");
              s_atlasSprite.Add("skill3_4017", "SkillIcon");
              s_atlasSprite.Add("skill3_4018", "SkillIcon");
              s_atlasSprite.Add("skill3_4019", "SkillIcon");
              s_atlasSprite.Add("skill3_4020", "SkillIcon");
              s_atlasSprite.Add("skill3_4021", "SkillIcon");
              s_atlasSprite.Add("skill3_4022", "SkillIcon");
              s_atlasSprite.Add("skill3_4023", "SkillIcon");
              s_atlasSprite.Add("skill3_4024", "SkillIcon");
              s_atlasSprite.Add("skill3_4025", "SkillIcon");
              s_atlasSprite.Add("skill3_4026", "SkillIcon");
              s_atlasSprite.Add("skill3_4027", "SkillIcon");
              s_atlasSprite.Add("skill3_4028", "SkillIcon");
              s_atlasSprite.Add("skill3_4029", "SkillIcon");
              s_atlasSprite.Add("skill3_4030", "SkillIcon");
              s_atlasSprite.Add("skill3_4031", "SkillIcon");
              s_atlasSprite.Add("skill3_4032", "SkillIcon");
              s_atlasSprite.Add("skill3_4033", "SkillIcon");
              s_atlasSprite.Add("skill3_4034", "SkillIcon");
              s_atlasSprite.Add("skill3_4035", "SkillIcon");
              s_atlasSprite.Add("skill3_4036", "SkillIcon");
              s_atlasSprite.Add("skill3_4037", "SkillIcon");
              s_atlasSprite.Add("skill3_4038", "SkillIcon");
              s_atlasSprite.Add("skill3_4039", "SkillIcon");
              s_atlasSprite.Add("skill3_4040", "SkillIcon");
              s_atlasSprite.Add("skill4_3012", "SkillIcon");
              s_atlasSprite.Add("skill4_4000", "SkillIcon");
              s_atlasSprite.Add("skill4_4001", "SkillIcon");
              s_atlasSprite.Add("skill4_4002", "SkillIcon");
              s_atlasSprite.Add("skill4_4003", "SkillIcon");
              s_atlasSprite.Add("skill4_4004", "SkillIcon");
              s_atlasSprite.Add("skill4_4005", "SkillIcon");
              s_atlasSprite.Add("skill4_4006", "SkillIcon");
              s_atlasSprite.Add("skill4_4007", "SkillIcon");
              s_atlasSprite.Add("skill4_4008", "SkillIcon");
              s_atlasSprite.Add("skill4_4009", "SkillIcon");
              s_atlasSprite.Add("skill4_4010", "SkillIcon");
              s_atlasSprite.Add("skill4_4011", "SkillIcon");
              s_atlasSprite.Add("skill4_4012", "SkillIcon");
              s_atlasSprite.Add("skill4_4013", "SkillIcon");
              s_atlasSprite.Add("skill4_4014", "SkillIcon");
              s_atlasSprite.Add("skill4_4015", "SkillIcon");
              s_atlasSprite.Add("skill4_4016", "SkillIcon");
              s_atlasSprite.Add("skill4_4017", "SkillIcon");
              s_atlasSprite.Add("skill4_4018", "SkillIcon");
              s_atlasSprite.Add("skill4_4019", "SkillIcon");
              s_atlasSprite.Add("skill4_4020", "SkillIcon");
              s_atlasSprite.Add("skill4_4021", "SkillIcon");
              s_atlasSprite.Add("skill4_4022", "SkillIcon");
              s_atlasSprite.Add("skill4_4023", "SkillIcon");
              s_atlasSprite.Add("skill4_4024", "SkillIcon");
              s_atlasSprite.Add("skill4_4025", "SkillIcon");
              s_atlasSprite.Add("skill4_4026", "SkillIcon");
              s_atlasSprite.Add("skill4_4027", "SkillIcon");
              s_atlasSprite.Add("skill4_4028", "SkillIcon");
              s_atlasSprite.Add("skill4_4029", "SkillIcon");
              s_atlasSprite.Add("skill4_4030", "SkillIcon");
              s_atlasSprite.Add("skill4_4031", "SkillIcon");
              s_atlasSprite.Add("skill4_4032", "SkillIcon");
              s_atlasSprite.Add("skill4_4033", "SkillIcon");
              s_atlasSprite.Add("skill4_4034", "SkillIcon");
              s_atlasSprite.Add("skill4_4035", "SkillIcon");
              s_atlasSprite.Add("skill4_4036", "SkillIcon");
              s_atlasSprite.Add("skill4_4037", "SkillIcon");
              s_atlasSprite.Add("skill4_4038", "SkillIcon");
              s_atlasSprite.Add("skill4_4039", "SkillIcon");
              s_atlasSprite.Add("skill4_4040", "SkillIcon");
              s_atlasSprite.Add("skill5_3012", "SkillIcon");
              s_atlasSprite.Add("skill5_3018", "SkillIcon");
              s_atlasSprite.Add("skill5_4001", "SkillIcon");
              s_atlasSprite.Add("skill5_4005", "SkillIcon");
              s_atlasSprite.Add("skill5_4006", "SkillIcon");
              s_atlasSprite.Add("skill5_4009", "SkillIcon");
              s_atlasSprite.Add("skill5_4017", "SkillIcon");
              s_atlasSprite.Add("skill5_4022", "SkillIcon");
              s_atlasSprite.Add("skill5_4024", "SkillIcon");
              s_atlasSprite.Add("skill5_4025", "SkillIcon");
              s_atlasSprite.Add("skill5_4026", "SkillIcon");
              s_atlasSprite.Add("skill5_4027", "SkillIcon");
              s_atlasSprite.Add("skill5_4028", "SkillIcon");
              s_atlasSprite.Add("skill5_4030", "SkillIcon");
              s_atlasSprite.Add("skill5_4031", "SkillIcon");
              s_atlasSprite.Add("skill5_4032", "SkillIcon");
              s_atlasSprite.Add("skill5_4033", "SkillIcon");
              s_atlasSprite.Add("skill5_4034", "SkillIcon");
              s_atlasSprite.Add("skill5_4035", "SkillIcon");
              s_atlasSprite.Add("skill5_4036", "SkillIcon");
              s_atlasSprite.Add("skill5_4037", "SkillIcon");
              s_atlasSprite.Add("skill5_4038", "SkillIcon");
              s_atlasSprite.Add("skill5_4039", "SkillIcon");
              s_atlasSprite.Add("skill5_4040", "SkillIcon");
              s_atlasSprite.Add("skill6_3018", "SkillIcon");
              s_atlasSprite.Add("ziran_1", "SkillIcon");
              s_atlasSprite.Add("ziran_2", "SkillIcon");
              s_atlasSprite.Add("ziran_3", "SkillIcon");
              s_atlasSprite.Add("ziran_4", "SkillIcon");
              s_atlasSprite.Add("ziran_high_1", "SkillIcon");
              s_atlasSprite.Add("ziran_high_2", "SkillIcon");
              s_atlasSprite.Add("ziran_high_3", "SkillIcon");
              s_atlasSprite.Add("ziran_high_4", "SkillIcon");
              s_atlasSprite.Add("ziran_high_5", "SkillIcon");
              s_atlasSprite.Add("ziran_high_6", "SkillIcon");
              s_atlasSprite.Add("ziran_high_7", "SkillIcon");
              s_atlasSprite.Add("ziran_high_8", "SkillIcon");
              s_atlasSprite.Add("ziran_high_9", "SkillIcon");
              s_atlasSprite.Add("xkbz_1", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_2", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_3", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_cheng", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_chengdi", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_cheng_wkq", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_hong", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_hongdi", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_hong_wkq", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_lan", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_landi", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_lan_wkq", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_xian", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_zi", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_zidi", "StarrySkyTreasureView");
              s_atlasSprite.Add("xkbz_zi_wkq", "StarrySkyTreasureView");
              s_atlasSprite.Add("common_jindu_xiao", "StoneRift");
              s_atlasSprite.Add("kuangchang_frame_fasong", "StoneRift");
              s_atlasSprite.Add("kuangchang_frame_liuyan", "StoneRift");
              s_atlasSprite.Add("kuangchang_kuangdi", "StoneRift");
              s_atlasSprite.Add("kuangqu_blood_jindu", "StoneRift");
              s_atlasSprite.Add("kuangqu_blood_jindu02", "StoneRift");
              s_atlasSprite.Add("kuangqu_btn_chakan", "StoneRift");
              s_atlasSprite.Add("kuangqu_btn_tanchu", "StoneRift");
              s_atlasSprite.Add("kuangqu_di_icondi", "StoneRift");
              s_atlasSprite.Add("kuangqu_frame_huode", "StoneRift");
              s_atlasSprite.Add("kuangqu_frame_tanchu", "StoneRift");
              s_atlasSprite.Add("kuangqu_frame_xinxilan", "StoneRift");
              s_atlasSprite.Add("kuangqu_frame_zhuangtai_cheng", "StoneRift");
              s_atlasSprite.Add("kuangqu_frame_zhuangtai_hong", "StoneRift");
              s_atlasSprite.Add("kuangqu_frame_zhuangtai_huang", "StoneRift");
              s_atlasSprite.Add("kuangqu_frame_zhuangtai_lv", "StoneRift");
              s_atlasSprite.Add("kuangqu_gaoguang_cheng", "StoneRift");
              s_atlasSprite.Add("kuangqu_gaoguang_huang", "StoneRift");
              s_atlasSprite.Add("kuangqu_gaoguang_lv", "StoneRift");
              s_atlasSprite.Add("kuangqu_huode_caiji_CN", "StoneRift");
              s_atlasSprite.Add("kuangqu_icon_chengjiu", "StoneRift");
              s_atlasSprite.Add("kuangqu_icon_jiazai", "StoneRift");
              s_atlasSprite.Add("kuangqu_icon_kejishu", "StoneRift");
              s_atlasSprite.Add("kuangqu_icon_shangdian", "StoneRift");
              s_atlasSprite.Add("kuangqu_icon_shijie", "StoneRift");
              s_atlasSprite.Add("kuangqu_icon_shouqu", "StoneRift");
              s_atlasSprite.Add("kuangqu_icon_shuaxin", "StoneRift");
              s_atlasSprite.Add("kuangqu_icon_suiji", "StoneRift");
              s_atlasSprite.Add("kuangqu_jindu_cheng", "StoneRift");
              s_atlasSprite.Add("kuangqu_jindu_huang", "StoneRift");
              s_atlasSprite.Add("kuangqu_jindu_lv", "StoneRift");
              s_atlasSprite.Add("kuangqu_xuanzhe_tanchu", "StoneRift");
              s_atlasSprite.Add("mjkq_lyb_tb", "StoneRift");
              s_atlasSprite.Add("kejishu_1", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_10", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_11", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_12", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_13", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_14", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_15", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_16", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_17", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_18", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_19", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_2", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_20", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_21", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_22", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_23", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_24", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_25", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_26", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_27", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_3", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_4", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_5", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_6", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_7", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_8", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_9", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_frame_dianshu", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_frame_info", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_frame_miaoshu", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_frame_name", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_jindu_di", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_jindu_fenge_2", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_jindu_fenge_3", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_jindu_fenge_4", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_jindu_fenge_5", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_jindu_yuan01", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_kuang_di01", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_kuang_di02", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_kuang_xuanzhong", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_line_fenge", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_line_lianjie", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_line_lianjie02", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_line_lianjie03", "StoneRiftSkillTree");
              s_atlasSprite.Add("kejishu_line_lianjie04", "StoneRiftSkillTree");
              s_atlasSprite.Add("kuangqu_kejishu_bg", "StoneRiftSkillTree_NA");
              s_atlasSprite.Add("kuangchang_pic_shijian01", "StoneRift_NA");
              s_atlasSprite.Add("kuangchang_pic_shijian02", "StoneRift_NA");
              s_atlasSprite.Add("kuangchang_pic_shijian04", "StoneRift_NA");
              s_atlasSprite.Add("kuangchang_pic_shijian05", "StoneRift_NA");
              s_atlasSprite.Add("kuangchang_pic_shijian06", "StoneRift_NA");
              s_atlasSprite.Add("dagezi", "ThePatrol");
              s_atlasSprite.Add("jin", "ThePatrol");
              s_atlasSprite.Add("mjts_baox", "ThePatrol");
              s_atlasSprite.Add("mjts_bg_di", "ThePatrol");
              s_atlasSprite.Add("mjts_di_tansuodu", "ThePatrol");
              s_atlasSprite.Add("mjts_icon_bossdizuo", "ThePatrol");
              s_atlasSprite.Add("mjts_icon_molingmishi", "ThePatrol");
              s_atlasSprite.Add("mjts_icon_tongguo", "ThePatrol");
              s_atlasSprite.Add("mjts_mz_aguangdexinyang_CN", "ThePatrol");
              s_atlasSprite.Add("mjts_mz_aguangdexinyang_EN", "ThePatrol");
              s_atlasSprite.Add("mjts_mz_wangmudezhufu_CN", "ThePatrol");
              s_atlasSprite.Add("mjts_mz_wangmudezhufu_EN", "ThePatrol");
              s_atlasSprite.Add("mjts_mz_yechadezuzhou_CN", "ThePatrol");
              s_atlasSprite.Add("mjts_mz_yechadezuzhou_EN", "ThePatrol");
              s_atlasSprite.Add("mjts_renwudi_glow", "ThePatrol");
              s_atlasSprite.Add("mjts_shangdiand", "ThePatrol");
              s_atlasSprite.Add("mjts_shijian_xinyang", "ThePatrol");
              s_atlasSprite.Add("mjts_shijian_zhufu", "ThePatrol");
              s_atlasSprite.Add("mjts_shijian_zuzhou", "ThePatrol");
              s_atlasSprite.Add("mjts_tanlandi", "ThePatrol");
              s_atlasSprite.Add("mjts_xian", "ThePatrol");
              s_atlasSprite.Add("mjts_yichushou_CN", "ThePatrol");
              s_atlasSprite.Add("mjts_yichushou_EN", "ThePatrol");
              s_atlasSprite.Add("mjts_zhekoudi", "ThePatrol");
              s_atlasSprite.Add("mjts_zhuangtaitiao", "ThePatrol");
              s_atlasSprite.Add("mlms_icon_shousuo", "ThePatrol");
              s_atlasSprite.Add("xiaogezi", "ThePatrol");
              s_atlasSprite.Add("xkmj_bg", "ThePatrol");
              s_atlasSprite.Add("xkmj_bg_xinxi", "ThePatrol");
              s_atlasSprite.Add("xkmj_bg_xinxi2", "ThePatrol");
              s_atlasSprite.Add("xkmj_bg_xinxi3", "ThePatrol");
              s_atlasSprite.Add("xkmj_biaoti_CN", "ThePatrol");
              s_atlasSprite.Add("xkmj_biaoti_EN", "ThePatrol");
              s_atlasSprite.Add("xkmj_fengexian", "ThePatrol");
              s_atlasSprite.Add("xkmj_icon_wenhao", "ThePatrol");
              s_atlasSprite.Add("xkmj_jiantou", "ThePatrol");
              s_atlasSprite.Add("xkmj_meng", "ThePatrol");
              s_atlasSprite.Add("xkmj_shuoming_CN", "ThePatrol");
              s_atlasSprite.Add("xkmj_shuoming_EN", "ThePatrol");
              s_atlasSprite.Add("xkmj_tubiao", "ThePatrol");
              s_atlasSprite.Add("xld_icon_dangqian", "ThePatrol");
              s_atlasSprite.Add("xld_shijian_tansuo", "ThePatrol");
              s_atlasSprite.Add("xld_shijian_zhandou", "ThePatrol");
              s_atlasSprite.Add("xunluodui_shop", "ThePatrol");
              s_atlasSprite.Add("yaoshi1", "ThePatrol");
              s_atlasSprite.Add("yqsl_di_gaoji", "ThePatrol");
              s_atlasSprite.Add("yqsl_di_lianyu", "ThePatrol");
              s_atlasSprite.Add("yqsl_di_putong", "ThePatrol");
              s_atlasSprite.Add("yqsl_di_zhongji", "ThePatrol");
              s_atlasSprite.Add("yuan", "ThePatrol");
              s_atlasSprite.Add("zhong", "ThePatrol");
              s_atlasSprite.Add("ditu", "ThePatrol_NA");
              s_atlasSprite.Add("yz_jiangpindi", "TheWarEntryView");
              s_atlasSprite.Add("yz_rukou_bg_pvp", "TheWarEntryView");
              s_atlasSprite.Add("yz_yuanzheng_pvp_CN", "TheWarEntryView");
              s_atlasSprite.Add("yz_yuanzheng_pvp_EN", "TheWarEntryView");
              s_atlasSprite.Add("common_yz_icon_moling2", "TheWarPlayerConsole");
              s_atlasSprite.Add("common_zhiwei_fuzhu", "TheWarPlayerConsole");
              s_atlasSprite.Add("common_zhiwei_tanke", "TheWarPlayerConsole");
              s_atlasSprite.Add("common_zhiwei_yuancheng", "TheWarPlayerConsole");
              s_atlasSprite.Add("common_zhiwei_zhanshi", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_button_tab1", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_button_tab2", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_button_tihuan", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_di_yibiandui", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_di_yizhufang", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_yichuzhan_CN", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_yichuzhan_EN", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhiwei_di", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhiwei_liebiao1", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhiwei_liebiao2", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhiwei_tab_di", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhiwei_tab_xuanzhong", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhiwei_xzs", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhiwei_zhuangshi", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhiwei_zhuangshidi", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhiwei_zuigaod", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_fengexian", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_fuzhu", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_jnd", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_tanke", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_toukui", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_wuqi", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_xiezi", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_yifu", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_yuancheng", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_yuanpan", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhuangbei_zhanshi", "TheWarPlayerConsole");
              s_atlasSprite.Add("yz_zhiwei_bg", "TheWarPlayerConsole_NA");
              s_atlasSprite.Add("yz_zhuangbei_bg", "TheWarPlayerConsole_NA");
              s_atlasSprite.Add("archer_body_1", "TheWarView");
              s_atlasSprite.Add("archer_body_2", "TheWarView");
              s_atlasSprite.Add("archer_body_3", "TheWarView");
              s_atlasSprite.Add("archer_body_4", "TheWarView");
              s_atlasSprite.Add("archer_body_5", "TheWarView");
              s_atlasSprite.Add("archer_boots_1", "TheWarView");
              s_atlasSprite.Add("archer_boots_2", "TheWarView");
              s_atlasSprite.Add("archer_boots_3", "TheWarView");
              s_atlasSprite.Add("archer_boots_4", "TheWarView");
              s_atlasSprite.Add("archer_boots_5", "TheWarView");
              s_atlasSprite.Add("archer_head_1", "TheWarView");
              s_atlasSprite.Add("archer_head_2", "TheWarView");
              s_atlasSprite.Add("archer_head_3", "TheWarView");
              s_atlasSprite.Add("archer_head_4", "TheWarView");
              s_atlasSprite.Add("archer_head_5", "TheWarView");
              s_atlasSprite.Add("archer_weapon_1", "TheWarView");
              s_atlasSprite.Add("archer_weapon_2", "TheWarView");
              s_atlasSprite.Add("archer_weapon_3", "TheWarView");
              s_atlasSprite.Add("archer_weapon_4", "TheWarView");
              s_atlasSprite.Add("archer_weapon_5", "TheWarView");
              s_atlasSprite.Add("common_icon_ditu", "TheWarView");
              s_atlasSprite.Add("common_icon_jiag", "TheWarView");
              s_atlasSprite.Add("common_icon_shengshui", "TheWarView");
              s_atlasSprite.Add("common_yz_icon_zhiwei1", "TheWarView");
              s_atlasSprite.Add("common_yz_icon_zhiwei2", "TheWarView");
              s_atlasSprite.Add("common_yz_icon_zhuangbei1", "TheWarView");
              s_atlasSprite.Add("common_yz_icon_zhuangbei2", "TheWarView");
              s_atlasSprite.Add("soldierr_body_1", "TheWarView");
              s_atlasSprite.Add("soldierr_body_2", "TheWarView");
              s_atlasSprite.Add("soldierr_body_3", "TheWarView");
              s_atlasSprite.Add("soldierr_body_4", "TheWarView");
              s_atlasSprite.Add("soldierr_body_5", "TheWarView");
              s_atlasSprite.Add("soldierr_boots_1", "TheWarView");
              s_atlasSprite.Add("soldierr_boots_2", "TheWarView");
              s_atlasSprite.Add("soldierr_boots_3", "TheWarView");
              s_atlasSprite.Add("soldierr_boots_4", "TheWarView");
              s_atlasSprite.Add("soldierr_boots_5", "TheWarView");
              s_atlasSprite.Add("soldierr_head_1", "TheWarView");
              s_atlasSprite.Add("soldierr_head_2", "TheWarView");
              s_atlasSprite.Add("soldierr_head_3", "TheWarView");
              s_atlasSprite.Add("soldierr_head_4", "TheWarView");
              s_atlasSprite.Add("soldierr_head_5", "TheWarView");
              s_atlasSprite.Add("soldierr_weapon_1", "TheWarView");
              s_atlasSprite.Add("soldierr_weapon_2", "TheWarView");
              s_atlasSprite.Add("soldierr_weapon_3", "TheWarView");
              s_atlasSprite.Add("soldierr_weapon_4", "TheWarView");
              s_atlasSprite.Add("soldierr_weapon_5", "TheWarView");
              s_atlasSprite.Add("support_body_1", "TheWarView");
              s_atlasSprite.Add("support_body_2", "TheWarView");
              s_atlasSprite.Add("support_body_3", "TheWarView");
              s_atlasSprite.Add("support_body_4", "TheWarView");
              s_atlasSprite.Add("support_body_5", "TheWarView");
              s_atlasSprite.Add("support_boots_1", "TheWarView");
              s_atlasSprite.Add("support_boots_2", "TheWarView");
              s_atlasSprite.Add("support_boots_3", "TheWarView");
              s_atlasSprite.Add("support_boots_4", "TheWarView");
              s_atlasSprite.Add("support_boots_5", "TheWarView");
              s_atlasSprite.Add("support_head_1", "TheWarView");
              s_atlasSprite.Add("support_head_2", "TheWarView");
              s_atlasSprite.Add("support_head_3", "TheWarView");
              s_atlasSprite.Add("support_head_4", "TheWarView");
              s_atlasSprite.Add("support_head_5", "TheWarView");
              s_atlasSprite.Add("support_weapon_1", "TheWarView");
              s_atlasSprite.Add("support_weapon_2", "TheWarView");
              s_atlasSprite.Add("support_weapon_3", "TheWarView");
              s_atlasSprite.Add("support_weapon_4", "TheWarView");
              s_atlasSprite.Add("support_weapon_5", "TheWarView");
              s_atlasSprite.Add("tank_body_1", "TheWarView");
              s_atlasSprite.Add("tank_body_2", "TheWarView");
              s_atlasSprite.Add("tank_body_3", "TheWarView");
              s_atlasSprite.Add("tank_body_4", "TheWarView");
              s_atlasSprite.Add("tank_body_5", "TheWarView");
              s_atlasSprite.Add("tank_boots_1", "TheWarView");
              s_atlasSprite.Add("tank_boots_2", "TheWarView");
              s_atlasSprite.Add("tank_boots_3", "TheWarView");
              s_atlasSprite.Add("tank_boots_4", "TheWarView");
              s_atlasSprite.Add("tank_boots_5", "TheWarView");
              s_atlasSprite.Add("tank_head_1", "TheWarView");
              s_atlasSprite.Add("tank_head_2", "TheWarView");
              s_atlasSprite.Add("tank_head_3", "TheWarView");
              s_atlasSprite.Add("tank_head_4", "TheWarView");
              s_atlasSprite.Add("tank_head_5", "TheWarView");
              s_atlasSprite.Add("tank_weapon_1", "TheWarView");
              s_atlasSprite.Add("tank_weapon_2", "TheWarView");
              s_atlasSprite.Add("tank_weapon_3", "TheWarView");
              s_atlasSprite.Add("tank_weapon_4", "TheWarView");
              s_atlasSprite.Add("tank_weapon_5", "TheWarView");
              s_atlasSprite.Add("yz_bosstx", "TheWarView");
              s_atlasSprite.Add("yz_bosstx_baqidashe", "TheWarView");
              s_atlasSprite.Add("yz_bosstx_datiangou", "TheWarView");
              s_atlasSprite.Add("yz_bosstx_emolingzhu", "TheWarView");
              s_atlasSprite.Add("yz_bosstx_luocha", "TheWarView");
              s_atlasSprite.Add("yz_bosstx_mojiehua", "TheWarView");
              s_atlasSprite.Add("yz_bosstx_yecha", "TheWarView");
              s_atlasSprite.Add("yz_btzs", "TheWarView");
              s_atlasSprite.Add("yz_button_chakan", "TheWarView");
              s_atlasSprite.Add("yz_button_fenxiang", "TheWarView");
              s_atlasSprite.Add("yz_button_renwushensuodi", "TheWarView");
              s_atlasSprite.Add("yz_button_shanchu", "TheWarView");
              s_atlasSprite.Add("yz_button_wxz", "TheWarView");
              s_atlasSprite.Add("yz_button_yichu", "TheWarView");
              s_atlasSprite.Add("yz_daojishicha", "TheWarView");
              s_atlasSprite.Add("yz_daojishidi", "TheWarView");
              s_atlasSprite.Add("yz_ditu_button_biaoji", "TheWarView");
              s_atlasSprite.Add("yz_ditu_button_chuansong", "TheWarView");
              s_atlasSprite.Add("yz_ditu_button_hong", "TheWarView");
              s_atlasSprite.Add("yz_ditu_button_huang", "TheWarView");
              s_atlasSprite.Add("yz_ditu_button_juanxian", "TheWarView");
              s_atlasSprite.Add("yz_ditu_button_ruzhu", "TheWarView");
              s_atlasSprite.Add("yz_ditu_button_shanchu", "TheWarView");
              s_atlasSprite.Add("yz_ditu_button_sousuo", "TheWarView");
              s_atlasSprite.Add("yz_ditu_button_zhandou", "TheWarView");
              s_atlasSprite.Add("yz_ditu_daojishi", "TheWarView");
              s_atlasSprite.Add("yz_ditu_di", "TheWarView");
              s_atlasSprite.Add("yz_ditu_gongnengdi", "TheWarView");
              s_atlasSprite.Add("yz_ditu_renwudi", "TheWarView");
              s_atlasSprite.Add("yz_ditu_xiaoxidi", "TheWarView");
              s_atlasSprite.Add("yz_ditu_xuanzhong", "TheWarView");
              s_atlasSprite.Add("yz_ditu_ziyuan", "TheWarView");
              s_atlasSprite.Add("yz_di_lingdi", "TheWarView");
              s_atlasSprite.Add("yz_icon_fang", "TheWarView");
              s_atlasSprite.Add("yz_icon_gezishu", "TheWarView");
              s_atlasSprite.Add("yz_icon_huobi", "TheWarView");
              s_atlasSprite.Add("yz_icon_jifen", "TheWarView");
              s_atlasSprite.Add("yz_icon_shuijing", "TheWarView");
              s_atlasSprite.Add("yz_icon_wanjia", "TheWarView");
              s_atlasSprite.Add("yz_icon_weizhi", "TheWarView");
              s_atlasSprite.Add("yz_icon_zhenrong", "TheWarView");
              s_atlasSprite.Add("yz_jianbianzhezhao", "TheWarView");
              s_atlasSprite.Add("yz_kuang_hong", "TheWarView");
              s_atlasSprite.Add("yz_kuang_hong_1", "TheWarView");
              s_atlasSprite.Add("yz_kuang_hong_2", "TheWarView");
              s_atlasSprite.Add("yz_kuang_hong_3", "TheWarView");
              s_atlasSprite.Add("yz_kuang_lan", "TheWarView");
              s_atlasSprite.Add("yz_kuang_lan_1", "TheWarView");
              s_atlasSprite.Add("yz_kuang_lan_2", "TheWarView");
              s_atlasSprite.Add("yz_kuang_lan_3", "TheWarView");
              s_atlasSprite.Add("yz_kuang_lv", "TheWarView");
              s_atlasSprite.Add("yz_kuang_lv_1", "TheWarView");
              s_atlasSprite.Add("yz_kuang_lv_2", "TheWarView");
              s_atlasSprite.Add("yz_kuang_lv_3", "TheWarView");
              s_atlasSprite.Add("yz_kuang_xz_1", "TheWarView");
              s_atlasSprite.Add("yz_kuang_xz_2", "TheWarView");
              s_atlasSprite.Add("yz_kuang_xz_3", "TheWarView");
              s_atlasSprite.Add("yz_liaotiao_zhiweidi_1", "TheWarView");
              s_atlasSprite.Add("yz_liaotiao_zhiweidi_2", "TheWarView");
              s_atlasSprite.Add("yz_liaotiao_zhiweidi_3", "TheWarView");
              s_atlasSprite.Add("yz_liaotiao_zhiweidi_4", "TheWarView");
              s_atlasSprite.Add("yz_liaotiao_zhiweidi_5", "TheWarView");
              s_atlasSprite.Add("yz_shuijingta_di", "TheWarView");
              s_atlasSprite.Add("yz_shuijingta_di2", "TheWarView");
              s_atlasSprite.Add("yz_tips_jiantou", "TheWarView");
              s_atlasSprite.Add("yz_xditu_tab1", "TheWarView");
              s_atlasSprite.Add("yz_xditu_tab2", "TheWarView");
              s_atlasSprite.Add("yz_xditu_yeka1", "TheWarView");
              s_atlasSprite.Add("yz_xditu_yeka2", "TheWarView");
              s_atlasSprite.Add("yz_xditu_zhezhao", "TheWarView");
              s_atlasSprite.Add("yz_xditu_zhuangshi", "TheWarView");
              s_atlasSprite.Add("yz_xditu_zhuzha", "TheWarView");
              s_atlasSprite.Add("yz_xiuzhandi", "TheWarView");
              s_atlasSprite.Add("yz_yijiejinhe", "TheWarView");
              s_atlasSprite.Add("yz_zhenying_mingzi", "TheWarView");
              s_atlasSprite.Add("yz_zhenying_mo", "TheWarView");
              s_atlasSprite.Add("yz_zhenying_ren", "TheWarView");
              s_atlasSprite.Add("yz_zhenying_shen", "TheWarView");
              s_atlasSprite.Add("xslb_button_big", "TimeLimitGift");
              s_atlasSprite.Add("xslb_di", "TimeLimitGift");
              s_atlasSprite.Add("xslb_di_ren", "TimeLimitGift");
              s_atlasSprite.Add("xslb_guang", "TimeLimitGift");
              s_atlasSprite.Add("xslb_libao", "TimeLimitGift");
              s_atlasSprite.Add("xslb_shijian", "TimeLimitGift");
              s_atlasSprite.Add("xslb_tab_di", "TimeLimitGift");
              s_atlasSprite.Add("xslb_tab_fengexian", "TimeLimitGift");
              s_atlasSprite.Add("xslb_tab_xuanzhong", "TimeLimitGift");
              s_atlasSprite.Add("xslb_wupink", "TimeLimitGift");
              s_atlasSprite.Add("xslb_xianshilibao_CN", "TimeLimitGift");
              s_atlasSprite.Add("xslb_xianshilibao_EN", "TimeLimitGift");
              s_atlasSprite.Add("xslb_xiaobiaoti", "TimeLimitGift");
              s_atlasSprite.Add("xslb_zhuangshi", "TimeLimitGift");
              s_atlasSprite.Add("xslb_zhuangshi2", "TimeLimitGift");
              s_atlasSprite.Add("hd_banner_jffb", "TimeLimitInstance");
              s_atlasSprite.Add("hd_banner_wdrq", "TimeLimitInstance");
              s_atlasSprite.Add("common_biaoqian", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_biaotou_CN", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_biaotou_EN", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_button", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_czed_CN", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_czed_EN", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_di1", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_di2", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_di3", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_guanbi", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_guang", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_tishi", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_yeka1", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_yeka2", "TimeLimitPurchaseView");
              s_atlasSprite.Add("hd_xslb_yeka2_glow", "TimeLimitPurchaseView");
              s_atlasSprite.Add("czgj_denglu_CN", "TomorrowLogin");
              s_atlasSprite.Add("czgj_denglu_EN", "TomorrowLogin");
              s_atlasSprite.Add("czgj_guangkk", "TomorrowLogin");
              s_atlasSprite.Add("czgj_jiesuo_ren_4", "TomorrowLogin");
              s_atlasSprite.Add("czgj_liwudi", "TomorrowLogin");
              s_atlasSprite.Add("czgj_mingridenglu_CN", "TomorrowLogin");
              s_atlasSprite.Add("czgj_mingridenglu_EN", "TomorrowLogin");
              s_atlasSprite.Add("xunlianyin_touxiangkuang_diyu", "TrainingHeadFrame");
              s_atlasSprite.Add("xunlianyin_touxiangkuang_diyu2", "TrainingHeadFrame");
              s_atlasSprite.Add("xunlianyin_touxiangkuang_manhuang", "TrainingHeadFrame");
              s_atlasSprite.Add("xunlianyin_touxiangkuang_manhuang2", "TrainingHeadFrame");
              s_atlasSprite.Add("xunlianyin_touxiangkuang_shengyuan", "TrainingHeadFrame");
              s_atlasSprite.Add("xunlianyin_touxiangkuang_shengyuan2", "TrainingHeadFrame");
              s_atlasSprite.Add("xunlianyin_touxiangkuang_ziran", "TrainingHeadFrame");
              s_atlasSprite.Add("xunlianyin_touxiangkuang_ziran2", "TrainingHeadFrame");
              s_atlasSprite.Add("cjs_xf", "TrainingReportOpen");
              s_atlasSprite.Add("cjs_xz", "TrainingReportOpen");
              s_atlasSprite.Add("bujizhan_bg_xianshi", "TrainingView");
              s_atlasSprite.Add("common_buff_kuang", "TrainingView");
              s_atlasSprite.Add("common_buff_mask", "TrainingView");
              s_atlasSprite.Add("common_di_xlytc", "TrainingView");
              s_atlasSprite.Add("common_di_xlytcl", "TrainingView");
              s_atlasSprite.Add("common_icon_buji", "TrainingView");
              s_atlasSprite.Add("common_icon_changjing1", "TrainingView");
              s_atlasSprite.Add("common_icon_changjing2", "TrainingView");
              s_atlasSprite.Add("common_icon_changjing3", "TrainingView");
              s_atlasSprite.Add("common_icon_zfkbx", "TrainingView");
              s_atlasSprite.Add("common_icon_zhufu", "TrainingView");
              s_atlasSprite.Add("common_icon_zhufuka", "TrainingView");
              s_atlasSprite.Add("common_icon_zhufuka2", "TrainingView");
              s_atlasSprite.Add("common_icon_zhuzhan", "TrainingView");
              s_atlasSprite.Add("common_jindu_di", "TrainingView");
              s_atlasSprite.Add("common_mengban_head", "TrainingView");
              s_atlasSprite.Add("fmsl_bg_jiangli", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_10", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_11", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_12", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_13", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_14", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_15", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_16", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_9", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_report", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_reward", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_shouling_CN", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_shouling_EN", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_touying", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_zhuzhan_CN", "TrainingView");
              s_atlasSprite.Add("fmsl_icon_zhuzhan_EN", "TrainingView");
              s_atlasSprite.Add("icon_cj_taizi", "TrainingView");
              s_atlasSprite.Add("icon_cj_taizi2", "TrainingView");
              s_atlasSprite.Add("icon_cj_taizi2_suo", "TrainingView");
              s_atlasSprite.Add("icon_cj_taizi_suo", "TrainingView");
              s_atlasSprite.Add("mjts_icon_daoju", "TrainingView");
              s_atlasSprite.Add("mwsl_jlyl_di", "TrainingView");
              s_atlasSprite.Add("xlc_zhufuka_fangyu_1", "TrainingView");
              s_atlasSprite.Add("xlc_zhufuka_fangyu_2", "TrainingView");
              s_atlasSprite.Add("xlc_zhufuka_fangyu_3", "TrainingView");
              s_atlasSprite.Add("xlc_zhufuka_gongji_1", "TrainingView");
              s_atlasSprite.Add("xlc_zhufuka_gongji_2", "TrainingView");
              s_atlasSprite.Add("xlc_zhufuka_gongji_3", "TrainingView");
              s_atlasSprite.Add("xlc_zhufuka_qixiao_1", "TrainingView");
              s_atlasSprite.Add("xlc_zhufuka_qixiao_2", "TrainingView");
              s_atlasSprite.Add("xlc_zhufuka_qixiao_3", "TrainingView");
              s_atlasSprite.Add("xlycjd_dhz", "TrainingView");
              s_atlasSprite.Add("xlycjd_dt", "TrainingView");
              s_atlasSprite.Add("xlycjd_hz", "TrainingView");
              s_atlasSprite.Add("xlycjd_jt", "TrainingView");
              s_atlasSprite.Add("xlycjd_jzbhz", "TrainingView");
              s_atlasSprite.Add("xlycjd_xymz_dt", "TrainingView");
              s_atlasSprite.Add("xlycjd_xytb_dt", "TrainingView");
              s_atlasSprite.Add("xlycjd_zlz_dt", "TrainingView");
              s_atlasSprite.Add("xlycjd_zlz_huang", "TrainingView");
              s_atlasSprite.Add("xlycjd_zlz_lan", "TrainingView");
              s_atlasSprite.Add("xlycjd_zstp", "TrainingView");
              s_atlasSprite.Add("xlycjd_zs_xhx", "TrainingView");
              s_atlasSprite.Add("xly_bg_fulika", "TrainingView");
              s_atlasSprite.Add("xly_bg_jifenjindu", "TrainingView");
              s_atlasSprite.Add("xly_bg_shouling", "TrainingView");
              s_atlasSprite.Add("xly_bg_tips", "TrainingView");
              s_atlasSprite.Add("xly_bg_zhufuka_xinxi", "TrainingView");
              s_atlasSprite.Add("xly_button_xyc", "TrainingView");
              s_atlasSprite.Add("xly_chengjidan", "TrainingView");
              s_atlasSprite.Add("xly_cjd_a", "TrainingView");
              s_atlasSprite.Add("xly_cjd_b", "TrainingView");
              s_atlasSprite.Add("xly_cjd_bg", "TrainingView");
              s_atlasSprite.Add("xly_cjd_bg_biaoti", "TrainingView");
              s_atlasSprite.Add("xly_cjd_c", "TrainingView");
              s_atlasSprite.Add("xly_cjd_fengexian", "TrainingView");
              s_atlasSprite.Add("xly_cjd_s", "TrainingView");
              s_atlasSprite.Add("xly_fmsl_CN", "TrainingView");
              s_atlasSprite.Add("xly_fmsl_EN", "TrainingView");
              s_atlasSprite.Add("xly_icon_kapai_jin", "TrainingView");
              s_atlasSprite.Add("xly_icon_kapai_lan", "TrainingView");
              s_atlasSprite.Add("xly_icon_kapai_zi", "TrainingView");
              s_atlasSprite.Add("xly_icon_paihang", "TrainingView");
              s_atlasSprite.Add("xly_jiesuan_moling", "TrainingView");
              s_atlasSprite.Add("xly_jiesuan_zhufuka", "TrainingView");
              s_atlasSprite.Add("xly_jifen_A", "TrainingView");
              s_atlasSprite.Add("xly_jifen_B", "TrainingView");
              s_atlasSprite.Add("xly_jifen_C", "TrainingView");
              s_atlasSprite.Add("xly_jifen_S", "TrainingView");
              s_atlasSprite.Add("xly_npc_a", "TrainingView");
              s_atlasSprite.Add("xly_pass", "TrainingView");
              s_atlasSprite.Add("xly_weikaiqi_CN", "TrainingView");
              s_atlasSprite.Add("xly_weikaiqi_EN", "TrainingView");
              s_atlasSprite.Add("xly_weitongguan_CN", "TrainingView");
              s_atlasSprite.Add("xly_weitongguan_EN", "TrainingView");
              s_atlasSprite.Add("xunlianying_xuanzeluxian", "TrainingView");
              s_atlasSprite.Add("xunlianyin_duoluoleisi", "TrainingView");
              s_atlasSprite.Add("yz_xlytc_di_", "TrainingView");
              s_atlasSprite.Add("zhufuka_bg_xinxi", "TrainingView");
              s_atlasSprite.Add("zhufuka_bg_xinxi_lan", "TrainingView");
              s_atlasSprite.Add("zhufuka_bg_xinxi_zi", "TrainingView");
              s_atlasSprite.Add("zhufuka_jin", "TrainingView");
              s_atlasSprite.Add("zhufuka_jin2", "TrainingView");
              s_atlasSprite.Add("zhufuka_lan", "TrainingView");
              s_atlasSprite.Add("zhufuka_lan2", "TrainingView");
              s_atlasSprite.Add("zhufuka_zi", "TrainingView");
              s_atlasSprite.Add("zhufuka_zi2", "TrainingView");
              s_atlasSprite.Add("fmsl_bg_beijing1", "TrainingViewBG1");
              s_atlasSprite.Add("fmsl_bg_beijing2", "TrainingViewBG1");
              s_atlasSprite.Add("fmsl_bg_zhongjing1", "TrainingViewBG2");
              s_atlasSprite.Add("fmsl_bg_zhongjing2", "TrainingViewBG2");
              s_atlasSprite.Add("fmsl_bg_qianjing1", "TrainingViewBG3");
              s_atlasSprite.Add("fmsl_bg_qianjing2", "TrainingViewBG3");
              s_atlasSprite.Add("xlc_zhanshaka_zs_001", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhanshaka_zs_002", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_bg03", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_bg04", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_mask1", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd_g1", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd_g2", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd_g3", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd_g4", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd_g5", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd_q0", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd_q1", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd_q2", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd_q3", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sd_q4", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sf_001", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sf_002", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sf_003", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_sf_004", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_ts", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_zf_001", "TrainingWishCard");
              s_atlasSprite.Add("xlc_zhufuka_zf_002", "TrainingWishCard");
              s_atlasSprite.Add("mrcz_baozangta_CN", "TreasureTowerView");
              s_atlasSprite.Add("mrcz_baozangta_di", "TreasureTowerView");
              s_atlasSprite.Add("mrcz_baozangta_EN", "TreasureTowerView");
              s_atlasSprite.Add("mrcz_baozangta_pangwa", "TreasureTowerView");
              s_atlasSprite.Add("mrcz_button_tanbao", "TreasureTowerView");
              s_atlasSprite.Add("beibao_xuanzhongkuang", "UIBase");
              s_atlasSprite.Add("Button_jia", "UIBase");
              s_atlasSprite.Add("Button_jian", "UIBase");
              s_atlasSprite.Add("button_xkmj_jiesutansuo", "UIBase");
              s_atlasSprite.Add("chenghao_di", "UIBase");
              s_atlasSprite.Add("ch_biaoqian", "UIBase");
              s_atlasSprite.Add("common_bosstouxiang", "UIBase");
              s_atlasSprite.Add("common_botton_tiaozhan", "UIBase");
              s_atlasSprite.Add("common_button_fanhui", "UIBase");
              s_atlasSprite.Add("common_button_gantanhao", "UIBase");
              s_atlasSprite.Add("common_button_gantanhao1", "UIBase");
              s_atlasSprite.Add("common_button_hong", "UIBase");
              s_atlasSprite.Add("common_button_hong_xiao", "UIBase");
              s_atlasSprite.Add("common_button_huang", "UIBase");
              s_atlasSprite.Add("common_button_huang_xiao", "UIBase");
              s_atlasSprite.Add("common_button_jia", "UIBase");
              s_atlasSprite.Add("common_button_jieshou", "UIBase");
              s_atlasSprite.Add("common_button_jujue", "UIBase");
              s_atlasSprite.Add("common_button_jujuecha", "UIBase");
              s_atlasSprite.Add("common_button_lan", "UIBase");
              s_atlasSprite.Add("common_button_lan_xiao", "UIBase");
              s_atlasSprite.Add("common_button_lv", "UIBase");
              s_atlasSprite.Add("common_button_lv_xiao", "UIBase");
              s_atlasSprite.Add("common_button_tab_weixuanzhong", "UIBase");
              s_atlasSprite.Add("common_button_tab_xuanzhong", "UIBase");
              s_atlasSprite.Add("common_button_teshu", "UIBase");
              s_atlasSprite.Add("common_button_weixuanzhong", "UIBase");
              s_atlasSprite.Add("common_button_wenhao", "UIBase");
              s_atlasSprite.Add("common_button_xuanzhong", "UIBase");
              s_atlasSprite.Add("common_button_zhandou", "UIBase");
              s_atlasSprite.Add("common_button_zuoqie", "UIBase");
              s_atlasSprite.Add("common_dangqianzhuangtai", "UIBase");
              s_atlasSprite.Add("common_di_biaoti", "UIBase");
              s_atlasSprite.Add("common_di_dabiaoti", "UIBase");
              s_atlasSprite.Add("common_di_dabiaoti_fenge", "UIBase");
              s_atlasSprite.Add("common_di_dabiaoti_guang", "UIBase");
              s_atlasSprite.Add("common_di_dangeshuxing", "UIBase");
              s_atlasSprite.Add("common_di_dangeshuxing2", "UIBase");
              s_atlasSprite.Add("common_di_dangeshuxing3", "UIBase");
              s_atlasSprite.Add("common_di_dangeshuxing3_glow2", "UIBase");
              s_atlasSprite.Add("common_di_erjikuang2", "UIBase");
              s_atlasSprite.Add("common_di_erjikuang4", "UIBase");
              s_atlasSprite.Add("common_di_gongnengdi", "UIBase");
              s_atlasSprite.Add("common_di_gou", "UIBase");
              s_atlasSprite.Add("common_di_guang_you", "UIBase");
              s_atlasSprite.Add("common_di_haoyou2", "UIBase");
              s_atlasSprite.Add("common_di_huobi", "UIBase");
              s_atlasSprite.Add("common_di_huobixiaohao", "UIBase");
              s_atlasSprite.Add("common_di_jianjianbantoudi", "UIBase");
              s_atlasSprite.Add("common_di_jiaobiao", "UIBase");
              s_atlasSprite.Add("common_di_jineng2_zhezhao", "UIBase");
              s_atlasSprite.Add("common_di_jinengzhuang", "UIBase");
              s_atlasSprite.Add("common_di_kapaichao", "UIBase");
              s_atlasSprite.Add("common_di_kongbaiye", "UIBase");
              s_atlasSprite.Add("common_di_liebiao", "UIBase");
              s_atlasSprite.Add("common_di_liebiaofenge", "UIBase");
              s_atlasSprite.Add("common_di_liebiaoguang", "UIBase");
              s_atlasSprite.Add("common_di_liebiaoguang2", "UIBase");
              s_atlasSprite.Add("common_di_mask", "UIBase");
              s_atlasSprite.Add("common_di_shensekuang", "UIBase");
              s_atlasSprite.Add("common_di_shuliang", "UIBase");
              s_atlasSprite.Add("common_di_shuxing", "UIBase");
              s_atlasSprite.Add("common_di_tips", "UIBase");
              s_atlasSprite.Add("common_di_Title", "UIBase");
              s_atlasSprite.Add("common_di_top", "UIBase");
              s_atlasSprite.Add("common_di_touxiangxxdi", "UIBase");
              s_atlasSprite.Add("common_di_vip2", "UIBase");
              s_atlasSprite.Add("common_di_xiaobiaoti3", "UIBase");
              s_atlasSprite.Add("common_di_xibiankuang", "UIBase");
              s_atlasSprite.Add("common_di_xinxi", "UIBase");
              s_atlasSprite.Add("common_di_xinxitishi", "UIBase");
              s_atlasSprite.Add("common_di_yeka", "UIBase");
              s_atlasSprite.Add("common_di_yekaxiushi", "UIBase");
              s_atlasSprite.Add("common_di_zhandouli", "UIBase");
              s_atlasSprite.Add("common_di_zuixiaokuang", "UIBase");
              s_atlasSprite.Add("common_di_zuixiaokuangbt", "UIBase");
              s_atlasSprite.Add("common_duiwu_weixuanzhong", "UIBase");
              s_atlasSprite.Add("common_fengexian2", "UIBase");
              s_atlasSprite.Add("common_gaojie", "UIBase");
              s_atlasSprite.Add("common_gou_bg", "UIBase");
              s_atlasSprite.Add("common_hongdian", "UIBase");
              s_atlasSprite.Add("common_hongdian2", "UIBase");
              s_atlasSprite.Add("common_hongdian_new", "UIBase");
              s_atlasSprite.Add("common_huobi_tanlanzhi", "UIBase");
              s_atlasSprite.Add("common_icon_buff", "UIBase");
              s_atlasSprite.Add("common_icon_fengexian", "UIBase");
              s_atlasSprite.Add("common_icon_fengexian_guang", "UIBase");
              s_atlasSprite.Add("common_icon_jifen2", "UIBase");
              s_atlasSprite.Add("common_icon_jinengsuo", "UIBase");
              s_atlasSprite.Add("common_icon_liaotian", "UIBase");
              s_atlasSprite.Add("common_icon_paihangbang", "UIBase");
              s_atlasSprite.Add("common_icon_shangla", "UIBase");
              s_atlasSprite.Add("common_icon_weikaiqi", "UIBase");
              s_atlasSprite.Add("common_icon_xiala", "UIBase");
              s_atlasSprite.Add("common_icon_zhandouli", "UIBase");
              s_atlasSprite.Add("common_jianglibaoxiang", "UIBase");
              s_atlasSprite.Add("common_jianglibaoxiang2", "UIBase");
              s_atlasSprite.Add("common_jianglibaoxiang3", "UIBase");
              s_atlasSprite.Add("common_jianglibaoxiang3_l", "UIBase");
              s_atlasSprite.Add("common_jiban_di_mingzi", "UIBase");
              s_atlasSprite.Add("common_jindudi", "UIBase");
              s_atlasSprite.Add("common_jindudi2", "UIBase");
              s_atlasSprite.Add("common_jindu_hong", "UIBase");
              s_atlasSprite.Add("common_jindu_hong_gaoguang", "UIBase");
              s_atlasSprite.Add("common_jindu_lan", "UIBase");
              s_atlasSprite.Add("common_jindu_lan_gaoguang", "UIBase");
              s_atlasSprite.Add("common_jindu_lv", "UIBase");
              s_atlasSprite.Add("common_jindu_lv_gaoguang", "UIBase");
              s_atlasSprite.Add("common_jinhuajiantou", "UIBase");
              s_atlasSprite.Add("common_liebiaodi_fengexian", "UIBase");
              s_atlasSprite.Add("common_mlyl_bg_touxiang", "UIBase");
              s_atlasSprite.Add("common_moling_bg_hx_cheng", "UIBase");
              s_atlasSprite.Add("common_moling_bg_hx_hong", "UIBase");
              s_atlasSprite.Add("common_moling_bg_hx_lan", "UIBase");
              s_atlasSprite.Add("common_moling_bg_hx_lv", "UIBase");
              s_atlasSprite.Add("common_moling_bg_hx_zi", "UIBase");
              s_atlasSprite.Add("common_moling_bg_pt_cheng", "UIBase");
              s_atlasSprite.Add("common_moling_bg_pt_hong", "UIBase");
              s_atlasSprite.Add("common_moling_bg_pt_lan", "UIBase");
              s_atlasSprite.Add("common_moling_bg_pt_lv", "UIBase");
              s_atlasSprite.Add("common_moling_bg_pt_zi", "UIBase");
              s_atlasSprite.Add("common_moling_fengexian_xin", "UIBase");
              s_atlasSprite.Add("common_mz_lv", "UIBase");
              s_atlasSprite.Add("common_mz_lv_bai", "UIBase");
              s_atlasSprite.Add("common_paihangbangBG", "UIBase");
              s_atlasSprite.Add("common_pinzhidi", "UIBase");
              s_atlasSprite.Add("common_riqifengexian", "UIBase");
              s_atlasSprite.Add("common_shaixuan_botton", "UIBase");
              s_atlasSprite.Add("common_shaixuan_di", "UIBase");
              s_atlasSprite.Add("common_shouqin", "UIBase");
              s_atlasSprite.Add("common_tipsfengexian", "UIBase");
              s_atlasSprite.Add("common_tipsfengexiandian", "UIBase");
              s_atlasSprite.Add("common_wenzijianbiandi", "UIBase");
              s_atlasSprite.Add("common_yilingqu", "UIBase");
              s_atlasSprite.Add("common_yindaojiantou", "UIBase");
              s_atlasSprite.Add("common_zhanqian_bosskuang", "UIBase");
              s_atlasSprite.Add("common_zhezhao", "UIBase");
              s_atlasSprite.Add("cwjh_dengjidi", "UIBase");
              s_atlasSprite.Add("cwsp_di_jindudi", "UIBase");
              s_atlasSprite.Add("cw_button_chakan", "UIBase");
              s_atlasSprite.Add("cw_button_suokai", "UIBase");
              s_atlasSprite.Add("cw_di_fengexian", "UIBase");
              s_atlasSprite.Add("cw_di_xinxi", "UIBase");
              s_atlasSprite.Add("cw_icon_bs", "UIBase");
              s_atlasSprite.Add("cw_icon_pinglun", "UIBase");
              s_atlasSprite.Add("cw_juexing_bg3", "UIBase");
              s_atlasSprite.Add("cw_pailie_button", "UIBase");
              s_atlasSprite.Add("cw_pailie_di", "UIBase");
              s_atlasSprite.Add("cw_zhiyeweixuanzhong", "UIBase");
              s_atlasSprite.Add("cw_zhiyexuanzhong", "UIBase");
              s_atlasSprite.Add("czgj_di_fangtou", "UIBase");
              s_atlasSprite.Add("czgj_di_tishi", "UIBase");
              s_atlasSprite.Add("czgj_di_tishij", "UIBase");
              s_atlasSprite.Add("czgj_di_yuantou", "UIBase");
              s_atlasSprite.Add("czgj_jiangli", "UIBase");
              s_atlasSprite.Add("czgj_songmoling_CN", "UIBase");
              s_atlasSprite.Add("czgj_songmoling_EN", "UIBase");
              s_atlasSprite.Add("czgj_youliwu_CN", "UIBase");
              s_atlasSprite.Add("czgj_youliwu_EN", "UIBase");
              s_atlasSprite.Add("fwqh_di_dengjiqianghua", "UIBase");
              s_atlasSprite.Add("glow_0192", "UIBase");
              s_atlasSprite.Add("glow_0196", "UIBase");
              s_atlasSprite.Add("hd_button_shang1", "UIBase");
              s_atlasSprite.Add("hd_button_zuo1", "UIBase");
              s_atlasSprite.Add("hd_button_zuo2", "UIBase");
              s_atlasSprite.Add("hd_icon_xiala", "UIBase");
              s_atlasSprite.Add("hd_icon_xiala1", "UIBase");
              s_atlasSprite.Add("hd_icon_xiaowu", "UIBase");
              s_atlasSprite.Add("hylb_button_zhantie", "UIBase");
              s_atlasSprite.Add("hylb_dengjidi", "UIBase");
              s_atlasSprite.Add("hylb_dengjidi2", "UIBase");
              s_atlasSprite.Add("hylb_di_biaoqingdi1", "UIBase");
              s_atlasSprite.Add("hylb_di_biaoqingdi2", "UIBase");
              s_atlasSprite.Add("hylb_di_duihuakuang", "UIBase");
              s_atlasSprite.Add("hylb_di_shurukuang", "UIBase");
              s_atlasSprite.Add("icon_bossyaoshi", "UIBase");
              s_atlasSprite.Add("jiban_tubiaodi", "UIBase");
              s_atlasSprite.Add("jineng_manjidi", "UIBase");
              s_atlasSprite.Add("jingjichang_chacha", "UIBase");
              s_atlasSprite.Add("juqin_bg_duihua", "UIBase");
              s_atlasSprite.Add("juqin_bg_mask", "UIBase");
              s_atlasSprite.Add("juqin_bg_mingzi", "UIBase");
              s_atlasSprite.Add("juqin_jixu", "UIBase");
              s_atlasSprite.Add("juqin_tiaoguo", "UIBase");
              s_atlasSprite.Add("kqzd_di_difangzhenrong", "UIBase");
              s_atlasSprite.Add("kqzd_di_xiaobiaoti", "UIBase");
              s_atlasSprite.Add("kqzd_icon_lueduojilu", "UIBase");
              s_atlasSprite.Add("kqzd_ziyuanquan", "UIBase");
              s_atlasSprite.Add("kuangqu_di_info01", "UIBase");
              s_atlasSprite.Add("lts_rytq_fengexian", "UIBase");
              s_atlasSprite.Add("lt_button_shensuo", "UIBase");
              s_atlasSprite.Add("lt_di_bantoudadi", "UIBase");
              s_atlasSprite.Add("mjts_di_tongguo", "UIBase");
              s_atlasSprite.Add("mjts_icon_biandui", "UIBase");
              s_atlasSprite.Add("mjts_icon_dangqianjiangli", "UIBase");
              s_atlasSprite.Add("mjts_icon_shangsheng", "UIBase");
              s_atlasSprite.Add("mjts_icon_xiajiang", "UIBase");
              s_atlasSprite.Add("mjtx_zhuzhen_CN", "UIBase");
              s_atlasSprite.Add("mjtx_zhuzhen_EN", "UIBase");
              s_atlasSprite.Add("moling_bg_TAB", "UIBase");
              s_atlasSprite.Add("moling_bg_zhanli", "UIBase");
              s_atlasSprite.Add("moling_TAB_xuanzhong", "UIBase");
              s_atlasSprite.Add("mrcz_baozangta1", "UIBase");
              s_atlasSprite.Add("mwsl_paihangfenge", "UIBase");
              s_atlasSprite.Add("pata_button_tiaoz", "UIBase");
              s_atlasSprite.Add("renwu_jianglidi", "UIBase");
              s_atlasSprite.Add("ryzl_button_bofang", "UIBase");
              s_atlasSprite.Add("ryzl_rongyaobang_hongbao", "UIBase");
              s_atlasSprite.Add("sc_botton_guanbi", "UIBase");
              s_atlasSprite.Add("sc_button_chongzhi", "UIBase");
              s_atlasSprite.Add("shangdiantubiao ", "UIBase");
              s_atlasSprite.Add("shenqi_biaotidi2", "UIBase");
              s_atlasSprite.Add("shenqi_dengjidi", "UIBase");
              s_atlasSprite.Add("shenqi_di", "UIBase");
              s_atlasSprite.Add("shenqi_xiaobiaoti2", "UIBase");
              s_atlasSprite.Add("texiaoguang", "UIBase");
              s_atlasSprite.Add("tsdxc_icon_pm1", "UIBase");
              s_atlasSprite.Add("tsdxc_icon_pm2", "UIBase");
              s_atlasSprite.Add("tsdxc_icon_pm3", "UIBase");
              s_atlasSprite.Add("wdrq_dibian", "UIBase");
              s_atlasSprite.Add("wdrq_di_duihuakuang", "UIBase");
              s_atlasSprite.Add("wenhao", "UIBase");
              s_atlasSprite.Add("wuqi_tab_xx1", "UIBase");
              s_atlasSprite.Add("wuqi_tab_xx2", "UIBase");
              s_atlasSprite.Add("xld_di_xuanxiangxian", "UIBase");
              s_atlasSprite.Add("xld_icon_bianji", "UIBase");
              s_atlasSprite.Add("xld_icon_jia1", "UIBase");
              s_atlasSprite.Add("xld_shijian_baoxiang", "UIBase");
              s_atlasSprite.Add("xly_bg_tips_guanbi", "UIBase");
              s_atlasSprite.Add("xly_button_cheng", "UIBase");
              s_atlasSprite.Add("xly_button_hui", "UIBase");
              s_atlasSprite.Add("xly_button_lv", "UIBase");
              s_atlasSprite.Add("xly_fmsl_fengexian", "UIBase");
              s_atlasSprite.Add("xsjf_tab_weikaiqi", "UIBase");
              s_atlasSprite.Add("xuanshang_yeqian_xuanzhong", "UIBase");
              s_atlasSprite.Add("xuyuan_xinxibg", "UIBase");
              s_atlasSprite.Add("xyc_yilingqu_CN", "UIBase");
              s_atlasSprite.Add("xyc_yilingqu_EN", "UIBase");
              s_atlasSprite.Add("youjian_icon_xian", "UIBase");
              s_atlasSprite.Add("yqsl_di_xuetiao", "UIBase");
              s_atlasSprite.Add("yqsl_gongxitongguan_mz_CN", "UIBase");
              s_atlasSprite.Add("yqsl_gongxitongguan_mz_EN", "UIBase");
              s_atlasSprite.Add("yqsl_icon_suo", "UIBase");
              s_atlasSprite.Add("yqsl_jiangpd", "UIBase");
              s_atlasSprite.Add("zdyml_icon", "UIBase");
              s_atlasSprite.Add("zhandou_di_xuetiao2", "UIBase");
              s_atlasSprite.Add("zhanli_bg", "UIBase");
              s_atlasSprite.Add("zhanli_icon", "UIBase");
              s_atlasSprite.Add("zhanli_icon2", "UIBase");
              s_atlasSprite.Add("zhuxian_baoxiang_01", "UIBase");
              s_atlasSprite.Add("zhuxian_baoxiang_02", "UIBase");
              s_atlasSprite.Add("zhuxian_baoxiang_03", "UIBase");
              s_atlasSprite.Add("zjm_button_gongnengshensuo", "UIBase");
              s_atlasSprite.Add("zjm_chongwu", "UIBase");
              s_atlasSprite.Add("zjm_dengjilibao", "UIBase");
              s_atlasSprite.Add("zjm_di_vip", "UIBase");
              s_atlasSprite.Add("zjm_fuwen", "UIBase");
              s_atlasSprite.Add("zjm_gantanhao_huang", "UIBase");
              s_atlasSprite.Add("zjm_gantanhao_hui", "UIBase");
              s_atlasSprite.Add("zjm_gantanhao_lv", "UIBase");
              s_atlasSprite.Add("zjm_gongnengdi_3", "UIBase");
              s_atlasSprite.Add("zjm_gongnengdi_glow", "UIBase");
              s_atlasSprite.Add("zjm_renwu", "UIBase");
              s_atlasSprite.Add("zjm_vip_CN", "UIBase");
              s_atlasSprite.Add("zjm_vip_EN", "UIBase");
              s_atlasSprite.Add("zjm_xitongtongzhi", "UIBase");
              s_atlasSprite.Add("zxbaoxiang_di", "UIBase");
              s_atlasSprite.Add("zxcg_botton_jixu", "UIBase");
              s_atlasSprite.Add("zxcg_botton_jixujiantou", "UIBase");
              s_atlasSprite.Add("zxcg_icon_kuaisuguaji", "UIBase");
              s_atlasSprite.Add("zxcg_icon_shuoming", "UIBase");
              s_atlasSprite.Add("zxcg_xiayiguan", "UIBase");
              s_atlasSprite.Add("zxjq_gbjq_tb", "UIBase");
              s_atlasSprite.Add("beibao_louceng", "UIBase2");
              s_atlasSprite.Add("beizhan_jineng_yizhuangbei_mz_CN", "UIBase2");
              s_atlasSprite.Add("beizhan_jineng_yizhuangbei_mz_EN", "UIBase2");
              s_atlasSprite.Add("chongzhi_di_yeka", "UIBase2");
              s_atlasSprite.Add("cjh_051", "UIBase2");
              s_atlasSprite.Add("cjiu_bg_baoxiang", "UIBase2");
              s_atlasSprite.Add("common_botton_fenxiang", "UIBase2");
              s_atlasSprite.Add("common_btn_zxrw1", "UIBase2");
              s_atlasSprite.Add("common_btn_zxrw2", "UIBase2");
              s_atlasSprite.Add("common_btn_zxrw3", "UIBase2");
              s_atlasSprite.Add("common_di_bg", "UIBase2");
              s_atlasSprite.Add("common_di_haoyou", "UIBase2");
              s_atlasSprite.Add("common_di_haoyou_tabdi", "UIBase2");
              s_atlasSprite.Add("common_di_kongbaiyeNPC", "UIBase2");
              s_atlasSprite.Add("common_di_liebiaofenge1", "UIBase2");
              s_atlasSprite.Add("common_di_xiaobiaoti", "UIBase2");
              s_atlasSprite.Add("common_di_xiaobiaoti2", "UIBase2");
              s_atlasSprite.Add("common_duiwu_xuanzhong", "UIBase2");
              s_atlasSprite.Add("common_icon_biaoqian_baofa", "UIBase2");
              s_atlasSprite.Add("common_icon_biaoqian_fangyu", "UIBase2");
              s_atlasSprite.Add("common_icon_biaoqian_jianyi", "UIBase2");
              s_atlasSprite.Add("common_icon_biaoqian_kongzhi", "UIBase2");
              s_atlasSprite.Add("common_icon_biaoqian_qunshang", "UIBase2");
              s_atlasSprite.Add("common_icon_biaoqian_zengyi", "UIBase2");
              s_atlasSprite.Add("common_icon_biaoqian_zhiliao", "UIBase2");
              s_atlasSprite.Add("common_icon_jia1", "UIBase2");
              s_atlasSprite.Add("common_icon_jia2", "UIBase2");
              s_atlasSprite.Add("common_icon_jihua", "UIBase2");
              s_atlasSprite.Add("common_icon_shanian", "UIBase2");
              s_atlasSprite.Add("common_icon_shijian", "UIBase2");
              s_atlasSprite.Add("common_icon_xingxinghong", "UIBase2");
              s_atlasSprite.Add("common_icon_xingxinghuang", "UIBase2");
              s_atlasSprite.Add("common_icon_xingxinghui", "UIBase2");
              s_atlasSprite.Add("common_icon_zhiye_all", "UIBase2");
              s_atlasSprite.Add("common_icon_zhiye_diyu", "UIBase2");
              s_atlasSprite.Add("common_icon_zhiye_diyu2", "UIBase2");
              s_atlasSprite.Add("common_icon_zhiye_manhuang", "UIBase2");
              s_atlasSprite.Add("common_icon_zhiye_manhuang2", "UIBase2");
              s_atlasSprite.Add("common_icon_zhiye_shenyuan", "UIBase2");
              s_atlasSprite.Add("common_icon_zhiye_shenyuan2", "UIBase2");
              s_atlasSprite.Add("common_icon_zhiye_ziran", "UIBase2");
              s_atlasSprite.Add("common_icon_zhiye_ziran2", "UIBase2");
              s_atlasSprite.Add("common_icon_zhufukabao", "UIBase2");
              s_atlasSprite.Add("common_jiantou_tisheng", "UIBase2");
              s_atlasSprite.Add("common_jindutiao_dian1", "UIBase2");
              s_atlasSprite.Add("common_jindutiao_dian2", "UIBase2");
              s_atlasSprite.Add("common_mjkq_frame_wenzi", "UIBase2");
              s_atlasSprite.Add("common_moling_hexing_cheng", "UIBase2");
              s_atlasSprite.Add("common_moling_hexing_hong", "UIBase2");
              s_atlasSprite.Add("common_moling_hexing_lan", "UIBase2");
              s_atlasSprite.Add("common_moling_hexing_lv", "UIBase2");
              s_atlasSprite.Add("common_moling_hexing_zi", "UIBase2");
              s_atlasSprite.Add("common_xly_ch_jin", "UIBase2");
              s_atlasSprite.Add("common_xly_ch_lan", "UIBase2");
              s_atlasSprite.Add("common_xly_ch_zi", "UIBase2");
              s_atlasSprite.Add("common_xly_jiantou1", "UIBase2");
              s_atlasSprite.Add("common_xly_jiantou2", "UIBase2");
              s_atlasSprite.Add("common_yz_icon_moling1", "UIBase2");
              s_atlasSprite.Add("common_zhanqian_zuijintongguan", "UIBase2");
              s_atlasSprite.Add("cwwt_icon_pinzhi_hong", "UIBase2");
              s_atlasSprite.Add("cwwt_icon_pinzhi_huang", "UIBase2");
              s_atlasSprite.Add("cwwt_icon_pinzhi_hui", "UIBase2");
              s_atlasSprite.Add("cwwt_icon_pinzhi_lan", "UIBase2");
              s_atlasSprite.Add("cwwt_icon_pinzhi_lv", "UIBase2");
              s_atlasSprite.Add("cwwt_icon_pinzhi_zi", "UIBase2");
              s_atlasSprite.Add("cwwt_shengji2_CN", "UIBase2");
              s_atlasSprite.Add("cwwt_shengji2_EN", "UIBase2");
              s_atlasSprite.Add("cw_button_suoguan", "UIBase2");
              s_atlasSprite.Add("cw_icon_zhonglan1", "UIBase2");
              s_atlasSprite.Add("cw_icon_zhonglan2", "UIBase2");
              s_atlasSprite.Add("cw_jiahao", "UIBase2");
              s_atlasSprite.Add("cw_mz_xhd_CN", "UIBase2");
              s_atlasSprite.Add("cw_mz_xhd_EN", "UIBase2");
              s_atlasSprite.Add("cw_mz_zhuanhuanzhong_CN", "UIBase2");
              s_atlasSprite.Add("cw_mz_zhuanhuanzhong_EN", "UIBase2");
              s_atlasSprite.Add("cw_suodingzhong_mz_CN", "UIBase2");
              s_atlasSprite.Add("cw_suodingzhong_mz_EN", "UIBase2");
              s_atlasSprite.Add("cw_zuduizhong_mz_CN", "UIBase2");
              s_atlasSprite.Add("cw_zuduizhong_mz_EN", "UIBase2");
              s_atlasSprite.Add("czgj_xiaodi", "UIBase2");
              s_atlasSprite.Add("dafuwong_di_tiaomu", "UIBase2");
              s_atlasSprite.Add("di_hqtj", "UIBase2");
              s_atlasSprite.Add("di_zuigao", "UIBase2");
              s_atlasSprite.Add("fwbb_1", "UIBase2");
              s_atlasSprite.Add("fwbb_jiantouda", "UIBase2");
              s_atlasSprite.Add("fwmz_icon_sc", "UIBase2");
              s_atlasSprite.Add("fwmz_mz_xianding_CN", "UIBase2");
              s_atlasSprite.Add("fwmz_mz_xianding_EN", "UIBase2");
              s_atlasSprite.Add("gongxun_tubiao", "UIBase2");
              s_atlasSprite.Add("jiban_cheng", "UIBase2");
              s_atlasSprite.Add("jiban_di_1", "UIBase2");
              s_atlasSprite.Add("jiban_di_2", "UIBase2");
              s_atlasSprite.Add("jiban_di_4", "UIBase2");
              s_atlasSprite.Add("jiban_di_6", "UIBase2");
              s_atlasSprite.Add("jiban_di_8", "UIBase2");
              s_atlasSprite.Add("jiban_di_miaosu", "UIBase2");
              s_atlasSprite.Add("jiban_di_zi", "UIBase2");
              s_atlasSprite.Add("jiban_hong", "UIBase2");
              s_atlasSprite.Add("jiban_lv", "UIBase2");
              s_atlasSprite.Add("kqzd_icon_bai_CN", "UIBase2");
              s_atlasSprite.Add("kqzd_icon_bai_EN", "UIBase2");
              s_atlasSprite.Add("kqzd_icon_sheng_CN", "UIBase2");
              s_atlasSprite.Add("kqzd_icon_sheng_EN", "UIBase2");
              s_atlasSprite.Add("leitai_bg_mask", "UIBase2");
              s_atlasSprite.Add("leitai_tq_mwsl", "UIBase2");
              s_atlasSprite.Add("leitai_tq_qytz", "UIBase2");
              s_atlasSprite.Add("leitai_tq_qyzsl", "UIBase2");
              s_atlasSprite.Add("leitai_tq_rysd", "UIBase2");
              s_atlasSprite.Add("leitai_tq_ttzl", "UIBase2");
              s_atlasSprite.Add("leitai_tq_zbx", "UIBase2");
              s_atlasSprite.Add("leitai_tq_zd", "UIBase2");
              s_atlasSprite.Add("mjts_icon_baoji", "UIBase2");
              s_atlasSprite.Add("mjts_icon_fangyu", "UIBase2");
              s_atlasSprite.Add("mjts_icon_gongfangxue", "UIBase2");
              s_atlasSprite.Add("mjts_icon_gongji", "UIBase2");
              s_atlasSprite.Add("mjts_icon_shengming", "UIBase2");
              s_atlasSprite.Add("mlyl_yijiesuo", "UIBase2");
              s_atlasSprite.Add("mwsl_bg_tanchuang", "UIBase2");
              s_atlasSprite.Add("mwsl_di_tuijianzhanli", "UIBase2");
              s_atlasSprite.Add("mwsl_fengexian", "UIBase2");
              s_atlasSprite.Add("mwsl_swts_bg_di", "UIBase2");
              s_atlasSprite.Add("mwsl_xuanzhongkuang", "UIBase2");
              s_atlasSprite.Add("pipei_icon_renwu", "UIBase2");
              s_atlasSprite.Add("playskill_01", "UIBase2");
              s_atlasSprite.Add("playskill_02", "UIBase2");
              s_atlasSprite.Add("playskill_03", "UIBase2");
              s_atlasSprite.Add("playskill_04", "UIBase2");
              s_atlasSprite.Add("playskill_05", "UIBase2");
              s_atlasSprite.Add("playskill_06", "UIBase2");
              s_atlasSprite.Add("qysl_mz_yizhenwang_CN", "UIBase2");
              s_atlasSprite.Add("qysl_mz_yizhenwang_EN", "UIBase2");
              s_atlasSprite.Add("ryzl_button_xiangqing", "UIBase2");
              s_atlasSprite.Add("ryzl_danmudi", "UIBase2");
              s_atlasSprite.Add("ryzl_danmuguan", "UIBase2");
              s_atlasSprite.Add("ryzl_danmu_kai", "UIBase2");
              s_atlasSprite.Add("ryzl_danmu_kaiguandi", "UIBase2");
              s_atlasSprite.Add("shangcheng_icon_bg", "UIBase2");
              s_atlasSprite.Add("shangcheng_xuanzhong", "UIBase2");
              s_atlasSprite.Add("shenqi_button_lingqu", "UIBase2");
              s_atlasSprite.Add("shenqi_jindu_1", "UIBase2");
              s_atlasSprite.Add("shenqi_jindu_2", "UIBase2");
              s_atlasSprite.Add("shenqi_jindu_di", "UIBase2");
              s_atlasSprite.Add("shenqi_jindu_di2", "UIBase2");
              s_atlasSprite.Add("shouchong_guanbi", "UIBase2");
              s_atlasSprite.Add("tqxl_biaotou", "UIBase2");
              s_atlasSprite.Add("ui_textures_07", "UIBase2");
              s_atlasSprite.Add("ui_xinshouyindao_eff02", "UIBase2");
              s_atlasSprite.Add("vip_di_lingxing", "UIBase2");
              s_atlasSprite.Add("wjjt_bg_tips", "UIBase2");
              s_atlasSprite.Add("xuyuan_di_ms", "UIBase2");
              s_atlasSprite.Add("ygzh_jiantou", "UIBase2");
              s_atlasSprite.Add("ygzh_tishidi", "UIBase2");
              s_atlasSprite.Add("ygzh_zhaohuan_gaoji", "UIBase2");
              s_atlasSprite.Add("ygzh_zhaohuan_putong", "UIBase2");
              s_atlasSprite.Add("yz_ditu_button_chakan", "UIBase2");
              s_atlasSprite.Add("yz_ditu_yuandi", "UIBase2");
              s_atlasSprite.Add("yz_icon_tili", "UIBase2");
              s_atlasSprite.Add("yz_icon_tilidi", "UIBase2");
              s_atlasSprite.Add("zdyml_weixuanzhong", "UIBase2");
              s_atlasSprite.Add("zdyml_xuanzhong", "UIBase2");
              s_atlasSprite.Add("uieffect_glow_001", "UIEffect");
              s_atlasSprite.Add("uieffect_glow_002", "UIEffect");
              s_atlasSprite.Add("uieffect_glow_003", "UIEffect");
              s_atlasSprite.Add("uieffect_glow_005", "UIEffect");
              s_atlasSprite.Add("uieffect_glow_008", "UIEffect");
              s_atlasSprite.Add("uieffect_zhen_01", "UIEffect");
              s_atlasSprite.Add("uieffect_zhen_02", "UIEffect");
              s_atlasSprite.Add("uieffect_zhen_03", "UIEffect");
              s_atlasSprite.Add("uieffect_zhen_04", "UIEffect");
              s_atlasSprite.Add("uieffect_zhen_05", "UIEffect");
              s_atlasSprite.Add("uieffect_zhen_06", "UIEffect");
              s_atlasSprite.Add("uieffect_zhen_07", "UIEffect");
              s_atlasSprite.Add("ui_effect_5003", "UIEffect");
              s_atlasSprite.Add("ui_eff_guang_01", "UIEffect");
              s_atlasSprite.Add("ui_jzjs_glow_001", "UIEffect");
              s_atlasSprite.Add("ui_jzjs_glow_002", "UIEffect");
              s_atlasSprite.Add("ui_textures_04", "UIEffect");
              s_atlasSprite.Add("ui_textures_06", "UIEffect");
              s_atlasSprite.Add("ryq_paihangdi_1", "UniversalRankView");
              s_atlasSprite.Add("ryq_paihangdi_2", "UniversalRankView");
              s_atlasSprite.Add("ryq_paihangdi_3", "UniversalRankView");
              s_atlasSprite.Add("ryq_paihangdi_4", "UniversalRankView");
              s_atlasSprite.Add("ryq_paihangdi_4_zs", "UniversalRankView");
              s_atlasSprite.Add("ryq_paihang_bg", "UniversalRankView");
              s_atlasSprite.Add("ryq_paihang_leimu", "UniversalRankView");
              s_atlasSprite.Add("ryq_paihang_zhanli", "UniversalRankView");
              s_atlasSprite.Add("ryq_xuweiyidai", "UniversalRankView");
              s_atlasSprite.Add("common_icon_zhuangsi", "VipView");
              s_atlasSprite.Add("di_hqtj_icon_czhq", "VipView");
              s_atlasSprite.Add("di_hqtj_icon_jbmw", "VipView");
              s_atlasSprite.Add("di_hqtj_icon_mwbx", "VipView");
              s_atlasSprite.Add("vip_di_tequan", "VipView");
              s_atlasSprite.Add("vip_di_tequandi", "VipView");
              s_atlasSprite.Add("vip_mz_libao_CN", "VipView");
              s_atlasSprite.Add("vip_mz_libao_EN", "VipView");
              s_atlasSprite.Add("vip_mz_tequan_CN", "VipView");
              s_atlasSprite.Add("vip_mz_tequan_EN", "VipView");
              s_atlasSprite.Add("mrlw_button", "WheelView");
              s_atlasSprite.Add("mrlw_guanggao", "WheelView");
              s_atlasSprite.Add("mrlw_meiriliwu_CN", "WheelView");
              s_atlasSprite.Add("mrlw_meiriliwu_EN", "WheelView");
              s_atlasSprite.Add("mrlw_xuanzhong", "WheelView");
              s_atlasSprite.Add("mrlw_zhizhen", "WheelView");
              s_atlasSprite.Add("mrlw_zhuanpan", "WheelView");
              s_atlasSprite.Add("mrlw_zhuanpandi", "WheelView");
              s_atlasSprite.Add("mrlw_zhuanpankuang", "WheelView");
              s_atlasSprite.Add("mrlw_zhuanpanmohu", "WheelView");
              s_atlasSprite.Add("bk_baoshi", "Wiki");
              s_atlasSprite.Add("bk_di", "Wiki");
              s_atlasSprite.Add("bk_fuwen", "Wiki");
              s_atlasSprite.Add("bk_gongming", "Wiki");
              s_atlasSprite.Add("bk_jinjie", "Wiki");
              s_atlasSprite.Add("bk_juexing", "Wiki");
              s_atlasSprite.Add("bk_shengji", "Wiki");
              s_atlasSprite.Add("bk_shenqi", "Wiki");
              s_atlasSprite.Add("bk_tupo", "Wiki");
              s_atlasSprite.Add("xuyuan_biaotibg", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_biaoti_CN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_biaoti_EN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_btn", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_di", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_infobg", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_infobg02", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_infobg02_glow", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_juese", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_Text_CN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_Text_EN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_Text_tanke_CN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_Text_tanke_EN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_Text_yuancheng_CN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_Text_yuancheng_EN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_Text_zhanshi_CN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_Text_zhanshi_EN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_Text__EN", "WishWellBanner");
              s_atlasSprite.Add("xuyuan_Button", "WishWellView");
              s_atlasSprite.Add("xuyuan_chibang", "WishWellView");
              s_atlasSprite.Add("xuyuan_dizuo", "WishWellView");
              s_atlasSprite.Add("xuyuan_di_daoju", "WishWellView");
              s_atlasSprite.Add("xuyuan_di_daoju_dq", "WishWellView");
              s_atlasSprite.Add("xuyuan_icon_bx", "WishWellView");
              s_atlasSprite.Add("xuyuan_jindutiao01", "WishWellView");
              s_atlasSprite.Add("xuyuan_jindutiao02", "WishWellView");
              s_atlasSprite.Add("xuyuan_jindutiao03", "WishWellView");
              s_atlasSprite.Add("xuyuan_jindutiao05", "WishWellView");
              s_atlasSprite.Add("xuyuan_jindutiaobg", "WishWellView");
              s_atlasSprite.Add("xuyuan_name02bg", "WishWellView");
              s_atlasSprite.Add("xuyuan_namebg", "WishWellView");
              s_atlasSprite.Add("xuyuan_shuiqiu", "WishWellView");
              s_atlasSprite.Add("xuyuan_timebg", "WishWellView");
              s_atlasSprite.Add("xuyuan_Tips", "WishWellView");
              s_atlasSprite.Add("xuyuan_tishibg", "WishWellView");
              s_atlasSprite.Add("xuyuan_wenhao", "WishWellView");
              s_atlasSprite.Add("xuyuan_xuanzhong", "WishWellView");
              s_atlasSprite.Add("xuyuan_zhuangshi", "WishWellView");
              s_atlasSprite.Add("xuyuan_zhuangshi_guang", "WishWellView");
              s_atlasSprite.Add("xuyuan_zhuangshi_guang2", "WishWellView");
              s_atlasSprite.Add("Center", "WordMap");
              s_atlasSprite.Add("FiveUnLcok", "WordMap");
              s_atlasSprite.Add("FourUnLcok", "WordMap");
              s_atlasSprite.Add("OneUnLock", "WordMap");
              s_atlasSprite.Add("SevenUnLock", "WordMap");
              s_atlasSprite.Add("SixUnLock", "WordMap");
              s_atlasSprite.Add("sjdt_da_1_CN", "WordMap");
              s_atlasSprite.Add("sjdt_da_1_EN", "WordMap");
              s_atlasSprite.Add("sjdt_da_2_CN", "WordMap");
              s_atlasSprite.Add("sjdt_da_2_EN", "WordMap");
              s_atlasSprite.Add("sjdt_da_3_CN", "WordMap");
              s_atlasSprite.Add("sjdt_da_3_EN", "WordMap");
              s_atlasSprite.Add("sjdt_da_4_CN", "WordMap");
              s_atlasSprite.Add("sjdt_da_4_EN", "WordMap");
              s_atlasSprite.Add("sjdt_da_5_CN", "WordMap");
              s_atlasSprite.Add("sjdt_da_5_EN", "WordMap");
              s_atlasSprite.Add("sjdt_da_6_CN", "WordMap");
              s_atlasSprite.Add("sjdt_da_6_EN", "WordMap");
              s_atlasSprite.Add("sjdt_da_7_CN", "WordMap");
              s_atlasSprite.Add("sjdt_da_7_EN", "WordMap");
              s_atlasSprite.Add("sjdt_da_8_CN", "WordMap");
              s_atlasSprite.Add("sjdt_da_8_EN", "WordMap");
              s_atlasSprite.Add("sjdt_nandu10_1", "WordMap");
              s_atlasSprite.Add("sjdt_nandu10_2", "WordMap");
              s_atlasSprite.Add("sjdt_nandu1_1", "WordMap");
              s_atlasSprite.Add("sjdt_nandu1_2", "WordMap");
              s_atlasSprite.Add("sjdt_nandu2_", "WordMap");
              s_atlasSprite.Add("sjdt_nandu2_1", "WordMap");
              s_atlasSprite.Add("sjdt_nandu3_1", "WordMap");
              s_atlasSprite.Add("sjdt_nandu3_2", "WordMap");
              s_atlasSprite.Add("sjdt_nandu4_1", "WordMap");
              s_atlasSprite.Add("sjdt_nandu4_2", "WordMap");
              s_atlasSprite.Add("sjdt_nandu5_1", "WordMap");
              s_atlasSprite.Add("sjdt_nandu5_2", "WordMap");
              s_atlasSprite.Add("sjdt_nandu6_1", "WordMap");
              s_atlasSprite.Add("sjdt_nandu6_2", "WordMap");
              s_atlasSprite.Add("sjdt_nandu7_1", "WordMap");
              s_atlasSprite.Add("sjdt_nandu7_2", "WordMap");
              s_atlasSprite.Add("sjdt_nandu8_1", "WordMap");
              s_atlasSprite.Add("sjdt_nandu8_2", "WordMap");
              s_atlasSprite.Add("sjdt_nandu9_1", "WordMap");
              s_atlasSprite.Add("sjdt_nandu9_2", "WordMap");
              s_atlasSprite.Add("sjdt_nandu_di", "WordMap");
              s_atlasSprite.Add("sjdt_nandu_jiantou", "WordMap");
              s_atlasSprite.Add("sjdt_nandu_tiao", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_10_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_10_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_11_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_11_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_12_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_12_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_13_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_13_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_14_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_14_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_15_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_15_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_16_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_16_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_17_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_17_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_18_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_18_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_19_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_19_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_20_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_20_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_21_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_21_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_22_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_22_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_23_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_23_EN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_9_CN", "WordMap");
              s_atlasSprite.Add("sjdt_xiao_9_EN", "WordMap");
              s_atlasSprite.Add("ThreeUnLock", "WordMap");
              s_atlasSprite.Add("Top", "WordMap");
              s_atlasSprite.Add("Top_1", "WordMap");
              s_atlasSprite.Add("TwoUnLock", "WordMap");
              s_atlasSprite.Add("WordMapdi1", "WordMap");
              s_atlasSprite.Add("WordMapdi2", "WordMap");
              s_atlasSprite.Add("WordMapdi3", "WordMap");
              s_atlasSprite.Add("WordMapdi4", "WordMap");
              s_atlasSprite.Add("WorldMapchuansongmen", "WordMap");
              s_atlasSprite.Add("WorldMapdiaoxiang", "WordMap");
              s_atlasSprite.Add("WorldMaphua1", "WordMap");
              s_atlasSprite.Add("WorldMaps1", "WordMap");
              s_atlasSprite.Add("WorldMaps2", "WordMap");
              s_atlasSprite.Add("WorldMaps3", "WordMap");
              s_atlasSprite.Add("WorldMaps4", "WordMap");
              s_atlasSprite.Add("WorldMaps56", "WordMap");
              s_atlasSprite.Add("WorldMaps7", "WordMap");
              s_atlasSprite.Add("WorldMapzuobiao", "WordMap");
              s_atlasSprite.Add("zxcg_tongguandi", "WordMap");
              s_atlasSprite.Add("Bottom", "WordMap_NA");
              s_atlasSprite.Add("lyg_di", "ZeroBuy");
              s_atlasSprite.Add("lyg_di_bglow", "ZeroBuy");
              s_atlasSprite.Add("lyg_di_fazhen", "ZeroBuy");
              s_atlasSprite.Add("lyg_mz_CN", "ZeroBuy");
              s_atlasSprite.Add("lyg_mz_EN", "ZeroBuy");
              s_atlasSprite.Add("lyg_quanquandi", "ZeroBuy");
              s_atlasSprite.Add("ziranshuxing_caodi", "Ziranshuxing");
              s_atlasSprite.Add("ziranshuxing_dashu", "Ziranshuxing");
              s_atlasSprite.Add("ziranshuxing_bg1", "Ziranshuxing_NA");
              s_atlasSprite.Add("ziranzhanshi_dashu", "Ziranzhanshi");
              s_atlasSprite.Add("ziranzhanshi_zhiran_1", "Ziranzhanshi");
              s_atlasSprite.Add("ziranzhanshi_bg", "Ziranzhanshi_NA");


            //这里表明哪些Sprite资源存在多语言版本
            s_localizationSpriteName = new List<string>
            {
"hddl_mz_bqdj",
"mz_flzx",
"mz_hdzx",
"mrqd_mz_mrqd",
"mrqd_mz_xcy",
"qrmb_mw",
"qrmb_xcy",
"kgg_gk",
"kgg_mfhd",
"kgg_mianfei",
"kkg_kanguanggaodeliwu",
"hd_mz_yzdqq",
"ygzh_jitankapai_mz_diyu",
"ygzh_jitankapai_mz_manhuang",
"ygzh_jitankapai_mz_shenyuan",
"ygzh_jitankapai_mz_ziran",
"tqxl_mz1",
"tqxl_mz",
"jingjichang_gongxihuosheng",
"jingjichang_jinji",
"jingjichang_jinshengchenggong",
"jingjichang_title01",
"jingjichang_title02",
"jingjichang_title03",
"jingjichang_zhishengchenggong",
"jjc_banner_1",
"jjc_banner_2",
"jjc_banner_3",
"jjc_banner_4",
"jjc_banner_5",
"jjc_banner_6",
"jiesuan_lose",
"jiesuan_ping",
"jiesuan_win",
"pata_jiesuoxinbossg",
"pata_jiesuoxinboss",
"pata_shoutong",
"mh_chaoxiyou",
"mh_shilianmibao",
"mh_xiyou",
"gongxihuode_mz",
"leitai_qiyu_wz_0",
"leitaisai_ls_tsxt_ls",
"leitaisai_ls_tsxt_sls",
"leitais_jjcg_bt",
"leitai_text_leizhu",
"leitai_text_liansheng",
"lts_mrbx_meiribaoxiang",
"zhandoujijiangkais",
"zudui_text",
"zudui_text_duankai",
"cjiu_leitai",
"cjiu_qita",
"cjiu_zonghe",
"renwu_icon_liansheng_02",
"dfs_guanggaoyu",
"mrcz_chongzhidehaoli",
"ttcz_ttczsjxdl",
"ygzh_text",
"zhfz_gaojizhaohuan_mz",
"zhfz_putongzhaohuan_mz",
"wjjt_jiesuog",
"wjjt_jiesuo",
"moling_tpcg",
"fhj_biaoti",
"sc_leichong",
"sc_shouchong",
"shouchong_chaozhi",
"shouchong_gaojishisiji",
"shouchong_xianxue",
"liebiao2_mz",
"liebiao_mz",
"shenqing2_mz",
"shenqing_mz",
"tuijian2_mz",
"tuijian_mz",
"czgj_gongnengjiesuo",
"ryzl_jingcaichenggong",
"ryzl_jingcaishibai",
"ryzl_dianfengjingji",
"ryzl_rongyaozhilu",
"ryzl_jingcai_vs",
"ryzl_rongyaobang",
"leitai_lsb_wz_ls",
"czgj_songchouka",
"czgj_songmoshi",
"xsyd_gongxihuode",
"xsyd_gongxihuode_guang",
"dengjitisheng_mz_guang",
"dengjitisheng_mz_zi",
"sj_dengjitisheng",
"xinjianzhukaiqi_mz_guang",
"xinjianzhukaiqi_mz_zi",
"shenqi_wujinchengjiu",
"mwsl_jiazai_xinxi",
"jingjichang_vs",
"sp_zhuxian",
"sp_diaoluoduihuan",
"sp_jifenfuben",
"sp_jingji",
"sp_xinshou",
"sp_yuanzheng",
"denglu_facebook",
"denglu_google",
"denglu_huanyouzhe",
"denglu_visitor",
"dl_logo_jiadeer_mz",
"huawei",
"zc_logo",
"dafuwong_kong",
"dafuwong_xingyunxunbao",
"zhuxiantongguan",
"manhua_shenqi_01_02zi1",
"manhua_shenqi_01_03zi1",
"manhua_shenqi_01_04zi1",
"manhua_shenqi_01_05zi1",
"manhua_shenqi_01_06zi1",
"manhua_shenqi_01_06zi2",
"manhua_shenqi_02_01zi",
"manhua_shenqi_02_02zi",
"manhua_shenqi_02_03zi",
"manhua_shenqi_02_zi",
"manhua_shenqi_03_03zi",
"manhua_shenqi_03_04zi2",
"manhua_shenqi_03_04zi",
"manhua_shenqi_04_05zi",
"manhua_shenqi_04_07zi",
"manhua_shenqi_04_02_005",
"manhua_shenqi_04_03_006",
"manhua_shenqi_04_05_005",
"manhua_shenqi_04_05_006",
"manhua_01_02wz1",
"manhua_01_02wz2",
"manhua_01_04wz1",
"manhua_01_05wz",
"manhua_01_06wz",
"manhua_01_09wz",
"manhua_02_01_zi",
"manhua_02_02zi",
"manhua_02_03zi",
"manhua_02_06zi",
"manhua_02_07z",
"manhua_02_09zi",
"manhua_03_05wenzi1",
"manhua_03_05wenzi2",
"manhua_03_05wenzi3",
"manhua_03_05wenzi4",
"manhua_04_01_01_022",
"manhua_04_01_02_015",
"manhua_04_01_03_004",
"manhua_04_01_04_004",
"manhua_04_02_01_014",
"manhua_04_02_02_007",
"manhua_04_02_03_016",
"manhua_04_02_05_006",
"manhua_05_01_01_006",
"manhua_05_01_02_003",
"manhua_05_01_03_006",
"manhua_05_01_03_007",
"manhua_05_01_03_008",
"manhua_05_01_04_010",
"manhua_05_01_04_011",
"manhua_05_01_05_003",
"manhua_05_01_06_009",
"manhua_05_02_01_005",
"manhua_05_02_02_004",
"manhua_05_02_03_005",
"manhua_05_02_04_006",
"manhua_05_02_05_005",
"manhua_06_01wenzi1",
"manhua_06_02wenzi1",
"manhua_06_02wenzi2",
"manhua_06_03wz1",
"manhua_06_03wz2",
"manhua_06_03wz3",
"manhua_06_07zi",
"manhua_06_08zi",
"manhua_06_09zi",
"manhua_06_10wz",
"manhua_07_01_03_006",
"manhua_07_01_03_007",
"manhua_07_01_03_008",
"manhua_07_01_03_009",
"manhua_07_01_03_010",
"manhua_07_01_03_011",
"manhua_07_02_02_002",
"manhua_07_02_05_003",
"manhua_07_02_06_005",
"manhua_07_02_06_006",
"manhua_08_01_013",
"manhua_08_01_014",
"manhua_08_01_015",
"manhua_08_01_016",
"manhua_08_01_017",
"manhua_08_02zi",
"manhua_08_03zi",
"manhua_08_03_016",
"manhua_08_03_017",
"manhua_08_03_018",
"manhua_08_03_019",
"czgj_tongguanzhuxian",
"kqzd_shengji1",
"kqzd_xian",
"chengjiu2_mz",
"chengjiu_mz",
"richang2_mz",
"richang_mz",
"ui_zhycbs_001",
"mwsl_biaoti_gx",
"mwsl_biaoti_yh",
"mwsl_button_da",
"mwsl_button_xiao",
"mwsl_icon_zhaohuan",
"mwsl_rwwc",
"mwsl_jxz",
"mwsl_ytg",
"zhuagui_huodongjieshu",
"migong_caoyuanmigong",
"mwsl_biaoti",
"yk_gjyk",
"yk_shibeifanli1",
"yk_shibeifanli2",
"yk_ykbt",
"xsyd_kuangqu1",
"xsyd_kuangqu2",
"xsyd_kuangqu3",
"xsyd_mijing1",
"xsyd_mijing2",
"xsyd_mijing3",
"xsyd_miwusenlin2",
"xsyd_miwusenlin3",
"xsyd_miwusenlin4",
"xsyd_miwusenlin",
"xsyd_yuanzheng1",
"xsyd_yuanzheng2",
"xsyd_yuanzheng3",
"xsyd_yuanzheng4",
"xsyd_ygzh1",
"xsyd_ygzh2",
"xsyd_yongqishilian1",
"xsyd_yongqishilian2",
"wdrq_tu",
"cwwt_gongxi",
"cwwt_shengji1",
"tequandengjitisheng",
"mlddb_bt",
"mlddb_jies",
"jiesuan_text_jieshuzhandou",
"jiesuan_text_lose",
"jiesuan_text_lose_01",
"jiesuan_text_lose_02",
"jiesuan_text_lose_03",
"jiesuan_text_lose_04",
"jiesuan_text_lose_05",
"jiesuan_text_lose_06",
"jiesuan_text_lose_07",
"jiesuan_text_ping",
"jiesuan_text_win",
"zhandou_mz_kaishi",
"zhandou_ruchangji",
"hads_baozang",
"hads_gongfengmoling",
"mljl_molingjianglin",
"common_fuzhuml",
"common_meigeml",
"common_mz_zl",
"common_tankeml",
"common_yuanchengml",
"common_zhanshiml",
"cw_mz_bishaji",
"cw_mz_jinhuaji",
"cw_mz_ruchangji",
"juexingchenggong_mz",
"juexingshibai_mz_juexing",
"moling_zuiqiangzhanli",
"taozhuangjihuochenggong",
"taozhuangjihuochenggong_glow",
"uieff_jxcg_glow",
"xinjinneg_zi",
"yidacheng",
"zhandou_bqds_dh",
"zhandou_cszg_dh",
"zhandou_sjr_dh",
"zhandou_wejl_dh",
"tongyong_fanli_chaozhi",
"beizhan_jineng1",
"beizhan_jineng2",
"beizhan_Team1",
"beizhan_Team2",
"beizhan_Team3",
"ppjjc_jiangli2",
"ppjjc_jiangli",
"ppjjc_pipeizhong",
"ppjjc_saijixianding",
"ppjjc_zhanshenzhidun",
"ppjj_duanwei2",
"ppjj_duanwei",
"hd_zlphb",
"czfl_mz1",
"czfl_mz",
"lb_mf",
"lb_mlrx",
"lb_xsfw",
"lb_xsml",
"lb_xsqy",
"lb_xszh",
"shangcheng1_zc",
"shangcheng_cwzgd",
"shangcheng_scfb",
"shangcheng_tequan",
"shangcheng_tq",
"shangcheng_zc",
"yk_cz1",
"yk_cz",
"yk_lb1",
"yk_lb",
"yk_tq1",
"yk_tqk1",
"yk_tqk",
"yk_tq",
"yk_yk1",
"yk_yk",
"ryzl_dabohongbaoyu",
"fankui2_mz",
"fankui_mz",
"grxx_mz_chenghao2",
"grxx_mz_chenghao",
"grxx_mz_huobankongjian",
"grxx_mz_touxiang2",
"grxx_mz_touxiangkuang2",
"grxx_mz_touxiangkuang",
"grxx_mz_touxiang",
"grxx_mz_xitongshezhi",
"grxx_mz_zhanghaoshezhi",
"leitai_text_01",
"leitai_text_02",
"shezhi2_mz",
"shezhi_mz",
"xinxi2_mz",
"xinxi_mz",
"czgj_jueseshengji",
"fwmz_mz",
"hd_guaguale",
"qiandao_biaoti",
"qiandao_di14tian",
"qiandao_di7tian",
"qiandao_molingbaoxiang",
"qrqd",
"heianshichang2_mz",
"heianshichang_mz",
"huodongshangdian1_mz",
"huodongshangdian2_mz",
"jingjishangdian1_mz",
"jingjishangdian2_mz",
"jingpinshangdian1_mz",
"jingpinshangdian2_mz",
"lfxw_icon_xiyou",
"liufangxiaowu2_mz",
"liufangxiaowu_mz",
"molingshichang2_mz",
"molingshichang_mz",
"xukongshangdian2_mz",
"xukongshangdian_mz",
"yongqishichang2_mz",
"yongqishichang_mz",
"yuanzhengshangdian2_mz",
"yuanzhengshangdian_mz",
"common_icon_shengli",
"common_icon_sibai",
"mfwz_pwts",
"mfwz_pwxj",
"kuangqu_huode_caiji",
"mjts_mz_aguangdexinyang",
"mjts_mz_wangmudezhufu",
"mjts_mz_yechadezuzhou",
"mjts_yichushou",
"xkmj_biaoti",
"xkmj_shuoming",
"yz_yuanzheng_pvp",
"yz_yichuzhan",
"xslb_xianshilibao",
"hd_xslb_biaotou",
"hd_xslb_czed",
"czgj_denglu",
"czgj_mingridenglu",
"fmsl_icon_shouling",
"fmsl_icon_zhuzhan",
"xly_fmsl",
"xly_weikaiqi",
"xly_weitongguan",
"mrcz_baozangta",
"czgj_songmoling",
"czgj_youliwu",
"mjtx_zhuzhen",
"xyc_yilingqu",
"yqsl_gongxitongguan_mz",
"zjm_vip",
"beizhan_jineng_yizhuangbei_mz",
"cwwt_shengji2",
"cw_mz_xhd",
"cw_mz_zhuanhuanzhong",
"cw_suodingzhong_mz",
"cw_zuduizhong_mz",
"fwmz_mz_xianding",
"kqzd_icon_bai",
"kqzd_icon_sheng",
"qysl_mz_yizhenwang",
"vip_mz_libao",
"vip_mz_tequan",
"mrlw_meiriliwu",
"xuyuan_biaoti",
"xuyuan_Text",
"xuyuan_Text_tanke",
"xuyuan_Text_yuancheng",
"xuyuan_Text_zhanshi",
"xuyuan_Text_",
"sjdt_da_1",
"sjdt_da_2",
"sjdt_da_3",
"sjdt_da_4",
"sjdt_da_5",
"sjdt_da_6",
"sjdt_da_7",
"sjdt_da_8",
"sjdt_xiao_10",
"sjdt_xiao_11",
"sjdt_xiao_12",
"sjdt_xiao_13",
"sjdt_xiao_14",
"sjdt_xiao_15",
"sjdt_xiao_16",
"sjdt_xiao_17",
"sjdt_xiao_18",
"sjdt_xiao_19",
"sjdt_xiao_20",
"sjdt_xiao_21",
"sjdt_xiao_22",
"sjdt_xiao_23",
"sjdt_xiao_9",
"lyg_mz",

            };
        }

        public class Activity : UIAtlasSpriteObject
        {
          public static readonly string _button_xhd ="button_xhd";
          public static readonly string _button_xhd1 ="button_xhd1";
          public static readonly string _common_di_huobi1 ="common_di_huobi1";
          public static readonly string _common_di_jiesuo ="common_di_jiesuo";
          public static readonly string _common_di_shijian ="common_di_shijian";
          public static readonly string _common_di_weikaiqi ="common_di_weikaiqi";
          public static readonly string _common_icon_daojishi ="common_icon_daojishi";
          public static readonly string _common_icon_jifen ="common_icon_jifen";
          public static readonly string _common_icon_suo ="common_icon_suo";
          public static readonly string _common_jindu_kedu ="common_jindu_kedu";
          public static readonly string _cwzh_daoju_libao1 ="cwzh_daoju_libao1";
          public static readonly string _di_fanhui ="di_fanhui";
          public static readonly string _di_hdxz ="di_hdxz";
          public static readonly string _di_hdxz_glow ="di_hdxz_glow";
          public static readonly string _di_huodong ="di_huodong";
          public static readonly string _di_huodong1 ="di_huodong1";
          public static readonly string _di_shijian ="di_shijian";
          public static readonly string _di_shijian1 ="di_shijian1";
          public static readonly string _hddl_di ="hddl_di";
          public static readonly string _hddl_di1 ="hddl_di1";
          public static readonly string _hddl_mz_bqdj ="hddl_mz_bqdj";
          public static readonly string _hddl_yiduihuandi ="hddl_yiduihuandi";
          public static readonly string _hd_bg2 ="hd_bg2";
          public static readonly string _hd_bg3 ="hd_bg3";
          public static readonly string _hd_bg4 ="hd_bg4";
          public static readonly string _hd_di_banner ="hd_di_banner";
          public static readonly string _hd_di_miaoshu ="hd_di_miaoshu";
          public static readonly string _hd_gailv ="hd_gailv";
          public static readonly string _hd_icon_vip ="hd_icon_vip";
          public static readonly string _hd_icon_xian ="hd_icon_xian";
          public static readonly string _hd_zhekou ="hd_zhekou";
          public static readonly string _hd_zhuangsi ="hd_zhuangsi";
          public static readonly string _hd_zhuangsi2 ="hd_zhuangsi2";
          public static readonly string _lb_di ="lb_di";
          public static readonly string _lb_jb ="lb_jb";
          public static readonly string _ljcz_di ="ljcz_di";
          public static readonly string _mz_flzx ="mz_flzx";
          public static readonly string _mz_hdzx ="mz_hdzx";
          public static readonly string _uieffect_anniukuang_001 ="uieffect_anniukuang_001";
          public static readonly string _ui_jtrq_glow_001 ="ui_jtrq_glow_001";
          public static readonly string _xszk_cishudi ="xszk_cishudi";

        }


        public class ActivityCumuSignIn : UIAtlasSpriteObject
        {
          public static readonly string _mrqd_mz_mrqd ="mrqd_mz_mrqd";
          public static readonly string _mrqd_mz_xcy ="mrqd_mz_xcy";
          public static readonly string _qiandao_iconbg ="qiandao_iconbg";
          public static readonly string _qiandao_icon_rili ="qiandao_icon_rili";
          public static readonly string _qiandao_juesebg ="qiandao_juesebg";
          public static readonly string _qiandao_juesebg1 ="qiandao_juesebg1";
          public static readonly string _qiandao_juesebg_glow_00000 ="qiandao_juesebg_glow_00000";

        }


        public class ActivityNoviceCreditView : UIAtlasSpriteObject
        {
          public static readonly string _qrmb_di ="qrmb_di";
          public static readonly string _qrmb_di_lb ="qrmb_di_lb";
          public static readonly string _qrmb_di_xian ="qrmb_di_xian";
          public static readonly string _qrmb_icon_hyd ="qrmb_icon_hyd";
          public static readonly string _qrmb_icon_suo ="qrmb_icon_suo";
          public static readonly string _qrmb_jdt1 ="qrmb_jdt1";
          public static readonly string _qrmb_jdt2 ="qrmb_jdt2";
          public static readonly string _qrmb_jdt3 ="qrmb_jdt3";
          public static readonly string _qrmb_jdt4 ="qrmb_jdt4";
          public static readonly string _qrmb_juese_touxiang ="qrmb_juese_touxiang";
          public static readonly string _qrmb_mw ="qrmb_mw";
          public static readonly string _qrmb_mw_ZN ="qrmb_mw_ZN";
          public static readonly string _qrmb_xcy ="qrmb_xcy";

        }


        public class Activity_NA : UIAtlasSpriteObject
        {
          public static readonly string _hd_bg ="hd_bg";
          public static readonly string _hd_bg1 ="hd_bg1";
          public static readonly string _hd_biaotitiao ="hd_biaotitiao";
          public static readonly string _qrmb_button1 ="qrmb_button1";
          public static readonly string _qrmb_button2 ="qrmb_button2";
          public static readonly string _qrqd_di ="qrqd_di";
          public static readonly string _qrqd_di1 ="qrqd_di1";

        }


        public class AdBonusBannerView : UIAtlasSpriteObject
        {
          public static readonly string _kgg_button_big ="kgg_button_big";
          public static readonly string _kgg_di ="kgg_di";
          public static readonly string _kgg_gk ="kgg_gk";
          public static readonly string _kgg_guanggao ="kgg_guanggao";
          public static readonly string _kgg_hudie1 ="kgg_hudie1";
          public static readonly string _kgg_hudie2 ="kgg_hudie2";
          public static readonly string _kgg_liwudi ="kgg_liwudi";
          public static readonly string _kgg_mfhd ="kgg_mfhd";
          public static readonly string _kgg_mianfei ="kgg_mianfei";
          public static readonly string _kgg_zhuangshi ="kgg_zhuangshi";
          public static readonly string _kkg_kanguanggaodeliwu ="kkg_kanguanggaodeliwu";

        }


        public class AlienRequest : UIAtlasSpriteObject
        {
          public static readonly string _hd_mz_yzdqq ="hd_mz_yzdqq";
          public static readonly string _yzdqq_di_fazhen ="yzdqq_di_fazhen";
          public static readonly string _yzdqq_icon_gantanhao ="yzdqq_icon_gantanhao";

        }


        public class AlienRequest_NA : UIAtlasSpriteObject
        {
          public static readonly string _hd_di_yzdqq ="hd_di_yzdqq";

        }


        public class AncientCall : UIAtlasSpriteObject
        {
          public static readonly string _ezq_ygpai_001 ="ezq_ygpai_001";
          public static readonly string _jitan_frame_info ="jitan_frame_info";
          public static readonly string _jitan_icon_diyu ="jitan_icon_diyu";
          public static readonly string _jitan_icon_manhuang ="jitan_icon_manhuang";
          public static readonly string _jitan_icon_shenyuan ="jitan_icon_shenyuan";
          public static readonly string _jitan_icon_tujian ="jitan_icon_tujian";
          public static readonly string _jitan_icon_ziding ="jitan_icon_ziding";
          public static readonly string _jitan_icon_ziran ="jitan_icon_ziran";
          public static readonly string _shenmiao_icon_jitan01 ="shenmiao_icon_jitan01";
          public static readonly string _shenmiao_icon_jitan02 ="shenmiao_icon_jitan02";
          public static readonly string _shenmiao_icon_shenmiao01 ="shenmiao_icon_shenmiao01";
          public static readonly string _shenmiao_icon_shenmiao02 ="shenmiao_icon_shenmiao02";
          public static readonly string _shenmiao_yeqian_di ="shenmiao_yeqian_di";
          public static readonly string _ygzh_gailv_fg ="ygzh_gailv_fg";
          public static readonly string _ygzh_icon_zhuanhua ="ygzh_icon_zhuanhua";
          public static readonly string _ygzh_jitankapai_diyu ="ygzh_jitankapai_diyu";
          public static readonly string _ygzh_jitankapai_manhuang ="ygzh_jitankapai_manhuang";
          public static readonly string _ygzh_jitankapai_mz_diyu ="ygzh_jitankapai_mz_diyu";
          public static readonly string _ygzh_jitankapai_mz_manhuang ="ygzh_jitankapai_mz_manhuang";
          public static readonly string _ygzh_jitankapai_mz_shenyuan ="ygzh_jitankapai_mz_shenyuan";
          public static readonly string _ygzh_jitankapai_mz_ziran ="ygzh_jitankapai_mz_ziran";
          public static readonly string _ygzh_jitankapai_shenyuan ="ygzh_jitankapai_shenyuan";
          public static readonly string _ygzh_jitankapai_xuanzhong ="ygzh_jitankapai_xuanzhong";
          public static readonly string _ygzh_jitankapai_ziran ="ygzh_jitankapai_ziran";

        }


        public class AncientCall_NA : UIAtlasSpriteObject
        {
          public static readonly string _ygzh_jitan_bg ="ygzh_jitan_bg";

        }


        public class AncientTemple : UIAtlasSpriteObject
        {
          public static readonly string _shenmiao_adron_dizuo ="shenmiao_adron_dizuo";
          public static readonly string _shenmiao_btn_fuzhu ="shenmiao_btn_fuzhu";
          public static readonly string _shenmiao_btn_jiantou ="shenmiao_btn_jiantou";
          public static readonly string _shenmiao_btn_shuchu ="shenmiao_btn_shuchu";
          public static readonly string _shenmiao_btn_xuanzhong ="shenmiao_btn_xuanzhong";
          public static readonly string _shenmiao_btn_zhanshen ="shenmiao_btn_zhanshen";
          public static readonly string _shenmiao_frame_name_fuzhu ="shenmiao_frame_name_fuzhu";
          public static readonly string _shenmiao_frame_name_shuchu ="shenmiao_frame_name_shuchu";
          public static readonly string _shenmiao_frame_name_zhanshen ="shenmiao_frame_name_zhanshen";
          public static readonly string _shenmiao_frame_tishi ="shenmiao_frame_tishi";
          public static readonly string _shenmiao_frame_tishiBG ="shenmiao_frame_tishiBG";
          public static readonly string _shenmiao_jiantou ="shenmiao_jiantou";
          public static readonly string _shenmiao_timebg ="shenmiao_timebg";
          public static readonly string _shenmiao_xuanze ="shenmiao_xuanze";

        }


        public class AncientTemple_NA : UIAtlasSpriteObject
        {
          public static readonly string _shenmiao_bg ="shenmiao_bg";

        }


        public class AncientTransfer : UIAtlasSpriteObject
        {
          public static readonly string _taizi ="taizi";
          public static readonly string _ygzh_diyu ="ygzh_diyu";
          public static readonly string _ygzh_di_cwdi ="ygzh_di_cwdi";
          public static readonly string _ygzh_manhuang ="ygzh_manhuang";
          public static readonly string _ygzh_quanbu ="ygzh_quanbu";
          public static readonly string _ygzh_shaixuandi ="ygzh_shaixuandi";
          public static readonly string _ygzh_shenyuan ="ygzh_shenyuan";
          public static readonly string _ygzh_ziran ="ygzh_ziran";
          public static readonly string _zhongjing ="zhongjing";

        }


        public class AncientTransfer_NA : UIAtlasSpriteObject
        {
          public static readonly string _jitan_yuanjing ="jitan_yuanjing";

        }


        public class ApocalypseBlessingView : UIAtlasSpriteObject
        {
          public static readonly string _tqxl_button_guanbi ="tqxl_button_guanbi";
          public static readonly string _tqxl_di ="tqxl_di";
          public static readonly string _tqxl_di_dianshu ="tqxl_di_dianshu";
          public static readonly string _tqxl_di_miaoshu ="tqxl_di_miaoshu";
          public static readonly string _tqxl_di_tanchu ="tqxl_di_tanchu";
          public static readonly string _tqxl_icon_xian ="tqxl_icon_xian";
          public static readonly string _tqxl_liebiao ="tqxl_liebiao";
          public static readonly string _tqxl_liebiao_xuanzhong ="tqxl_liebiao_xuanzhong";
          public static readonly string _tqxl_liebiao_zhezhao ="tqxl_liebiao_zhezhao";
          public static readonly string _tqxl_mz1 ="tqxl_mz1";
          public static readonly string _tqxl_mz ="tqxl_mz";
          public static readonly string _tqxl_yuanhua ="tqxl_yuanhua";
          public static readonly string _tqxl_yuanhua_glow1 ="tqxl_yuanhua_glow1";
          public static readonly string _tqxl_yuanhua_glow2 ="tqxl_yuanhua_glow2";
          public static readonly string _tqxl_yuanhua_hei ="tqxl_yuanhua_hei";

        }


        public class Arena : UIAtlasSpriteObject
        {
          public static readonly string _common_bg_suo3 ="common_bg_suo3";
          public static readonly string _common_icon_suo3 ="common_icon_suo3";
          public static readonly string _common_icon_xinxi ="common_icon_xinxi";
          public static readonly string _jingjichang_bg01 ="jingjichang_bg01";
          public static readonly string _jingjichang_bg02 ="jingjichang_bg02";
          public static readonly string _jingjichang_bg03 ="jingjichang_bg03";
          public static readonly string _jingjichang_biaoqian ="jingjichang_biaoqian";
          public static readonly string _jingjichang_button_shen ="jingjichang_button_shen";
          public static readonly string _jingjichang_button_suo ="jingjichang_button_suo";
          public static readonly string _jingjichang_di_dengzhu_L1 ="jingjichang_di_dengzhu_L1";
          public static readonly string _jingjichang_di_dengzhu_L2 ="jingjichang_di_dengzhu_L2";
          public static readonly string _jingjichang_di_dengzhu_R1 ="jingjichang_di_dengzhu_R1";
          public static readonly string _jingjichang_di_dengzhu_R2 ="jingjichang_di_dengzhu_R2";
          public static readonly string _jingjichang_di_touxiangkuang ="jingjichang_di_touxiangkuang";
          public static readonly string _jingjichang_di_zhednagwu_L1 ="jingjichang_di_zhednagwu_L1";
          public static readonly string _jingjichang_di_zhednagwu_L2 ="jingjichang_di_zhednagwu_L2";
          public static readonly string _jingjichang_di_zhednagwu_R1 ="jingjichang_di_zhednagwu_R1";
          public static readonly string _jingjichang_di_zhednagwu_R2 ="jingjichang_di_zhednagwu_R2";
          public static readonly string _jingjichang_gongxihuosheng ="jingjichang_gongxihuosheng";
          public static readonly string _jingjichang_jifendi ="jingjichang_jifendi";
          public static readonly string _jingjichang_jinji ="jingjichang_jinji";
          public static readonly string _jingjichang_jinshengchenggongdi ="jingjichang_jinshengchenggongdi";
          public static readonly string _jingjichang_jinshengchenggong ="jingjichang_jinshengchenggong";
          public static readonly string _jingjichang_kuang01 ="jingjichang_kuang01";
          public static readonly string _jingjichang_kuang02 ="jingjichang_kuang02";
          public static readonly string _jingjichang_kuang03 ="jingjichang_kuang03";
          public static readonly string _jingjichang_mask ="jingjichang_mask";
          public static readonly string _jingjichang_miaoshudi ="jingjichang_miaoshudi";
          public static readonly string _jingjichang_miaoshudishibai ="jingjichang_miaoshudishibai";
          public static readonly string _jingjichang_shibaidi ="jingjichang_shibaidi";
          public static readonly string _jingjichang_shibaizidi ="jingjichang_shibaizidi";
          public static readonly string _jingjichang_title01 ="jingjichang_title01";
          public static readonly string _jingjichang_title02 ="jingjichang_title02";
          public static readonly string _jingjichang_title03 ="jingjichang_title03";
          public static readonly string _jingjichang_zhanqian_button_zh ="jingjichang_zhanqian_button_zh";
          public static readonly string _jingjichang_zhanqian_button_zh2 ="jingjichang_zhanqian_button_zh2";
          public static readonly string _jingjichang_zhanqian_button_zh3 ="jingjichang_zhanqian_button_zh3";
          public static readonly string _jingjichang_zhanqian_hongdi ="jingjichang_zhanqian_hongdi";
          public static readonly string _jingjichang_zhanqian_hongwxz ="jingjichang_zhanqian_hongwxz";
          public static readonly string _jingjichang_zhanqian_hongxz ="jingjichang_zhanqian_hongxz";
          public static readonly string _jingjichang_zhanqian_landi ="jingjichang_zhanqian_landi";
          public static readonly string _jingjichang_zhanqian_lanwxz ="jingjichang_zhanqian_lanwxz";
          public static readonly string _jingjichang_zhanqian_lanxz ="jingjichang_zhanqian_lanxz";
          public static readonly string _jingjichang_zhishengchenggong ="jingjichang_zhishengchenggong";
          public static readonly string _jjc_banner_1 ="jjc_banner_1";
          public static readonly string _jjc_banner_2 ="jjc_banner_2";
          public static readonly string _jjc_banner_3 ="jjc_banner_3";
          public static readonly string _jjc_banner_4 ="jjc_banner_4";
          public static readonly string _jjc_banner_5 ="jjc_banner_5";
          public static readonly string _jjc_banner_6 ="jjc_banner_6";
          public static readonly string _jjc_flag ="jjc_flag";
          public static readonly string _jjc_icon ="jjc_icon";
          public static readonly string _jjc_iconbg ="jjc_iconbg";
          public static readonly string _jjc_icon_1 ="jjc_icon_1";
          public static readonly string _jjc_icon_2 ="jjc_icon_2";
          public static readonly string _jjc_icon_3 ="jjc_icon_3";
          public static readonly string _jjc_icon_4 ="jjc_icon_4";
          public static readonly string _jjc_icon_5 ="jjc_icon_5";
          public static readonly string _jjc_icon_6 ="jjc_icon_6";
          public static readonly string _jjc_icon_shuaxin ="jjc_icon_shuaxin";
          public static readonly string _jjc_infobg ="jjc_infobg";
          public static readonly string _jjc_infobg02 ="jjc_infobg02";
          public static readonly string _jjc_jifenbg ="jjc_jifenbg";
          public static readonly string _jjc_label ="jjc_label";
          public static readonly string _jjc__icon_tzmb ="jjc__icon_tzmb";
          public static readonly string _uieffect_glow_007 ="uieffect_glow_007";
          public static readonly string _uieff_jjc_mask_01 ="uieff_jjc_mask_01";
          public static readonly string _uieff_jjc_mask_02 ="uieff_jjc_mask_02";

        }


        public class Arena_NA : UIAtlasSpriteObject
        {
          public static readonly string _jingjichang_di ="jingjichang_di";
          public static readonly string _jingjichang_ditu ="jingjichang_ditu";

        }


        public class ArtifactView : UIAtlasSpriteObject
        {
          public static readonly string _shengqi_chui ="shengqi_chui";
          public static readonly string _shenqi_biaotidi ="shenqi_biaotidi";
          public static readonly string _shenqi_chui_glow1 ="shenqi_chui_glow1";
          public static readonly string _shenqi_chui_glow2_00000 ="shenqi_chui_glow2_00000";
          public static readonly string _shenqi_di_xiaohaosp ="shenqi_di_xiaohaosp";
          public static readonly string _shenqi_dun ="shenqi_dun";
          public static readonly string _shenqi_dun_glow_001 ="shenqi_dun_glow_001";
          public static readonly string _shenqi_gong ="shenqi_gong";
          public static readonly string _shenqi_gong_glow_001 ="shenqi_gong_glow_001";
          public static readonly string _shenqi_icon_chui1 ="shenqi_icon_chui1";
          public static readonly string _shenqi_icon_chui2 ="shenqi_icon_chui2";
          public static readonly string _shenqi_icon_dun1 ="shenqi_icon_dun1";
          public static readonly string _shenqi_icon_dun2 ="shenqi_icon_dun2";
          public static readonly string _shenqi_icon_gong1 ="shenqi_icon_gong1";
          public static readonly string _shenqi_icon_gong2 ="shenqi_icon_gong2";
          public static readonly string _shenqi_icon_qin1 ="shenqi_icon_qin1";
          public static readonly string _shenqi_icon_qin2 ="shenqi_icon_qin2";
          public static readonly string _shenqi_icon_yuan1 ="shenqi_icon_yuan1";
          public static readonly string _shenqi_icon_yuan2 ="shenqi_icon_yuan2";
          public static readonly string _shenqi_icon_zhu1 ="shenqi_icon_zhu1";
          public static readonly string _shenqi_icon_zhu2 ="shenqi_icon_zhu2";
          public static readonly string _shenqi_jiantou ="shenqi_jiantou";
          public static readonly string _shenqi_jinengdi ="shenqi_jinengdi";
          public static readonly string _shenqi_qianghua1 ="shenqi_qianghua1";
          public static readonly string _shenqi_qianghua2 ="shenqi_qianghua2";
          public static readonly string _shenqi_qianghua_fangyu ="shenqi_qianghua_fangyu";
          public static readonly string _shenqi_qianghua_gongji ="shenqi_qianghua_gongji";
          public static readonly string _shenqi_qianghua_quan ="shenqi_qianghua_quan";
          public static readonly string _shenqi_qianghua_quan1 ="shenqi_qianghua_quan1";
          public static readonly string _shenqi_qianghua_quan2 ="shenqi_qianghua_quan2";
          public static readonly string _shenqi_qianghua_quan3 ="shenqi_qianghua_quan3";
          public static readonly string _shenqi_qianghua_shengming ="shenqi_qianghua_shengming";
          public static readonly string _shenqi_qin ="shenqi_qin";
          public static readonly string _shenqi_qin_glow_001 ="shenqi_qin_glow_001";
          public static readonly string _shenqi_qiu ="shenqi_qiu";
          public static readonly string _shenqi_qiu_001 ="shenqi_qiu_001";
          public static readonly string _shenqi_qiu_001_glow1 ="shenqi_qiu_001_glow1";
          public static readonly string _shenqi_qiu_001_glow2 ="shenqi_qiu_001_glow2";
          public static readonly string _shenqi_qiu_002 ="shenqi_qiu_002";
          public static readonly string _shenqi_qiu_002_glow ="shenqi_qiu_002_glow";
          public static readonly string _shenqi_qiu_003 ="shenqi_qiu_003";
          public static readonly string _shenqi_qiu_004 ="shenqi_qiu_004";
          public static readonly string _shenqi_qiu_005 ="shenqi_qiu_005";
          public static readonly string _shenqi_qiu_005_glow ="shenqi_qiu_005_glow";
          public static readonly string _shenqi_qiu_006 ="shenqi_qiu_006";
          public static readonly string _shenqi_qiu_006_glow ="shenqi_qiu_006_glow";
          public static readonly string _shenqi_qiu_007 ="shenqi_qiu_007";
          public static readonly string _shenqi_qiu_008 ="shenqi_qiu_008";
          public static readonly string _shenqi_qiu_008_glow ="shenqi_qiu_008_glow";
          public static readonly string _shenqi_qiu_009 ="shenqi_qiu_009";
          public static readonly string _shenqi_qiu_010 ="shenqi_qiu_010";
          public static readonly string _shenqi_qiu_010_glow ="shenqi_qiu_010_glow";
          public static readonly string _shenqi_shengxing1 ="shenqi_shengxing1";
          public static readonly string _shenqi_shengxing2 ="shenqi_shengxing2";
          public static readonly string _shenqi_suo ="shenqi_suo";
          public static readonly string _shenqi_weixuanzhongdi ="shenqi_weixuanzhongdi";
          public static readonly string _shenqi_xiaobiaoti ="shenqi_xiaobiaoti";
          public static readonly string _shenqi_xingxing ="shenqi_xingxing";
          public static readonly string _shenqi_xingxing_hui ="shenqi_xingxing_hui";
          public static readonly string _shenqi_xuanzhongdi ="shenqi_xuanzhongdi";
          public static readonly string _shenqi_zhu ="shenqi_zhu";
          public static readonly string _shenqi_zhu_glow2 ="shenqi_zhu_glow2";
          public static readonly string _shenqi_zhu_glow3 ="shenqi_zhu_glow3";
          public static readonly string _shenqi_zuobiandi ="shenqi_zuobiandi";

        }


        public class ArtifactView_NA : UIAtlasSpriteObject
        {
          public static readonly string _shenqi_bg ="shenqi_bg";

        }


        public class BattleDetailView : UIAtlasSpriteObject
        {
          public static readonly string _jiesuan_bg_head ="jiesuan_bg_head";
          public static readonly string _jiesuan_bg_head02 ="jiesuan_bg_head02";
          public static readonly string _jiesuan_bg_heidi ="jiesuan_bg_heidi";
          public static readonly string _jiesuan_bg_heidi02 ="jiesuan_bg_heidi02";
          public static readonly string _jiesuan_flag ="jiesuan_flag";
          public static readonly string _jiesuan_lose ="jiesuan_lose";
          public static readonly string _jiesuan_ping ="jiesuan_ping";
          public static readonly string _jiesuan_win ="jiesuan_win";

        }


        public class BattleDetailView_NA : UIAtlasSpriteObject
        {
          public static readonly string _jiesuan_bg_di ="jiesuan_bg_di";
          public static readonly string _jiesuan_bg_di02 ="jiesuan_bg_di02";
          public static readonly string _jiesuan_bg_title ="jiesuan_bg_title";
          public static readonly string _jiesuan_bg_title02 ="jiesuan_bg_title02";

        }


        public class BossBattle : UIAtlasSpriteObject
        {
          public static readonly string _bossz_di_mingzi ="bossz_di_mingzi";
          public static readonly string _bossz_jiangpindi ="bossz_jiangpindi";

        }


        public class BossBattle_NA : UIAtlasSpriteObject
        {
          public static readonly string _bossz_bg ="bossz_bg";

        }


        public class BossTower : UIAtlasSpriteObject
        {
          public static readonly string _pata_diguang ="pata_diguang";
          public static readonly string _pata_di_jiangpin ="pata_di_jiangpin";
          public static readonly string _pata_di_liebiao ="pata_di_liebiao";
          public static readonly string _pata_di_shijian ="pata_di_shijian";
          public static readonly string _pata_di_zhanli ="pata_di_zhanli";
          public static readonly string _pata_fazheng ="pata_fazheng";
          public static readonly string _pata_icon_diyu1 ="pata_icon_diyu1";
          public static readonly string _pata_icon_diyu2 ="pata_icon_diyu2";
          public static readonly string _pata_icon_jingying1 ="pata_icon_jingying1";
          public static readonly string _pata_icon_jingying2 ="pata_icon_jingying2";
          public static readonly string _pata_icon_putong1 ="pata_icon_putong1";
          public static readonly string _pata_icon_putong2 ="pata_icon_putong2";
          public static readonly string _pata_jiesuoxinbossg ="pata_jiesuoxinbossg";
          public static readonly string _pata_jiesuoxinboss ="pata_jiesuoxinboss";
          public static readonly string _pata_shoutong ="pata_shoutong";
          public static readonly string _pata_texiaoguang ="pata_texiaoguang";
          public static readonly string _pata_yanjing ="pata_yanjing";

        }


        public class BossTower_NA : UIAtlasSpriteObject
        {
          public static readonly string _pata_bg_3 ="pata_bg_3";
          public static readonly string _pata_di_liebiao_wxz ="pata_di_liebiao_wxz";
          public static readonly string _pata_di_liebiao_xz ="pata_di_liebiao_xz";
          public static readonly string _pata_h ="pata_h";
          public static readonly string _pata_zi ="pata_zi";

        }


        public class BoxWheelView : UIAtlasSpriteObject
        {
          public static readonly string _mh_button ="mh_button";
          public static readonly string _mh_button_guanbi ="mh_button_guanbi";
          public static readonly string _mh_chaoxiyou ="mh_chaoxiyou";
          public static readonly string _mh_di_zuobian ="mh_di_zuobian";
          public static readonly string _mh_gailv_biaotidi ="mh_gailv_biaotidi";
          public static readonly string _mh_gailv_di ="mh_gailv_di";
          public static readonly string _mh_shilianmibao ="mh_shilianmibao";
          public static readonly string _mh_xiyou ="mh_xiyou";
          public static readonly string _mh_xuanzhong ="mh_xuanzhong";
          public static readonly string _mh_zhizhen ="mh_zhizhen";
          public static readonly string _mh_zhuangpankuang ="mh_zhuangpankuang";
          public static readonly string _mh_zhuanpan ="mh_zhuanpan";
          public static readonly string _mh_zhuanpanmohu ="mh_zhuanpanmohu";
          public static readonly string _mh_zhuanpanxin ="mh_zhuanpanxin";

        }


        public class ChatMessageView : UIAtlasSpriteObject
        {
          public static readonly string _liaotian_btn_zhantie ="liaotian_btn_zhantie";
          public static readonly string _liaotian_frame_kuang ="liaotian_frame_kuang";
          public static readonly string _liaotian_frame_shuru ="liaotian_frame_shuru";
          public static readonly string _liaotian_icon_jubao ="liaotian_icon_jubao";
          public static readonly string _liaotian_icon_jubao02 ="liaotian_icon_jubao02";
          public static readonly string _lt_button_shensuodi ="lt_button_shensuodi";
          public static readonly string _lt_di_xinxiaoxi ="lt_di_xinxiaoxi";
          public static readonly string _lt_di_xitongzi ="lt_di_xitongzi";
          public static readonly string _lt_jianbian ="lt_jianbian";
          public static readonly string _lt_shijiexiaoxi1 ="lt_shijiexiaoxi1";
          public static readonly string _lt_shijiexiaoxi2 ="lt_shijiexiaoxi2";
          public static readonly string _lt_xitongxiaoxi1 ="lt_xitongxiaoxi1";
          public static readonly string _lt_xitongxiaoxi2 ="lt_xitongxiaoxi2";

        }


        public class CommentView : UIAtlasSpriteObject
        {
          public static readonly string _pinglun_button_1 ="pinglun_button_1";
          public static readonly string _pinglun_button_2 ="pinglun_button_2";
          public static readonly string _pinglun_jubao ="pinglun_jubao";
          public static readonly string _pinglun_zan_1 ="pinglun_zan_1";
          public static readonly string _pinglun_zan_2 ="pinglun_zan_2";

        }


        public class CommGetView : UIAtlasSpriteObject
        {
          public static readonly string _gongxihuode_bg ="gongxihuode_bg";
          public static readonly string _gongxihuode_fllow ="gongxihuode_fllow";
          public static readonly string _gongxihuode_light ="gongxihuode_light";
          public static readonly string _gongxihuode_mz ="gongxihuode_mz";
          public static readonly string _gongxihuode_top ="gongxihuode_top";

        }


        public class Common : UIAtlasSpriteObject
        {
          public static readonly string _blank ="blank";
          public static readonly string _common_button_guanbi ="common_button_guanbi";
          public static readonly string _common_button_jieshougou ="common_button_jieshougou";
          public static readonly string _common_di_erjibiaotou ="common_di_erjibiaotou";
          public static readonly string _common_di_erjibiaotou1 ="common_di_erjibiaotou1";
          public static readonly string _common_di_erjikuang ="common_di_erjikuang";
          public static readonly string _common_icon_fengexian2 ="common_icon_fengexian2";
          public static readonly string _common_icon_gou ="common_icon_gou";
          public static readonly string _common_icon_langou ="common_icon_langou";
          public static readonly string _common_jiazai1 ="common_jiazai1";
          public static readonly string _common_jiazai2 ="common_jiazai2";
          public static readonly string _effect_yanjing ="effect_yanjing";
          public static readonly string _jz_tips ="jz_tips";
          public static readonly string _missing ="missing";
          public static readonly string _wdrq_di_huise ="wdrq_di_huise";

        }


        public class CommonIconBuff : UIAtlasSpriteObject
        {
          public static readonly string _icon_buff_baoji ="icon_buff_baoji";
          public static readonly string _icon_buff_baoshang ="icon_buff_baoshang";
          public static readonly string _icon_buff_fangyu ="icon_buff_fangyu";
          public static readonly string _icon_buff_gongji ="icon_buff_gongji";
          public static readonly string _icon_buff_gongsu ="icon_buff_gongsu";
          public static readonly string _icon_buff_kangji ="icon_buff_kangji";
          public static readonly string _icon_buff_mingzhong ="icon_buff_mingzhong";
          public static readonly string _icon_buff_pofang ="icon_buff_pofang";
          public static readonly string _icon_buff_renxin  ="icon_buff_renxin ";
          public static readonly string _icon_buff_sanbi ="icon_buff_sanbi";
          public static readonly string _icon_buff_shanghai ="icon_buff_shanghai";
          public static readonly string _icon_buff_shengming ="icon_buff_shengming";
          public static readonly string _icon_buff_xixue ="icon_buff_xixue";
          public static readonly string _icon_buff_ziliao ="icon_buff_ziliao";

        }


        public class CompareFight : UIAtlasSpriteObject
        {
          public static readonly string _common_button_shang ="common_button_shang";
          public static readonly string _common_button_xia ="common_button_xia";
          public static readonly string _common_di_wodefangjian ="common_di_wodefangjian";
          public static readonly string _qc_bg_daojishi1 ="qc_bg_daojishi1";
          public static readonly string _qc_bg_daojishi2 ="qc_bg_daojishi2";
          public static readonly string _qc_bg_daojishi3 ="qc_bg_daojishi3";
          public static readonly string _qc_bg_daojishi4 ="qc_bg_daojishi4";
          public static readonly string _qc_bg_liebiao ="qc_bg_liebiao";
          public static readonly string _qc_bg_wenzikuang ="qc_bg_wenzikuang";
          public static readonly string _qc_bg_window ="qc_bg_window";
          public static readonly string _qc_bg_xinxi ="qc_bg_xinxi";
          public static readonly string _qc_bg_xinxi2 ="qc_bg_xinxi2";
          public static readonly string _qc_button_xiao ="qc_button_xiao";
          public static readonly string _qc_di_yizhufang ="qc_di_yizhufang";
          public static readonly string _qc_icon_jinyong ="qc_icon_jinyong";
          public static readonly string _qc_jinyong_fengexian ="qc_jinyong_fengexian";
          public static readonly string _qc_pipeizhong_cn ="qc_pipeizhong_cn";
          public static readonly string _qc_shuzi_0 ="qc_shuzi_0";
          public static readonly string _qc_shuzi_1 ="qc_shuzi_1";
          public static readonly string _qc_shuzi_2 ="qc_shuzi_2";
          public static readonly string _qc_shuzi_3 ="qc_shuzi_3";
          public static readonly string _qc_shuzi_4 ="qc_shuzi_4";
          public static readonly string _qc_shuzi_5 ="qc_shuzi_5";
          public static readonly string _qc_shuzi_6 ="qc_shuzi_6";
          public static readonly string _qc_shuzi_7 ="qc_shuzi_7";
          public static readonly string _qc_shuzi_8 ="qc_shuzi_8";
          public static readonly string _qc_shuzi_9 ="qc_shuzi_9";
          public static readonly string _qc_yaoqing_bg_haoyou ="qc_yaoqing_bg_haoyou";
          public static readonly string _qc_yaoqing_bg_shijie ="qc_yaoqing_bg_shijie";

        }


        public class ContestArenaEventView : UIAtlasSpriteObject
        {
          public static readonly string _leitai_qiyu_db_0 ="leitai_qiyu_db_0";
          public static readonly string _leitai_qiyu_rw_0 ="leitai_qiyu_rw_0";
          public static readonly string _leitai_qiyu_tp_0 ="leitai_qiyu_tp_0";
          public static readonly string _leitai_qiyu_tp_1 ="leitai_qiyu_tp_1";
          public static readonly string _leitai_qiyu_tp_2 ="leitai_qiyu_tp_2";
          public static readonly string _leitai_qiyu_wz_0 ="leitai_qiyu_wz_0";

        }


        public class ContestArenaHonorLvlUpView : UIAtlasSpriteObject
        {
          public static readonly string _leitai_hdtq_tp_0 ="leitai_hdtq_tp_0";
          public static readonly string _leitai_hdtq_tp_2 ="leitai_hdtq_tp_2";
          public static readonly string _leitai_hdtq_tp_3 ="leitai_hdtq_tp_3";
          public static readonly string _leitai_hdtq_tp_4 ="leitai_hdtq_tp_4";
          public static readonly string _leitai_hdtq_zt_0 ="leitai_hdtq_zt_0";
          public static readonly string _leitai_hdtq_zt_1 ="leitai_hdtq_zt_1";
          public static readonly string _leitai_hdtq_zt_10 ="leitai_hdtq_zt_10";
          public static readonly string _leitai_hdtq_zt_2 ="leitai_hdtq_zt_2";
          public static readonly string _leitai_hdtq_zt_3 ="leitai_hdtq_zt_3";
          public static readonly string _leitai_hdtq_zt_4 ="leitai_hdtq_zt_4";
          public static readonly string _leitai_hdtq_zt_5 ="leitai_hdtq_zt_5";
          public static readonly string _leitai_hdtq_zt_6 ="leitai_hdtq_zt_6";
          public static readonly string _leitai_hdtq_zt_7 ="leitai_hdtq_zt_7";
          public static readonly string _leitai_hdtq_zt_8 ="leitai_hdtq_zt_8";
          public static readonly string _leitai_hdtq_zt_9 ="leitai_hdtq_zt_9";
          public static readonly string _leitai_hdtq_zt_lv ="leitai_hdtq_zt_lv";

        }


        public class ContestArenaSceneLevelUp : UIAtlasSpriteObject
        {
          public static readonly string _hjjj_bg_daochangmingzi ="hjjj_bg_daochangmingzi";
          public static readonly string _hjjj_kuang ="hjjj_kuang";
          public static readonly string _hjjj_kuang2 ="hjjj_kuang2";

        }


        public class ContestArenaTenWining : UIAtlasSpriteObject
        {
          public static readonly string _leitaisai_ls_bg ="leitaisai_ls_bg";
          public static readonly string _leitaisai_ls_bg2 ="leitaisai_ls_bg2";
          public static readonly string _leitaisai_ls_bg_biaoti ="leitaisai_ls_bg_biaoti";
          public static readonly string _leitaisai_ls_bg_icon ="leitaisai_ls_bg_icon";
          public static readonly string _leitaisai_ls_juese ="leitaisai_ls_juese";
          public static readonly string _leitaisai_ls_tsxt_ls ="leitaisai_ls_tsxt_ls";
          public static readonly string _leitaisai_ls_tsxt_sls ="leitaisai_ls_tsxt_sls";
          public static readonly string _leitai_liansheng_weixuanzhong ="leitai_liansheng_weixuanzhong";
          public static readonly string _leitai_liansheng_xuanzhong ="leitai_liansheng_xuanzhong";

        }


        public class ContestArenaTitle : UIAtlasSpriteObject
        {
          public static readonly string _leitai_chenghao_01 ="leitai_chenghao_01";
          public static readonly string _leitai_chenghao_02 ="leitai_chenghao_02";
          public static readonly string _leitai_chenghao_03 ="leitai_chenghao_03";
          public static readonly string _leitai_chenghao_04 ="leitai_chenghao_04";
          public static readonly string _leitai_chenghao_05 ="leitai_chenghao_05";
          public static readonly string _leitai_chenghao_06 ="leitai_chenghao_06";
          public static readonly string _leitai_chenghao_07 ="leitai_chenghao_07";
          public static readonly string _leitai_chenghao_08 ="leitai_chenghao_08";
          public static readonly string _leitai_chenghao_09 ="leitai_chenghao_09";
          public static readonly string _leitai_chenghao_10 ="leitai_chenghao_10";

        }


        public class ContestArenaView : UIAtlasSpriteObject
        {
          public static readonly string _daochang_button_huang ="daochang_button_huang";
          public static readonly string _daochang_button_lan ="daochang_button_lan";
          public static readonly string _daochang_fang ="daochang_fang";
          public static readonly string _daochang_fang_zhunbei ="daochang_fang_zhunbei";
          public static readonly string _daochang_gong ="daochang_gong";
          public static readonly string _daochang_gong_zhunbei ="daochang_gong_zhunbei";
          public static readonly string _daochang_jindutiao ="daochang_jindutiao";
          public static readonly string _daochang_xingxing ="daochang_xingxing";
          public static readonly string _daochang_zb_bg_cj ="daochang_zb_bg_cj";
          public static readonly string _daochang_zb_bg_hong ="daochang_zb_bg_hong";
          public static readonly string _daochang_zb_bg_kuang ="daochang_zb_bg_kuang";
          public static readonly string _daochang_zb_bg_lan ="daochang_zb_bg_lan";
          public static readonly string _daochang_zb_bg_yuan ="daochang_zb_bg_yuan";
          public static readonly string _hjjj_daochang1 ="hjjj_daochang1";
          public static readonly string _hjjj_daochang2 ="hjjj_daochang2";
          public static readonly string _hjjj_daochang3 ="hjjj_daochang3";
          public static readonly string _leitais_jjcg_bt ="leitais_jjcg_bt";
          public static readonly string _leitais_tqbs_kuang ="leitais_tqbs_kuang";
          public static readonly string _leitai_adron_dizuo ="leitai_adron_dizuo";
          public static readonly string _leitai_adron_dizuo1 ="leitai_adron_dizuo1";
          public static readonly string _leitai_adron_dizuo2 ="leitai_adron_dizuo2";
          public static readonly string _leitai_beizhan ="leitai_beizhan";
          public static readonly string _leitai_bg_icon ="leitai_bg_icon";
          public static readonly string _leitai_changci ="leitai_changci";
          public static readonly string _leitai_dian ="leitai_dian";
          public static readonly string _leitai_di_flag01 ="leitai_di_flag01";
          public static readonly string _leitai_di_flag02 ="leitai_di_flag02";
          public static readonly string _leitai_di_ysjindu ="leitai_di_ysjindu";
          public static readonly string _leitai_duilie_bg ="leitai_duilie_bg";
          public static readonly string _leitai_duoluoleisi ="leitai_duoluoleisi";
          public static readonly string _leitai_flag_hong ="leitai_flag_hong";
          public static readonly string _leitai_flag_lan ="leitai_flag_lan";
          public static readonly string _leitai_frame_chenghao ="leitai_frame_chenghao";
          public static readonly string _leitai_frame_daochang ="leitai_frame_daochang";
          public static readonly string _leitai_frame_daochang_name ="leitai_frame_daochang_name";
          public static readonly string _leitai_frame_daochang_name02 ="leitai_frame_daochang_name02";
          public static readonly string _leitai_frame_duilie ="leitai_frame_duilie";
          public static readonly string _leitai_frame_gantan ="leitai_frame_gantan";
          public static readonly string _leitai_frame_gantan02 ="leitai_frame_gantan02";
          public static readonly string _leitai_frame_head ="leitai_frame_head";
          public static readonly string _leitai_frame_huoli ="leitai_frame_huoli";
          public static readonly string _leitai_frame_icon ="leitai_frame_icon";
          public static readonly string _leitai_frame_liansheng ="leitai_frame_liansheng";
          public static readonly string _leitai_frame_title ="leitai_frame_title";
          public static readonly string _leitai_huopen ="leitai_huopen";
          public static readonly string _leitai_icon ="leitai_icon";
          public static readonly string _leitai_icondi ="leitai_icondi";
          public static readonly string _leitai_icon_baoxiang ="leitai_icon_baoxiang";
          public static readonly string _leitai_icon_chengjiu ="leitai_icon_chengjiu";
          public static readonly string _leitai_icon_daochang ="leitai_icon_daochang";
          public static readonly string _leitai_icon_dianfeng ="leitai_icon_dianfeng";
          public static readonly string _leitai_icon_dianzan ="leitai_icon_dianzan";
          public static readonly string _leitai_icon_duijue ="leitai_icon_duijue";
          public static readonly string _leitai_icon_duijue2 ="leitai_icon_duijue2";
          public static readonly string _leitai_icon_gantan ="leitai_icon_gantan";
          public static readonly string _leitai_icon_gantan02 ="leitai_icon_gantan02";
          public static readonly string _leitai_icon_huoli ="leitai_icon_huoli";
          public static readonly string _leitai_icon_jia ="leitai_icon_jia";
          public static readonly string _leitai_icon_jiantou ="leitai_icon_jiantou";
          public static readonly string _leitai_icon_jinjie ="leitai_icon_jinjie";
          public static readonly string _leitai_icon_PK01 ="leitai_icon_PK01";
          public static readonly string _leitai_icon_PK02 ="leitai_icon_PK02";
          public static readonly string _leitai_icon_qiechuo ="leitai_icon_qiechuo";
          public static readonly string _leitai_icon_renwu ="leitai_icon_renwu";
          public static readonly string _leitai_icon_rongyu ="leitai_icon_rongyu";
          public static readonly string _leitai_icon_shangdian ="leitai_icon_shangdian";
          public static readonly string _leitai_icon_xuanshang ="leitai_icon_xuanshang";
          public static readonly string _leitai_icon_zhanshenbei ="leitai_icon_zhanshenbei";
          public static readonly string _leitai_icon_zhenshenbang ="leitai_icon_zhenshenbang";
          public static readonly string _leitai_icon_zudui ="leitai_icon_zudui";
          public static readonly string _leitai_lashen_daochang ="leitai_lashen_daochang";
          public static readonly string _leitai_lashen_duilie ="leitai_lashen_duilie";
          public static readonly string _leitai_liansheng_bg ="leitai_liansheng_bg";
          public static readonly string _leitai_line_duilie ="leitai_line_duilie";
          public static readonly string _leitai_paihang_zhanli ="leitai_paihang_zhanli";
          public static readonly string _leitai_text_bg ="leitai_text_bg";
          public static readonly string _leitai_text_di ="leitai_text_di";
          public static readonly string _leitai_text_leizhu ="leitai_text_leizhu";
          public static readonly string _leitai_text_liansheng ="leitai_text_liansheng";
          public static readonly string _leitai_touyin ="leitai_touyin";
          public static readonly string _leitai_wanjiazu_bg_liaotian ="leitai_wanjiazu_bg_liaotian";
          public static readonly string _leitai_wanjiazu_touxiangkuang ="leitai_wanjiazu_touxiangkuang";
          public static readonly string _leitai_wanjiazu_touxiangkuang_bg ="leitai_wanjiazu_touxiangkuang_bg";
          public static readonly string _leitai_xinxi ="leitai_xinxi";
          public static readonly string _leitai_xz_daoju ="leitai_xz_daoju";
          public static readonly string _ltszjm_xtb_tt ="ltszjm_xtb_tt";
          public static readonly string _lts_mrbx_bg_kabei ="lts_mrbx_bg_kabei";
          public static readonly string _lts_mrbx_bg_kazheng ="lts_mrbx_bg_kazheng";
          public static readonly string _lts_mrbx_bg_xinxi ="lts_mrbx_bg_xinxi";
          public static readonly string _lts_mrbx_icon_baoxiang ="lts_mrbx_icon_baoxiang";
          public static readonly string _lts_mrbx_meiribaoxiang ="lts_mrbx_meiribaoxiang";
          public static readonly string _lts_rytq_icon_xq ="lts_rytq_icon_xq";
          public static readonly string _rytq_bg_xinxi ="rytq_bg_xinxi";
          public static readonly string _zhandoujijiangkais ="zhandoujijiangkais";
          public static readonly string _zhuye_xiao_daochang1 ="zhuye_xiao_daochang1";
          public static readonly string _zhuye_xiao_daochang2 ="zhuye_xiao_daochang2";
          public static readonly string _zhuye_xiao_daochang3 ="zhuye_xiao_daochang3";
          public static readonly string _zxcg_xiayiguan2 ="zxcg_xiayiguan2";

        }


        public class ContestArenaViewBG : UIAtlasSpriteObject
        {
          public static readonly string _leitai_bg1 ="leitai_bg1";
          public static readonly string _leitai_bg3_2 ="leitai_bg3_2";
          public static readonly string _leitai_bg4_2 ="leitai_bg4_2";

        }


        public class ContestArenaView_NA : UIAtlasSpriteObject
        {
          public static readonly string _leitai_bg2_1 ="leitai_bg2_1";
          public static readonly string _leitai_bg3_1 ="leitai_bg3_1";
          public static readonly string _leitai_bg4_1 ="leitai_bg4_1";

        }


        public class ContestArenaWinning : UIAtlasSpriteObject
        {
          public static readonly string _leitai_liansheng_01 ="leitai_liansheng_01";
          public static readonly string _leitai_liansheng_02 ="leitai_liansheng_02";
          public static readonly string _leitai_liansheng_03 ="leitai_liansheng_03";
          public static readonly string _leitai_liansheng_04 ="leitai_liansheng_04";
          public static readonly string _leitai_liansheng_05 ="leitai_liansheng_05";
          public static readonly string _leitai_liansheng_06 ="leitai_liansheng_06";
          public static readonly string _leitai_liansheng_07 ="leitai_liansheng_07";
          public static readonly string _leitai_liansheng_08 ="leitai_liansheng_08";
          public static readonly string _leitai_liansheng_09 ="leitai_liansheng_09";
          public static readonly string _leitai_liansheng_10 ="leitai_liansheng_10";

        }


        public class CourageTrial : UIAtlasSpriteObject
        {
          public static readonly string _mjts_hongbg ="mjts_hongbg";
          public static readonly string _mjts_huangbg ="mjts_huangbg";
          public static readonly string _mjts_lvbg ="mjts_lvbg";
          public static readonly string _mjts_mask ="mjts_mask";
          public static readonly string _mjts_zhanlidi ="mjts_zhanlidi";
          public static readonly string _mjts_zibg ="mjts_zibg";
          public static readonly string _yqsl_button_reset ="yqsl_button_reset";
          public static readonly string _yqsl_di_nandu ="yqsl_di_nandu";
          public static readonly string _yqsl_fazhen01 ="yqsl_fazhen01";
          public static readonly string _yqsl_gongxitongguandi ="yqsl_gongxitongguandi";
          public static readonly string _yqsl_icon_fuhuo ="yqsl_icon_fuhuo";
          public static readonly string _yqsl_nanduzhezhao ="yqsl_nanduzhezhao";
          public static readonly string _yqsl_qizi ="yqsl_qizi";
          public static readonly string _yqsl_yingyin ="yqsl_yingyin";
          public static readonly string _yqsl_yun ="yqsl_yun";
          public static readonly string _yqsl_zi_glow1 ="yqsl_zi_glow1";
          public static readonly string _yqsl_zi_glow2 ="yqsl_zi_glow2";
          public static readonly string _yqsl_zi_glow3 ="yqsl_zi_glow3";

        }


        public class CourageTrial_NA : UIAtlasSpriteObject
        {
          public static readonly string _mjts_maphong ="mjts_maphong";
          public static readonly string _mjts_maphuang ="mjts_maphuang";
          public static readonly string _mjts_maplv ="mjts_maplv";
          public static readonly string _mjts_mapzi ="mjts_mapzi";
          public static readonly string _yqsl_bg_linshi ="yqsl_bg_linshi";
          public static readonly string _yqsl_di_bg ="yqsl_di_bg";

        }


        public class CrazyDuelView : UIAtlasSpriteObject
        {
          public static readonly string _common_fkdj_bg_id ="common_fkdj_bg_id";
          public static readonly string _common_fkdj_bg_jifen ="common_fkdj_bg_jifen";
          public static readonly string _common_fkdj_bg_jifen2 ="common_fkdj_bg_jifen2";
          public static readonly string _common_fkdj_bg_juesetouxiang ="common_fkdj_bg_juesetouxiang";
          public static readonly string _common_fkdj_fengexian ="common_fkdj_fengexian";
          public static readonly string _common_fkdj_icon_jifen ="common_fkdj_icon_jifen";
          public static readonly string _common_fkdj_icon_xz ="common_fkdj_icon_xz";
          public static readonly string _common_icon_duizhang ="common_icon_duizhang";
          public static readonly string _common_tkdj_bg_xinxitiao ="common_tkdj_bg_xinxitiao";
          public static readonly string _common_tkdj_kuang ="common_tkdj_kuang";
          public static readonly string _duijue_di_yizhufang ="duijue_di_yizhufang";
          public static readonly string _duijue_frame_biaoti ="duijue_frame_biaoti";
          public static readonly string _duijue_frame_info03 ="duijue_frame_info03";
          public static readonly string _duijue_icon_leitai01 ="duijue_icon_leitai01";
          public static readonly string _duijue_icon_leitai02 ="duijue_icon_leitai02";
          public static readonly string _duijue_icon_leitai03 ="duijue_icon_leitai03";
          public static readonly string _duijue_icon_leitai04 ="duijue_icon_leitai04";
          public static readonly string _duijue_icon_leitai05 ="duijue_icon_leitai05";
          public static readonly string _duijue_icon_mingxing ="duijue_icon_mingxing";
          public static readonly string _duijue_icon_suo ="duijue_icon_suo";
          public static readonly string _duijue_mengban_leitai01 ="duijue_mengban_leitai01";
          public static readonly string _duijue_mengban_leitai02 ="duijue_mengban_leitai02";
          public static readonly string _duijue_mengban_leitai03 ="duijue_mengban_leitai03";
          public static readonly string _duijue_mengban_leitai04 ="duijue_mengban_leitai04";
          public static readonly string _duijue_mengban_leitai05 ="duijue_mengban_leitai05";
          public static readonly string _duijue_tiaozhan_xuanzhong ="duijue_tiaozhan_xuanzhong";
          public static readonly string _duijue_xian ="duijue_xian";
          public static readonly string _duijue_yeqian_weixuan ="duijue_yeqian_weixuan";
          public static readonly string _duijue_yeshu_dian ="duijue_yeshu_dian";
          public static readonly string _duijue_yeshu_quan01 ="duijue_yeshu_quan01";
          public static readonly string _fkdj_icon_fangshouzhenying ="fkdj_icon_fangshouzhenying";
          public static readonly string _fkdj_icon_jingongzhenying ="fkdj_icon_jingongzhenying";
          public static readonly string _fkdj_icon_shuaxin ="fkdj_icon_shuaxin";
          public static readonly string _fkdj_icon_zhandoujilu ="fkdj_icon_zhandoujilu";
          public static readonly string _leitai_citiao_jiahao ="leitai_citiao_jiahao";
          public static readonly string _lts_fkdj_bg_wanjia ="lts_fkdj_bg_wanjia";
          public static readonly string _lts_fkdj_bg_wanjiaxuanzhong ="lts_fkdj_bg_wanjiaxuanzhong";

        }


        public class CrazyDuelView_NA : UIAtlasSpriteObject
        {
          public static readonly string _duijue_tiaozhan_bg ="duijue_tiaozhan_bg";
          public static readonly string _fkdj_bg ="fkdj_bg";

        }


        public class CreateName : UIAtlasSpriteObject
        {
          public static readonly string _zc_bg ="zc_bg";
          public static readonly string _zc_juese_nan1 ="zc_juese_nan1";
          public static readonly string _zc_juese_nv1 ="zc_juese_nv1";
          public static readonly string _zc_nan1 ="zc_nan1";
          public static readonly string _zc_nan2 ="zc_nan2";
          public static readonly string _zc_nv1 ="zc_nv1";
          public static readonly string _zc_nv2 ="zc_nv2";
          public static readonly string _zc_saizi ="zc_saizi";

        }


        public class CrossArenaCPView : UIAtlasSpriteObject
        {
          public static readonly string _common_icon_duizhangdi ="common_icon_duizhangdi";
          public static readonly string _common_liebiao_bg_xinxilan ="common_liebiao_bg_xinxilan";
          public static readonly string _common_zudui_button_bg ="common_zudui_button_bg";
          public static readonly string _common_zudui_button_jiantou ="common_zudui_button_jiantou";
          public static readonly string _common_zudui_guanbi ="common_zudui_guanbi";
          public static readonly string _common_zudui_tutton_xiaoxi ="common_zudui_tutton_xiaoxi";
          public static readonly string _qc_shuzi_maohao ="qc_shuzi_maohao";
          public static readonly string _zhudui_dibiao_1 ="zhudui_dibiao_1";
          public static readonly string _zhudui_dibiao_2 ="zhudui_dibiao_2";
          public static readonly string _zhudui_dibiao_3 ="zhudui_dibiao_3";
          public static readonly string _zhudui_kulou_1 ="zhudui_kulou_1";
          public static readonly string _zhudui_kulou_2 ="zhudui_kulou_2";
          public static readonly string _zhudui_kulou_3 ="zhudui_kulou_3";
          public static readonly string _zhudui_rongyan_1 ="zhudui_rongyan_1";
          public static readonly string _zhudui_rongyan_2 ="zhudui_rongyan_2";
          public static readonly string _zhudui_rongyan_3 ="zhudui_rongyan_3";
          public static readonly string _zhudui_rongyan_4 ="zhudui_rongyan_4";
          public static readonly string _zhudui_xinxi ="zhudui_xinxi";
          public static readonly string _zhudui_yanshi_1 ="zhudui_yanshi_1";
          public static readonly string _zhudui_yanshi_2 ="zhudui_yanshi_2";
          public static readonly string _zhudui_yunchen ="zhudui_yunchen";
          public static readonly string _zudui_bg_mingzi ="zudui_bg_mingzi";
          public static readonly string _zudui_bg_touxiang ="zudui_bg_touxiang";
          public static readonly string _zudui_btn_tiaozhan ="zudui_btn_tiaozhan";
          public static readonly string _zudui_frame_guanka ="zudui_frame_guanka";
          public static readonly string _zudui_frame_info ="zudui_frame_info";
          public static readonly string _zudui_frame_info_1 ="zudui_frame_info_1";
          public static readonly string _zudui_frame_info_2 ="zudui_frame_info_2";
          public static readonly string _zudui_frame_mengban ="zudui_frame_mengban";
          public static readonly string _zudui_frame_name ="zudui_frame_name";
          public static readonly string _zudui_frame_name02 ="zudui_frame_name02";
          public static readonly string _zudui_frame_time ="zudui_frame_time";
          public static readonly string _zudui_frame_title ="zudui_frame_title";
          public static readonly string _zudui_head_kuang ="zudui_head_kuang";
          public static readonly string _zudui_icon_baoxiang ="zudui_icon_baoxiang";
          public static readonly string _zudui_icon_buff ="zudui_icon_buff";
          public static readonly string _zudui_icon_cheng ="zudui_icon_cheng";
          public static readonly string _zudui_icon_dao01 ="zudui_icon_dao01";
          public static readonly string _zudui_icon_dao02 ="zudui_icon_dao02";
          public static readonly string _zudui_icon_hong ="zudui_icon_hong";
          public static readonly string _zudui_icon_jia ="zudui_icon_jia";
          public static readonly string _zudui_icon_jifen ="zudui_icon_jifen";
          public static readonly string _zudui_icon_lan ="zudui_icon_lan";
          public static readonly string _zudui_icon_suiji ="zudui_icon_suiji";
          public static readonly string _zudui_icon_taizi ="zudui_icon_taizi";
          public static readonly string _zudui_icon_taizi02 ="zudui_icon_taizi02";
          public static readonly string _zudui_icon_taizi2 ="zudui_icon_taizi2";
          public static readonly string _zudui_icon_taizi3 ="zudui_icon_taizi3";
          public static readonly string _zudui_icon_taizi4 ="zudui_icon_taizi4";
          public static readonly string _zudui_icon_wenhao ="zudui_icon_wenhao";
          public static readonly string _zudui_icon_zi ="zudui_icon_zi";
          public static readonly string _zudui_kuang_icon ="zudui_kuang_icon";
          public static readonly string _zudui_mengban_head ="zudui_mengban_head";
          public static readonly string _zudui_shurukuang ="zudui_shurukuang";
          public static readonly string _zudui_text ="zudui_text";
          public static readonly string _zudui_text_duankai ="zudui_text_duankai";
          public static readonly string _zudui_title ="zudui_title";

        }


        public class CrossArenaCPView_NA : UIAtlasSpriteObject
        {
          public static readonly string _zhudui_ditu ="zhudui_ditu";
          public static readonly string _zudui_bg ="zudui_bg";
          public static readonly string _zudui_dating_bg ="zudui_dating_bg";
          public static readonly string _zudui_duiwu_bg ="zudui_duiwu_bg";
          public static readonly string _zudui_duiwu_bg02 ="zudui_duiwu_bg02";

        }


        public class CrossArenaHonor : UIAtlasSpriteObject
        {
          public static readonly string _cjiu_bg ="cjiu_bg";
          public static readonly string _cjiu_bg_baoxiang1 ="cjiu_bg_baoxiang1";
          public static readonly string _cjiu_bg_baoxiang2 ="cjiu_bg_baoxiang2";
          public static readonly string _cjiu_bg_caidai ="cjiu_bg_caidai";
          public static readonly string _cjiu_bg_kapai2 ="cjiu_bg_kapai2";
          public static readonly string _cjiu_bg_leitai ="cjiu_bg_leitai";
          public static readonly string _cjiu_bg_qiecuo ="cjiu_bg_qiecuo";
          public static readonly string _cjiu_bg_shiliansheng ="cjiu_bg_shiliansheng";
          public static readonly string _cjiu_bg_xinxi ="cjiu_bg_xinxi";
          public static readonly string _cjiu_jiangbei ="cjiu_jiangbei";
          public static readonly string _cjiu_kuang ="cjiu_kuang";
          public static readonly string _cjiu_leitai ="cjiu_leitai";
          public static readonly string _cjiu_qita ="cjiu_qita";
          public static readonly string _cjiu_taizi ="cjiu_taizi";
          public static readonly string _cjiu_texiao1 ="cjiu_texiao1";
          public static readonly string _cjiu_texiao2 ="cjiu_texiao2";
          public static readonly string _cjiu_zonghe ="cjiu_zonghe";
          public static readonly string _renwu_bg_liansheng ="renwu_bg_liansheng";
          public static readonly string _renwu_icon_bg_qi ="renwu_icon_bg_qi";
          public static readonly string _renwu_icon_liansheng1 ="renwu_icon_liansheng1";
          public static readonly string _renwu_icon_liansheng2 ="renwu_icon_liansheng2";
          public static readonly string _renwu_icon_liansheng3 ="renwu_icon_liansheng3";
          public static readonly string _renwu_icon_liansheng4 ="renwu_icon_liansheng4";
          public static readonly string _renwu_icon_liansheng_01 ="renwu_icon_liansheng_01";
          public static readonly string _renwu_icon_liansheng_02 ="renwu_icon_liansheng_02";
          public static readonly string _renwu_icon_xingxing ="renwu_icon_xingxing";
          public static readonly string _renwu_icon_xingxing2 ="renwu_icon_xingxing2";

        }


        public class CrossArenaHonor_NA : UIAtlasSpriteObject
        {

        }


        public class CrossArenaTopPlayView : UIAtlasSpriteObject
        {
          public static readonly string _common_bg_guanggao ="common_bg_guanggao";
          public static readonly string _common_bg_liebiao ="common_bg_liebiao";
          public static readonly string _common_bg_liebiao2 ="common_bg_liebiao2";
          public static readonly string _common_button_dfs ="common_button_dfs";
          public static readonly string _common_button_xiao ="common_button_xiao";
          public static readonly string _common_fengexian_liebiao ="common_fengexian_liebiao";
          public static readonly string _common_icon_zhanli2 ="common_icon_zhanli2";
          public static readonly string _dfs_bg_pipei ="dfs_bg_pipei";
          public static readonly string _dfs_fengexian ="dfs_fengexian";
          public static readonly string _dfs_guanggao ="dfs_guanggao";
          public static readonly string _dfs_guanggaoyu ="dfs_guanggaoyu";
          public static readonly string _dfs_hong ="dfs_hong";
          public static readonly string _dfs_jinengdi ="dfs_jinengdi";
          public static readonly string _dfs_lan ="dfs_lan";
          public static readonly string _dfs_pic_huawen ="dfs_pic_huawen";
          public static readonly string _dfs_pipeizhong_cn ="dfs_pipeizhong_cn";
          public static readonly string _dfs_vs ="dfs_vs";
          public static readonly string _qc_zhandouzhong_cn ="qc_zhandouzhong_cn";

        }


        public class DailyFirstRecharge : UIAtlasSpriteObject
        {
          public static readonly string _mrcz_chongzhidehaoli ="mrcz_chongzhidehaoli";
          public static readonly string _mrcz_cishujindu_di ="mrcz_cishujindu_di";
          public static readonly string _mrcz_di ="mrcz_di";
          public static readonly string _mrcz_di2 ="mrcz_di2";
          public static readonly string _mrcz_di2_zhezhao ="mrcz_di2_zhezhao";
          public static readonly string _mrcz_lipinbiaoti ="mrcz_lipinbiaoti";
          public static readonly string _mrcz_lipindi ="mrcz_lipindi";
          public static readonly string _mrcz_tanbaocishudi ="mrcz_tanbaocishudi";
          public static readonly string _mrcz_yuan1 ="mrcz_yuan1";
          public static readonly string _mrcz_yuan2 ="mrcz_yuan2";

        }


        public class DailyRecharge : UIAtlasSpriteObject
        {
          public static readonly string _ttcz_baoxiang_1 ="ttcz_baoxiang_1";
          public static readonly string _ttcz_baoxiang_2 ="ttcz_baoxiang_2";
          public static readonly string _ttcz_libao ="ttcz_libao";
          public static readonly string _ttcz_ttczsjxdl ="ttcz_ttczsjxdl";

        }


        public class DailyRecharge_NA : UIAtlasSpriteObject
        {
          public static readonly string _ttcz_di ="ttcz_di";

        }


        public class Danmu : UIAtlasSpriteObject
        {
          public static readonly string _danmu_btn_01 ="danmu_btn_01";
          public static readonly string _danmu_btn_02 ="danmu_btn_02";
          public static readonly string _danmu_frame_info ="danmu_frame_info";
          public static readonly string _danmu_frame_info01 ="danmu_frame_info01";
          public static readonly string _danmu_frame_tanmu ="danmu_frame_tanmu";

        }


        public class DialogUI_1 : UIAtlasSpriteObject
        {
          public static readonly string _chulong_half ="chulong_half";
          public static readonly string _duoluoleisi ="duoluoleisi";
          public static readonly string _jingang_half ="jingang_half";
          public static readonly string _kuangbaokulou_half ="kuangbaokulou_half";
          public static readonly string _mojiehua_half ="mojiehua_half";
          public static readonly string _nantongxue ="nantongxue";
          public static readonly string _shixianggui_half ="shixianggui_half";
          public static readonly string _shuangjuren ="shuangjuren";
          public static readonly string _xianxuenvwang ="xianxuenvwang";
          public static readonly string _yangtouemo_half ="yangtouemo_half";
          public static readonly string _zhuxian_npc_waerjili ="zhuxian_npc_waerjili";
          public static readonly string _zuoyi ="zuoyi";

        }


        public class DialogUI_2 : UIAtlasSpriteObject
        {
          public static readonly string _anyingzhizhu_shadow_half ="anyingzhizhu_shadow_half";
          public static readonly string _huojingling_half ="huojingling_half";
          public static readonly string _jiekebaerduo ="jiekebaerduo";
          public static readonly string _qiyuezhe_half_4 ="qiyuezhe_half_4";
          public static readonly string _shujingzhanglao ="shujingzhanglao";
          public static readonly string _weier_half ="weier_half";
          public static readonly string _weier_jianying_half ="weier_jianying_half";
          public static readonly string _xiaoemo_half ="xiaoemo_half";
          public static readonly string _yongshengzhiyan ="yongshengzhiyan";
          public static readonly string _ziranzhizhu_half ="ziranzhizhu_half";

        }


        public class DialogUI_3 : UIAtlasSpriteObject
        {
          public static readonly string _bulaike ="bulaike";
          public static readonly string _guhuoniao_half ="guhuoniao_half";
          public static readonly string _huoyanxiemo ="huoyanxiemo";
          public static readonly string _qiaozhi ="qiaozhi";
          public static readonly string _qiyuezhe_half_1 ="qiyuezhe_half_1";
          public static readonly string _qiyuezhe_half_2 ="qiyuezhe_half_2";
          public static readonly string _qiyuezhe_half_3 ="qiyuezhe_half_3";
          public static readonly string _qiyuezhe_half_5 ="qiyuezhe_half_5";
          public static readonly string _xinshi_half ="xinshi_half";

        }


        public class DialogUI_4 : UIAtlasSpriteObject
        {
          public static readonly string _banshenmunaiyi ="banshenmunaiyi";
          public static readonly string _haimonv_half ="haimonv_half";
          public static readonly string _jialouluo_half ="jialouluo_half";
          public static readonly string _linghunshougezhe_half ="linghunshougezhe_half";
          public static readonly string _meimo_half ="meimo_half";

        }


        public class DialogUI_5 : UIAtlasSpriteObject
        {
          public static readonly string _chalilaoshi ="chalilaoshi";
          public static readonly string _chuangshizhiguang_half ="chuangshizhiguang_half";
          public static readonly string _daemo ="daemo";
          public static readonly string _emolingzhu ="emolingzhu";
          public static readonly string _kexueguairen ="kexueguairen";
          public static readonly string _najia ="najia";
          public static readonly string _wuyao_half ="wuyao_half";
          public static readonly string _yuren_half ="yuren_half";

        }


        public class DialogUI_6 : UIAtlasSpriteObject
        {
          public static readonly string _anyingzhizhu_half ="anyingzhizhu_half";
          public static readonly string _beiximosi_half ="beiximosi_half";
          public static readonly string _dayuanwang_half ="dayuanwang_half";
          public static readonly string _jiuweihu_half ="jiuweihu_half";
          public static readonly string _maoyou_half ="maoyou_half";
          public static readonly string _shujingbaobao ="shujingbaobao";
          public static readonly string _wutouqishi ="wutouqishi";
          public static readonly string _zhuxian_npc_lianyou ="zhuxian_npc_lianyou";

        }


        public class DialogUI_7 : UIAtlasSpriteObject
        {
          public static readonly string _haiyao_half ="haiyao_half";
          public static readonly string _jinwu_half ="jinwu_half";
          public static readonly string _sairen ="sairen";
          public static readonly string _xintian_half ="xintian_half";

        }


        public class DialogUI_8 : UIAtlasSpriteObject
        {
          public static readonly string _bahamute_half ="bahamute_half";
          public static readonly string _datiangou_half ="datiangou_half";
          public static readonly string _liweitan_half ="liweitan_half";
          public static readonly string _luocha_half ="luocha_half";
          public static readonly string _yecha_half ="yecha_half";

        }


        public class DialogUI_Common : UIAtlasSpriteObject
        {
          public static readonly string _paqi ="paqi";
          public static readonly string _zhujiao_National ="zhujiao_National";
          public static readonly string _zhujue_Sex_0 ="zhujue_Sex_0";
          public static readonly string _zhujue_Sex_1 ="zhujue_Sex_1";
          public static readonly string _zxcg_di_duihuabiaoti ="zxcg_di_duihuabiaoti";
          public static readonly string _zxcg_di_duihuadi ="zxcg_di_duihuadi";
          public static readonly string _zxcg_di_duihuadig ="zxcg_di_duihuadig";

        }


        public class Diyushuxing_NA : UIAtlasSpriteObject
        {
          public static readonly string _diyushuxing_bg ="diyushuxing_bg";

        }


        public class Diyuzhanshi_NA : UIAtlasSpriteObject
        {
          public static readonly string _diyuzhanshi_bg ="diyuzhanshi_bg";

        }


        public class DrawCard : UIAtlasSpriteObject
        {
          public static readonly string _30017_mask ="30017_mask";
          public static readonly string _chouka_bg ="chouka_bg";
          public static readonly string _chouka_line ="chouka_line";
          public static readonly string _chouka_taizi ="chouka_taizi";
          public static readonly string _chouka_yuanjing ="chouka_yuanjing";
          public static readonly string _diaoxiang ="diaoxiang";
          public static readonly string _dizuo2 ="dizuo2";
          public static readonly string _fuwen ="fuwen";
          public static readonly string _gaoji ="gaoji";
          public static readonly string _putong ="putong";
          public static readonly string _qianjing ="qianjing";
          public static readonly string _uieffect_001 ="uieffect_001";
          public static readonly string _ui_choukabaozhu ="ui_choukabaozhu";
          public static readonly string _ui_ck_fuwen ="ui_ck_fuwen";
          public static readonly string _ui_textures_02 ="ui_textures_02";
          public static readonly string _ygchouka_kuang1 ="ygchouka_kuang1";
          public static readonly string _ygzh_di ="ygzh_di";
          public static readonly string _ygzh_di_jingling ="ygzh_di_jingling";
          public static readonly string _ygzh_di_jingling1 ="ygzh_di_jingling1";
          public static readonly string _ygzh_icon ="ygzh_icon";
          public static readonly string _ygzh_kaishi ="ygzh_kaishi";
          public static readonly string _ygzh_line ="ygzh_line";
          public static readonly string _ygzh_qipaodi ="ygzh_qipaodi";
          public static readonly string _ygzh_qipaodi1 ="ygzh_qipaodi1";
          public static readonly string _ygzh_text ="ygzh_text";
          public static readonly string _ygzh_xuanze ="ygzh_xuanze";
          public static readonly string _ygzh_xuetiao01 ="ygzh_xuetiao01";
          public static readonly string _ygzh_xuetiao02 ="ygzh_xuetiao02";
          public static readonly string _ygzh_xuetiaocao ="ygzh_xuetiaocao";
          public static readonly string _ygzh_xuetiaocao02 ="ygzh_xuetiaocao02";
          public static readonly string _ygzh_zhaohuan_yuangu ="ygzh_zhaohuan_yuangu";
          public static readonly string _zhezhao ="zhezhao";
          public static readonly string _zhezhao2 ="zhezhao2";
          public static readonly string _zhfz_di02 ="zhfz_di02";
          public static readonly string _zhfz_di_bgk ="zhfz_di_bgk";
          public static readonly string _zhfz_di_jinengming ="zhfz_di_jinengming";
          public static readonly string _zhfz_gaojizhaohuan_mz ="zhfz_gaojizhaohuan_mz";
          public static readonly string _zhfz_putongzhaohuan_mz ="zhfz_putongzhaohuan_mz";
          public static readonly string _zhfz_zhezhao ="zhfz_zhezhao";

        }


        public class DrawCardnew : UIAtlasSpriteObject
        {
          public static readonly string _chouka_suipian_di ="chouka_suipian_di";
          public static readonly string _chouka_suipian_hong ="chouka_suipian_hong";
          public static readonly string _chouka_suipian_huang ="chouka_suipian_huang";
          public static readonly string _chouka_suipian_lan ="chouka_suipian_lan";
          public static readonly string _chouka_suipian_lv ="chouka_suipian_lv";
          public static readonly string _chouka_suipian_zi ="chouka_suipian_zi";
          public static readonly string _juese_anubisi ="juese_anubisi";
          public static readonly string _juese_anyeshaonv ="juese_anyeshaonv";
          public static readonly string _juese_anyingzhizhu ="juese_anyingzhizhu";
          public static readonly string _juese_bahamute ="juese_bahamute";
          public static readonly string _juese_banruo ="juese_banruo";
          public static readonly string _juese_banshenmunaiyi ="juese_banshenmunaiyi";
          public static readonly string _juese_baqidashe ="juese_baqidashe";
          public static readonly string _juese_beiximosi ="juese_beiximosi";
          public static readonly string _juese_bingjingling ="juese_bingjingling";
          public static readonly string _juese_bingshuangjuren ="juese_bingshuangjuren";
          public static readonly string _juese_chuangshizhiguang ="juese_chuangshizhiguang";
          public static readonly string _juese_chulong ="juese_chulong";
          public static readonly string _juese_daemo ="juese_daemo";
          public static readonly string _juese_datiangou ="juese_datiangou";
          public static readonly string _juese_dayuanwang ="juese_dayuanwang";
          public static readonly string _juese_dixuezhizhu ="juese_dixuezhizhu";
          public static readonly string _juese_dujiaoshou ="juese_dujiaoshou";
          public static readonly string _juese_emolingzhu ="juese_emolingzhu";
          public static readonly string _juese_gaoniao ="juese_gaoniao";
          public static readonly string _juese_guhuoniao ="juese_guhuoniao";
          public static readonly string _juese_gushujing ="juese_gushujing";
          public static readonly string _juese_haimonv ="juese_haimonv";
          public static readonly string _juese_haiyao ="juese_haiyao";
          public static readonly string _juese_huiguang ="juese_huiguang";
          public static readonly string _juese_huojingling ="juese_huojingling";
          public static readonly string _juese_huoyanxiemo ="juese_huoyanxiemo";
          public static readonly string _juese_jialouluo ="juese_jialouluo";
          public static readonly string _juese_jianchihu ="juese_jianchihu";
          public static readonly string _juese_jiejinlong ="juese_jiejinlong";
          public static readonly string _juese_jingang ="juese_jingang";
          public static readonly string _juese_jinwu ="juese_jinwu";
          public static readonly string _juese_jiuweihu ="juese_jiuweihu";
          public static readonly string _juese_juedichong ="juese_juedichong";
          public static readonly string _juese_jueduilingdu ="juese_jueduilingdu";
          public static readonly string _juese_kapai_100 ="juese_kapai_100";
          public static readonly string _juese_kapai_11 ="juese_kapai_11";
          public static readonly string _juese_kapai_12 ="juese_kapai_12";
          public static readonly string _juese_kapai_14 ="juese_kapai_14";
          public static readonly string _juese_kapai_15 ="juese_kapai_15";
          public static readonly string _juese_kapai_22 ="juese_kapai_22";
          public static readonly string _juese_kapai_27 ="juese_kapai_27";
          public static readonly string _juese_kapai_32 ="juese_kapai_32";
          public static readonly string _juese_kapai_33 ="juese_kapai_33";
          public static readonly string _juese_kapai_36 ="juese_kapai_36";
          public static readonly string _juese_kapai_40 ="juese_kapai_40";
          public static readonly string _juese_kapai_4003 ="juese_kapai_4003";
          public static readonly string _juese_kapai_41 ="juese_kapai_41";
          public static readonly string _juese_kapai_42 ="juese_kapai_42";
          public static readonly string _juese_kapai_49 ="juese_kapai_49";
          public static readonly string _juese_kapai_54 ="juese_kapai_54";
          public static readonly string _juese_kapai_57 ="juese_kapai_57";
          public static readonly string _juese_kapai_69 ="juese_kapai_69";
          public static readonly string _juese_kapai_77 ="juese_kapai_77";
          public static readonly string _juese_kapai_84 ="juese_kapai_84";
          public static readonly string _juese_kapai_9 ="juese_kapai_9";
          public static readonly string _juese_kapai_90 ="juese_kapai_90";
          public static readonly string _juese_kapai_99 ="juese_kapai_99";
          public static readonly string _juese_kapai_beimian ="juese_kapai_beimian";
          public static readonly string _juese_kapai_bg_cheng ="juese_kapai_bg_cheng";
          public static readonly string _juese_kapai_bg_hong ="juese_kapai_bg_hong";
          public static readonly string _juese_kapai_bg_lan ="juese_kapai_bg_lan";
          public static readonly string _juese_kapai_bg_lv ="juese_kapai_bg_lv";
          public static readonly string _juese_kapai_bg_zi ="juese_kapai_bg_zi";
          public static readonly string _juese_kapai_bk_zi_00 ="juese_kapai_bk_zi_00";
          public static readonly string _juese_kapai_huang ="juese_kapai_huang";
          public static readonly string _juese_kapai_huang_glow ="juese_kapai_huang_glow";
          public static readonly string _juese_kapai_suipian ="juese_kapai_suipian";
          public static readonly string _juese_keerboluosi ="juese_keerboluosi";
          public static readonly string _juese_kexueguairen ="juese_kexueguairen";
          public static readonly string _juese_kuangbaokulou ="juese_kuangbaokulou";
          public static readonly string _juese_langren ="juese_langren";
          public static readonly string _juese_lianyou ="juese_lianyou";
          public static readonly string _juese_linghunshougezhe ="juese_linghunshougezhe";
          public static readonly string _juese_liweitan ="juese_liweitan";
          public static readonly string _juese_luocha ="juese_luocha";
          public static readonly string _juese_luoxinfu ="juese_luoxinfu";
          public static readonly string _juese_maoyou ="juese_maoyou";
          public static readonly string _juese_meidusha ="juese_meidusha";
          public static readonly string _juese_meimo ="juese_meimo";
          public static readonly string _juese_mililong ="juese_mililong";
          public static readonly string _juese_mojiehua ="juese_mojiehua";
          public static readonly string _juese_najia ="juese_najia";
          public static readonly string _juese_nvyao ="juese_nvyao";
          public static readonly string _juese_peilidong ="juese_peilidong";
          public static readonly string _juese_pikexi ="juese_pikexi";
          public static readonly string _juese_sairen ="juese_sairen";
          public static readonly string _juese_shaluomanshe ="juese_shaluomanshe";
          public static readonly string _juese_shamoxie ="juese_shamoxie";
          public static readonly string _juese_shandingjuren ="juese_shandingjuren";
          public static readonly string _juese_shihuaxiyi ="juese_shihuaxiyi";
          public static readonly string _juese_shijiu ="juese_shijiu";
          public static readonly string _juese_shishigui ="juese_shishigui";
          public static readonly string _juese_shixianggui ="juese_shixianggui";
          public static readonly string _juese_shujing ="juese_shujing";
          public static readonly string _juese_waerjili ="juese_waerjili";
          public static readonly string _juese_weier ="juese_weier";
          public static readonly string _juese_weiweian ="juese_weiweian";
          public static readonly string _juese_wutouqishi ="juese_wutouqishi";
          public static readonly string _juese_wuyao ="juese_wuyao";
          public static readonly string _juese_xianxuenvwang ="juese_xianxuenvwang";
          public static readonly string _juese_xiaoemo ="juese_xiaoemo";
          public static readonly string _juese_xingtian ="juese_xingtian";
          public static readonly string _juese_xiwangmu ="juese_xiwangmu";
          public static readonly string _juese_xixuebianfu ="juese_xixuebianfu";
          public static readonly string _juese_xixuegui ="juese_xixuegui";
          public static readonly string _juese_yangtouemo ="juese_yangtouemo";
          public static readonly string _juese_yanmo ="juese_yanmo";
          public static readonly string _juese_yanmonv ="juese_yanmonv";
          public static readonly string _juese_yecha ="juese_yecha";
          public static readonly string _juese_yongshengzhiyan ="juese_yongshengzhiyan";
          public static readonly string _juese_yuren ="juese_yuren";
          public static readonly string _juese_zhulong ="juese_zhulong";
          public static readonly string _juese_ziranzhizhu ="juese_ziranzhizhu";
          public static readonly string _xiaojingling_half ="xiaojingling_half";

        }


        public class DrawCardnew_NA : UIAtlasSpriteObject
        {
          public static readonly string _chouka_bj1 ="chouka_bj1";
          public static readonly string _chouka_bj2_1 ="chouka_bj2_1";

        }


        public class DrawCard_NA : UIAtlasSpriteObject
        {
          public static readonly string _chouka_ditu ="chouka_ditu";

        }


        public class Emoji : UIAtlasSpriteObject
        {
          public static readonly string _emotion_001 ="emotion_001";
          public static readonly string _emotion_002 ="emotion_002";
          public static readonly string _emotion_003 ="emotion_003";
          public static readonly string _emotion_004 ="emotion_004";
          public static readonly string _emotion_005 ="emotion_005";
          public static readonly string _emotion_006 ="emotion_006";
          public static readonly string _emotion_007 ="emotion_007";
          public static readonly string _emotion_008 ="emotion_008";
          public static readonly string _emotion_009 ="emotion_009";
          public static readonly string _emotion_010 ="emotion_010";
          public static readonly string _emotion_011 ="emotion_011";
          public static readonly string _emotion_012 ="emotion_012";
          public static readonly string _emotion_013 ="emotion_013";
          public static readonly string _emotion_014 ="emotion_014";
          public static readonly string _emotion_015 ="emotion_015";
          public static readonly string _emotion_016 ="emotion_016";
          public static readonly string _emotion_017 ="emotion_017";
          public static readonly string _emotion_018 ="emotion_018";
          public static readonly string _emotion_019 ="emotion_019";
          public static readonly string _emotion_020 ="emotion_020";
          public static readonly string _emotion_021 ="emotion_021";
          public static readonly string _emotion_022 ="emotion_022";
          public static readonly string _emotion_023 ="emotion_023";
          public static readonly string _emotion_024 ="emotion_024";
          public static readonly string _emotion_025 ="emotion_025";
          public static readonly string _emotion_026 ="emotion_026";
          public static readonly string _emotion_027 ="emotion_027";
          public static readonly string _emotion_028 ="emotion_028";
          public static readonly string _emotion_029 ="emotion_029";
          public static readonly string _emotion_030 ="emotion_030";
          public static readonly string _emotion_031 ="emotion_031";
          public static readonly string _emotion_032 ="emotion_032";
          public static readonly string _emotion_033 ="emotion_033";
          public static readonly string _emotion_034 ="emotion_034";
          public static readonly string _emotion_035 ="emotion_035";
          public static readonly string _emotion_036 ="emotion_036";
          public static readonly string _emotion_037 ="emotion_037";
          public static readonly string _emotion_038 ="emotion_038";
          public static readonly string _emotion_039 ="emotion_039";
          public static readonly string _emotion_040 ="emotion_040";
          public static readonly string _emotion_041 ="emotion_041";
          public static readonly string _emotion_042 ="emotion_042";
          public static readonly string _emotion_043 ="emotion_043";
          public static readonly string _emotion_044 ="emotion_044";
          public static readonly string _emotion_045 ="emotion_045";
          public static readonly string _emotion_046 ="emotion_046";
          public static readonly string _emotion_047 ="emotion_047";
          public static readonly string _emotion_048 ="emotion_048";
          public static readonly string _emotion_049 ="emotion_049";
          public static readonly string _emotion_050 ="emotion_050";
          public static readonly string _emotion_051 ="emotion_051";
          public static readonly string _emotion_052 ="emotion_052";
          public static readonly string _emotion_053 ="emotion_053";
          public static readonly string _emotion_054 ="emotion_054";
          public static readonly string _emotion_055 ="emotion_055";
          public static readonly string _emotion_056 ="emotion_056";
          public static readonly string _emotion_057 ="emotion_057";
          public static readonly string _emotion_058 ="emotion_058";
          public static readonly string _emotion_059 ="emotion_059";
          public static readonly string _emotion_060 ="emotion_060";
          public static readonly string _emotion_061 ="emotion_061";
          public static readonly string _emotion_062 ="emotion_062";
          public static readonly string _emotion_063 ="emotion_063";
          public static readonly string _emotion_064 ="emotion_064";
          public static readonly string _emotion_065 ="emotion_065";
          public static readonly string _emotion_066 ="emotion_066";
          public static readonly string _emotion_067 ="emotion_067";
          public static readonly string _emotion_068 ="emotion_068";
          public static readonly string _emotion_069 ="emotion_069";
          public static readonly string _emotion_070 ="emotion_070";
          public static readonly string _emotion_071 ="emotion_071";
          public static readonly string _emotion_072 ="emotion_072";
          public static readonly string _emotion_073 ="emotion_073";
          public static readonly string _emotion_074 ="emotion_074";
          public static readonly string _emotion_075 ="emotion_075";
          public static readonly string _emotion_076 ="emotion_076";
          public static readonly string _emotion_077 ="emotion_077";
          public static readonly string _emotion_078 ="emotion_078";
          public static readonly string _emotion_079 ="emotion_079";
          public static readonly string _emotion_080 ="emotion_080";
          public static readonly string _emotion_081 ="emotion_081";
          public static readonly string _emotion_082 ="emotion_082";
          public static readonly string _emotion_083 ="emotion_083";
          public static readonly string _emotion_084 ="emotion_084";
          public static readonly string _emotion_085 ="emotion_085";
          public static readonly string _emotion_086 ="emotion_086";
          public static readonly string _emotion_087 ="emotion_087";
          public static readonly string _emotion_088 ="emotion_088";
          public static readonly string _emotion_089 ="emotion_089";
          public static readonly string _emotion_090 ="emotion_090";
          public static readonly string _emotion_091 ="emotion_091";
          public static readonly string _emotion_092 ="emotion_092";
          public static readonly string _emotion_093 ="emotion_093";
          public static readonly string _emotion_094 ="emotion_094";
          public static readonly string _emotion_095 ="emotion_095";
          public static readonly string _emotion_096 ="emotion_096";
          public static readonly string _emotion_097 ="emotion_097";
          public static readonly string _emotion_098 ="emotion_098";
          public static readonly string _emotion_099 ="emotion_099";
          public static readonly string _emotion_100 ="emotion_100";
          public static readonly string _emotion_101 ="emotion_101";
          public static readonly string _emotion_102 ="emotion_102";
          public static readonly string _emotion_103 ="emotion_103";
          public static readonly string _emotion_104 ="emotion_104";
          public static readonly string _emotion_105 ="emotion_105";
          public static readonly string _emotion_106 ="emotion_106";
          public static readonly string _emotion_107 ="emotion_107";
          public static readonly string _emotion_108 ="emotion_108";
          public static readonly string _emotion_109 ="emotion_109";
          public static readonly string _emotion_110 ="emotion_110";
          public static readonly string _emotion_111 ="emotion_111";
          public static readonly string _emotion_112 ="emotion_112";
          public static readonly string _emotion_113 ="emotion_113";
          public static readonly string _emotion_114 ="emotion_114";
          public static readonly string _emotion_115 ="emotion_115";
          public static readonly string _emotion_116 ="emotion_116";
          public static readonly string _emotion_117 ="emotion_117";
          public static readonly string _emotion_118 ="emotion_118";
          public static readonly string _emotion_119 ="emotion_119";
          public static readonly string _emotion_120 ="emotion_120";
          public static readonly string _emotion_121 ="emotion_121";
          public static readonly string _emotion_122 ="emotion_122";
          public static readonly string _emotion_123 ="emotion_123";

        }


        public class EndlessSpire : UIAtlasSpriteObject
        {
          public static readonly string _beijing ="beijing";
          public static readonly string _common_icon_wjcj ="common_icon_wjcj";
          public static readonly string _huo ="huo";
          public static readonly string _tsdxc_di_louceng ="tsdxc_di_louceng";
          public static readonly string _wjjt_bg_baoxiang ="wjjt_bg_baoxiang";
          public static readonly string _wjjt_bg_xinxi ="wjjt_bg_xinxi";
          public static readonly string _wjjt_jiesuog ="wjjt_jiesuog";
          public static readonly string _wjjt_jiesuo ="wjjt_jiesuo";
          public static readonly string _wjjt_jindutiao01 ="wjjt_jindutiao01";
          public static readonly string _wjjt_jindutiao02 ="wjjt_jindutiao02";
          public static readonly string _wjjt_kuankaxinxi ="wjjt_kuankaxinxi";
          public static readonly string _wjjt_qi ="wjjt_qi";
          public static readonly string _wjzt_pata_diguang ="wjzt_pata_diguang";
          public static readonly string _wjzt_pata_texiaoguang ="wjzt_pata_texiaoguang";
          public static readonly string _wujinzhita1 ="wujinzhita1";
          public static readonly string _wujinzhita2 ="wujinzhita2";
          public static readonly string _wujinzhita3 ="wujinzhita3";
          public static readonly string _wujinzhita4 ="wujinzhita4";
          public static readonly string _wujinzhitayoumen ="wujinzhitayoumen";
          public static readonly string _wujinzhitazuomen ="wujinzhitazuomen";
          public static readonly string _yjjt_jiesuodi ="yjjt_jiesuodi";

        }


        public class EndlessSpire_level2 : UIAtlasSpriteObject
        {
          public static readonly string _wjzt1_1 ="wjzt1_1";
          public static readonly string _wjzt1_2 ="wjzt1_2";
          public static readonly string _wjzt1_3 ="wjzt1_3";
          public static readonly string _wjzt1_6 ="wjzt1_6";
          public static readonly string _wjzt1_7 ="wjzt1_7";

        }


        public class EndlessSpire_level3 : UIAtlasSpriteObject
        {
          public static readonly string _wjzt2_1 ="wjzt2_1";
          public static readonly string _wjzt2_2 ="wjzt2_2";
          public static readonly string _wjzt2_3 ="wjzt2_3";
          public static readonly string _wjzt2_4 ="wjzt2_4";
          public static readonly string _wjzt2_5 ="wjzt2_5";
          public static readonly string _wjzt2_men1 ="wjzt2_men1";
          public static readonly string _wjzt2_men2 ="wjzt2_men2";

        }


        public class EndlessSpire_NA : UIAtlasSpriteObject
        {
          public static readonly string _wujinzhitabeijing2 ="wujinzhitabeijing2";

        }


        public class EnemyIntrusion : UIAtlasSpriteObject
        {
          public static readonly string _common_bossjindu ="common_bossjindu";
          public static readonly string _common_bossjinduguang ="common_bossjinduguang";
          public static readonly string _icon_baoxiang_waidi ="icon_baoxiang_waidi";
          public static readonly string _ui_textures_01 ="ui_textures_01";
          public static readonly string _wdrq_di_heise ="wdrq_di_heise";
          public static readonly string _wdrq_di_paihang ="wdrq_di_paihang";
          public static readonly string _wdrq_di_wode ="wdrq_di_wode";
          public static readonly string _wdrq_fenshen_cheng ="wdrq_fenshen_cheng";
          public static readonly string _wdrq_fenshen_hong ="wdrq_fenshen_hong";
          public static readonly string _wdrq_fenshen_lan ="wdrq_fenshen_lan";
          public static readonly string _wdrq_fenshen_lv ="wdrq_fenshen_lv";
          public static readonly string _wdrq_fenshen_zi ="wdrq_fenshen_zi";
          public static readonly string _wdrq_icon_chutou ="wdrq_icon_chutou";
          public static readonly string _wdrq_icon_jian ="wdrq_icon_jian";
          public static readonly string _wdrq_icon_jingying ="wdrq_icon_jingying";
          public static readonly string _wdrq_icon_putong ="wdrq_icon_putong";
          public static readonly string _wdrq_touxiangkuang_jingying ="wdrq_touxiangkuang_jingying";
          public static readonly string _wdrq_touxiangkuang_putong ="wdrq_touxiangkuang_putong";
          public static readonly string _wdrq_wodedi ="wdrq_wodedi";

        }


        public class EnemyIntrusion_NA : UIAtlasSpriteObject
        {
          public static readonly string _wdrq_bg ="wdrq_bg";
          public static readonly string _wdrq_bg1 ="wdrq_bg1";

        }


        public class Episode_1 : UIAtlasSpriteObject
        {
          public static readonly string _zhuxian_npc_bingying ="zhuxian_npc_bingying";
          public static readonly string _zhuxian_npc_cunzhang ="zhuxian_npc_cunzhang";
          public static readonly string _zhuxian_npc_diaochayuan ="zhuxian_npc_diaochayuan";
          public static readonly string _zhuxian_npc_fentoufa ="zhuxian_npc_fentoufa";
          public static readonly string _zhuxian_npc_hai ="zhuxian_npc_hai";
          public static readonly string _zhuxian_npc_haimonv ="zhuxian_npc_haimonv";
          public static readonly string _zhuxian_npc_huaishen ="zhuxian_npc_huaishen";
          public static readonly string _zhuxian_npc_kai ="zhuxian_npc_kai";
          public static readonly string _zhuxian_npc_keerboluosi ="zhuxian_npc_keerboluosi";
          public static readonly string _zhuxian_npc_langren ="zhuxian_npc_langren";
          public static readonly string _zhuxian_npc_meiddelien ="zhuxian_npc_meiddelien";
          public static readonly string _zhuxian_npc_meidusha ="zhuxian_npc_meidusha";
          public static readonly string _zhuxian_npc_meila ="zhuxian_npc_meila";
          public static readonly string _zhuxian_npc_meili ="zhuxian_npc_meili";

        }


        public class Episode_10 : UIAtlasSpriteObject
        {
          public static readonly string _zhulong_half ="zhulong_half";

        }


        public class Episode_2 : UIAtlasSpriteObject
        {
          public static readonly string _zhuxian_npc_muguanglingzhu ="zhuxian_npc_muguanglingzhu";
          public static readonly string _zhuxian_npc_nuoaier ="zhuxian_npc_nuoaier";
          public static readonly string _zhuxian_npc_nvtongxue ="zhuxian_npc_nvtongxue";
          public static readonly string _zhuxian_npc_nvyao ="zhuxian_npc_nvyao";
          public static readonly string _zhuxian_npc_shaluogongzhu ="zhuxian_npc_shaluogongzhu";
          public static readonly string _zhuxian_npc_shanlingjuren ="zhuxian_npc_shanlingjuren";

        }


        public class Episode_3 : UIAtlasSpriteObject
        {
          public static readonly string _zhuxian_npc_anubisi ="zhuxian_npc_anubisi";
          public static readonly string _zhuxian_npc_baqidashe ="zhuxian_npc_baqidashe";
          public static readonly string _zhuxian_npc_shihuaxiyi ="zhuxian_npc_shihuaxiyi";
          public static readonly string _zhuxian_npc_shishigui ="zhuxian_npc_shishigui";

        }


        public class Episode_4 : UIAtlasSpriteObject
        {

        }


        public class Episode_5 : UIAtlasSpriteObject
        {

        }


        public class Episode_6 : UIAtlasSpriteObject
        {

        }


        public class Episode_7 : UIAtlasSpriteObject
        {

        }


        public class Episode_8 : UIAtlasSpriteObject
        {
          public static readonly string _chaqu_juqing_fuqindexinjian ="chaqu_juqing_fuqindexinjian";

        }


        public class Episode_9 : UIAtlasSpriteObject
        {

        }


        public class Equipment : UIAtlasSpriteObject
        {
          public static readonly string _baoshi_cheng_1 ="baoshi_cheng_1";
          public static readonly string _baoshi_cheng_2 ="baoshi_cheng_2";
          public static readonly string _baoshi_cheng_3 ="baoshi_cheng_3";
          public static readonly string _baoshi_cheng_4 ="baoshi_cheng_4";
          public static readonly string _baoshi_cheng_5 ="baoshi_cheng_5";
          public static readonly string _baoshi_di_tongyong ="baoshi_di_tongyong";
          public static readonly string _baoshi_hong_1 ="baoshi_hong_1";
          public static readonly string _baoshi_hong_2 ="baoshi_hong_2";
          public static readonly string _baoshi_hong_3 ="baoshi_hong_3";
          public static readonly string _baoshi_hong_4 ="baoshi_hong_4";
          public static readonly string _baoshi_hong_5 ="baoshi_hong_5";
          public static readonly string _baoshi_lan_1 ="baoshi_lan_1";
          public static readonly string _baoshi_lan_2 ="baoshi_lan_2";
          public static readonly string _baoshi_lan_3 ="baoshi_lan_3";
          public static readonly string _baoshi_lan_4 ="baoshi_lan_4";
          public static readonly string _baoshi_lan_5 ="baoshi_lan_5";
          public static readonly string _baoshi_lv_1 ="baoshi_lv_1";
          public static readonly string _baoshi_lv_2 ="baoshi_lv_2";
          public static readonly string _baoshi_lv_3 ="baoshi_lv_3";
          public static readonly string _baoshi_lv_4 ="baoshi_lv_4";
          public static readonly string _baoshi_lv_5 ="baoshi_lv_5";
          public static readonly string _baoshi_y_cheng ="baoshi_y_cheng";
          public static readonly string _baoshi_y_hong ="baoshi_y_hong";
          public static readonly string _baoshi_y_lan ="baoshi_y_lan";
          public static readonly string _baoshi_y_lv ="baoshi_y_lv";
          public static readonly string _baoshi_y_zi ="baoshi_y_zi";
          public static readonly string _baoshi_zi_1 ="baoshi_zi_1";
          public static readonly string _baoshi_zi_2 ="baoshi_zi_2";
          public static readonly string _baoshi_zi_3 ="baoshi_zi_3";
          public static readonly string _baoshi_zi_4 ="baoshi_zi_4";
          public static readonly string _baoshi_zi_5 ="baoshi_zi_5";
          public static readonly string _common_jianqu ="common_jianqu";
          public static readonly string _cw_baoshi_yeka2 ="cw_baoshi_yeka2";
          public static readonly string _moling_tpcg_bg ="moling_tpcg_bg";
          public static readonly string _moling_tpcg_cibang ="moling_tpcg_cibang";
          public static readonly string _moling_tpcg ="moling_tpcg";
          public static readonly string _moling_tpcg_guangxiao ="moling_tpcg_guangxiao";
          public static readonly string _rune_di_bai_1 ="rune_di_bai_1";
          public static readonly string _rune_di_bai_2 ="rune_di_bai_2";
          public static readonly string _rune_di_bai_3 ="rune_di_bai_3";
          public static readonly string _rune_di_bai_4 ="rune_di_bai_4";
          public static readonly string _rune_di_cheng_1 ="rune_di_cheng_1";
          public static readonly string _rune_di_cheng_2 ="rune_di_cheng_2";
          public static readonly string _rune_di_cheng_3 ="rune_di_cheng_3";
          public static readonly string _rune_di_cheng_4 ="rune_di_cheng_4";
          public static readonly string _rune_di_hong_1 ="rune_di_hong_1";
          public static readonly string _rune_di_hong_2 ="rune_di_hong_2";
          public static readonly string _rune_di_hong_3 ="rune_di_hong_3";
          public static readonly string _rune_di_hong_4 ="rune_di_hong_4";
          public static readonly string _rune_di_lan_1 ="rune_di_lan_1";
          public static readonly string _rune_di_lan_2 ="rune_di_lan_2";
          public static readonly string _rune_di_lan_3 ="rune_di_lan_3";
          public static readonly string _rune_di_lan_4 ="rune_di_lan_4";
          public static readonly string _rune_di_lv_1 ="rune_di_lv_1";
          public static readonly string _rune_di_lv_2 ="rune_di_lv_2";
          public static readonly string _rune_di_lv_3 ="rune_di_lv_3";
          public static readonly string _rune_di_lv_4 ="rune_di_lv_4";
          public static readonly string _rune_di_zi_1 ="rune_di_zi_1";
          public static readonly string _rune_di_zi_2 ="rune_di_zi_2";
          public static readonly string _rune_di_zi_3 ="rune_di_zi_3";
          public static readonly string _rune_di_zi_4 ="rune_di_zi_4";
          public static readonly string _rune_tu_baolie ="rune_tu_baolie";
          public static readonly string _rune_tu_gongming ="rune_tu_gongming";
          public static readonly string _rune_tu_huifu ="rune_tu_huifu";
          public static readonly string _rune_tu_juxiang ="rune_tu_juxiang";
          public static readonly string _rune_tu_qianggong ="rune_tu_qianggong";
          public static readonly string _rune_tu_shouhu ="rune_tu_shouhu";
          public static readonly string _rune_tu_xuemai ="rune_tu_xuemai";
          public static readonly string _rune_tu_yingzhe ="rune_tu_yingzhe";
          public static readonly string _rune_tu_zhanchui ="rune_tu_zhanchui";
          public static readonly string _rune_tu_zhanhun ="rune_tu_zhanhun";
          public static readonly string _rune_tu_zhuanzhu ="rune_tu_zhuanzhu";
          public static readonly string _tab_xing ="tab_xing";
          public static readonly string _tab_xing_xz ="tab_xing_xz";
          public static readonly string _wuqi_bg_biaoti ="wuqi_bg_biaoti";
          public static readonly string _zhufu_chenggongdi ="zhufu_chenggongdi";
          public static readonly string _zhufu_pingji_a ="zhufu_pingji_a";
          public static readonly string _zhufu_pingji_b ="zhufu_pingji_b";
          public static readonly string _zhufu_pingji_c ="zhufu_pingji_c";
          public static readonly string _zhufu_pingji_d ="zhufu_pingji_d";
          public static readonly string _zhufu_pingji_e ="zhufu_pingji_e";
          public static readonly string _zhufu_pingji_f ="zhufu_pingji_f";
          public static readonly string _zhufu_pingji_s ="zhufu_pingji_s";

        }


        public class Equipment_NA : UIAtlasSpriteObject
        {
          public static readonly string _common_wuqi_bg ="common_wuqi_bg";

        }


        public class Farm : UIAtlasSpriteObject
        {
          public static readonly string _common_bg_wenzikuang ="common_bg_wenzikuang";
          public static readonly string _common_icon_re ="common_icon_re";
          public static readonly string _common_icon_shouchang ="common_icon_shouchang";
          public static readonly string _common_icon_shouchang2 ="common_icon_shouchang2";
          public static readonly string _common_mjkq_wenhao ="common_mjkq_wenhao";
          public static readonly string _mjkq_bg_jiantou ="mjkq_bg_jiantou";
          public static readonly string _mjkq_bg_yuan ="mjkq_bg_yuan";
          public static readonly string _mjkq_sc_dian ="mjkq_sc_dian";
          public static readonly string _mjkq_xz_daoju ="mjkq_xz_daoju";

        }


        public class FeatView : UIAtlasSpriteObject
        {
          public static readonly string _gongxun_di ="gongxun_di";
          public static readonly string _gongxun_icon_huodong1 ="gongxun_icon_huodong1";
          public static readonly string _gongxun_icon_huodong2 ="gongxun_icon_huodong2";
          public static readonly string _gongxun_icon_wujinjianta1 ="gongxun_icon_wujinjianta1";
          public static readonly string _gongxun_icon_wujinjianta2 ="gongxun_icon_wujinjianta2";
          public static readonly string _gongxun_icon_xukongmijin1 ="gongxun_icon_xukongmijin1";
          public static readonly string _gongxun_icon_xukongmijin2 ="gongxun_icon_xukongmijin2";
          public static readonly string _gongxun_jianglidi ="gongxun_jianglidi";
          public static readonly string _gongxun_jindudi ="gongxun_jindudi";
          public static readonly string _gongxun_jindudi_2 ="gongxun_jindudi_2";
          public static readonly string _gongxun_jindushu ="gongxun_jindushu";
          public static readonly string _gongxun_jindu_2 ="gongxun_jindu_2";
          public static readonly string _gongxun_xiaobiaoti ="gongxun_xiaobiaoti";

        }


        public class FestivalBossView : UIAtlasSpriteObject
        {
          public static readonly string _common_di_biaoti2 ="common_di_biaoti2";
          public static readonly string _fhj_baoxiang ="fhj_baoxiang";
          public static readonly string _fhj_bg_baoxiang ="fhj_bg_baoxiang";
          public static readonly string _fhj_bg_paihang ="fhj_bg_paihang";
          public static readonly string _fhj_bg_shangdianID ="fhj_bg_shangdianID";
          public static readonly string _fhj_biaoti ="fhj_biaoti";
          public static readonly string _fhj_caidai1 ="fhj_caidai1";
          public static readonly string _fhj_caidai2 ="fhj_caidai2";
          public static readonly string _fhj_dan_1 ="fhj_dan_1";
          public static readonly string _fhj_dan_1_an ="fhj_dan_1_an";
          public static readonly string _fhj_dan_2 ="fhj_dan_2";
          public static readonly string _fhj_dan_2_an ="fhj_dan_2_an";
          public static readonly string _fhj_dan_3 ="fhj_dan_3";
          public static readonly string _fhj_dan_3_an ="fhj_dan_3_an";
          public static readonly string _fhj_di_cishu ="fhj_di_cishu";
          public static readonly string _fhj_di_fuhuotu ="fhj_di_fuhuotu";
          public static readonly string _fhj_icon_fenxiang ="fhj_icon_fenxiang";
          public static readonly string _mrcz_di_jindutiao ="mrcz_di_jindutiao";
          public static readonly string _mwsl_icon_gou ="mwsl_icon_gou";
          public static readonly string _zxcg_di_guanqiashu ="zxcg_di_guanqiashu";

        }


        public class Fight : UIAtlasSpriteObject
        {
          public static readonly string _circle ="circle";
          public static readonly string _ring ="ring";
          public static readonly string _square ="square";
          public static readonly string _zhandou_fanwei_hongse ="zhandou_fanwei_hongse";
          public static readonly string _zhandou_fanwei_lvse ="zhandou_fanwei_lvse";
          public static readonly string _zhandou_jinengquan_nei ="zhandou_jinengquan_nei";
          public static readonly string _zhandou_jinengquan_wai ="zhandou_jinengquan_wai";
          public static readonly string _zhandou_juesequan ="zhandou_juesequan";
          public static readonly string _zhandou_shadow ="zhandou_shadow";

        }


        public class FirstPayView : UIAtlasSpriteObject
        {
          public static readonly string _sc_leichong ="sc_leichong";
          public static readonly string _sc_shouchong ="sc_shouchong";
          public static readonly string _shouchong_bg ="shouchong_bg";
          public static readonly string _shouchong_chaozhi ="shouchong_chaozhi";
          public static readonly string _shouchong_gaojishisiji ="shouchong_gaojishisiji";
          public static readonly string _shouchong_guangxiao ="shouchong_guangxiao";
          public static readonly string _shouchong_huawen ="shouchong_huawen";
          public static readonly string _shouchong_jiangli_bg ="shouchong_jiangli_bg";
          public static readonly string _shouchong_juese ="shouchong_juese";
          public static readonly string _shouchong_tab_1 ="shouchong_tab_1";
          public static readonly string _shouchong_tab_2 ="shouchong_tab_2";
          public static readonly string _shouchong_tab_bg ="shouchong_tab_bg";
          public static readonly string _shouchong_xianxue ="shouchong_xianxue";
          public static readonly string _shouchong_xinxi_bg1 ="shouchong_xinxi_bg1";
          public static readonly string _shouchong_xinxi_bg2 ="shouchong_xinxi_bg2";

        }


        public class Forge : UIAtlasSpriteObject
        {
          public static readonly string _dazao_baoshidi ="dazao_baoshidi";
          public static readonly string _dazao_mb ="dazao_mb";

        }


        public class FriendView : UIAtlasSpriteObject
        {
          public static readonly string _common_button_sousuo ="common_button_sousuo";
          public static readonly string _hylb_button_biaoqing ="hylb_button_biaoqing";
          public static readonly string _hylb_di_jinrishu ="hylb_di_jinrishu";
          public static readonly string _hylb_di_liebiaodi ="hylb_di_liebiaodi";
          public static readonly string _hylb_di_liebiaodi_xuanzhong ="hylb_di_liebiaodi_xuanzhong";
          public static readonly string _hylb_icon_huizeng ="hylb_icon_huizeng";
          public static readonly string _hylb_icon_kelingqu ="hylb_icon_kelingqu";
          public static readonly string _hylb_icon_kezengsong ="hylb_icon_kezengsong";
          public static readonly string _hylb_icon_youqingdian ="hylb_icon_youqingdian";
          public static readonly string _hy_anniudi ="hy_anniudi";
          public static readonly string _hy_icon_jiahaoyou ="hy_icon_jiahaoyou";
          public static readonly string _hy_icon_jiahaoyou2 ="hy_icon_jiahaoyou2";
          public static readonly string _hy_icon_jujue ="hy_icon_jujue";
          public static readonly string _hy_icon_jujue2 ="hy_icon_jujue2";
          public static readonly string _hy_icon_tongyi ="hy_icon_tongyi";
          public static readonly string _hy_icon_tongyi2 ="hy_icon_tongyi2";
          public static readonly string _liebiao2_mz ="liebiao2_mz";
          public static readonly string _liebiao_mz ="liebiao_mz";
          public static readonly string _shenqing2_mz ="shenqing2_mz";
          public static readonly string _shenqing_mz ="shenqing_mz";
          public static readonly string _tuijian2_mz ="tuijian2_mz";
          public static readonly string _tuijian_mz ="tuijian_mz";

        }


        public class FunctionExploreView : UIAtlasSpriteObject
        {
          public static readonly string _fengbaozhita ="fengbaozhita";
          public static readonly string _qiyuezheshilian ="qiyuezheshilian";
          public static readonly string _xukongmijing ="xukongmijing";
          public static readonly string _yuanguyiji ="yuanguyiji";
          public static readonly string _yunwu ="yunwu";

        }


        public class FunctionExploreView_NA : UIAtlasSpriteObject
        {
          public static readonly string _txbeijing ="txbeijing";

        }


        public class FunctionUnlock : UIAtlasSpriteObject
        {
          public static readonly string _czgj_di_wupin ="czgj_di_wupin";
          public static readonly string _czgj_di_wupin_xuanzhong ="czgj_di_wupin_xuanzhong";
          public static readonly string _czgj_gongnengjiesuo ="czgj_gongnengjiesuo";
          public static readonly string _czgj_jiesuo_caidai1 ="czgj_jiesuo_caidai1";
          public static readonly string _czgj_jiesuo_caidai2 ="czgj_jiesuo_caidai2";
          public static readonly string _czgj_jiesuo_di_1 ="czgj_jiesuo_di_1";
          public static readonly string _czgj_jiesuo_di_2 ="czgj_jiesuo_di_2";
          public static readonly string _czgj_jiesuo_di_3 ="czgj_jiesuo_di_3";
          public static readonly string _czgj_jiesuo_di_4 ="czgj_jiesuo_di_4";
          public static readonly string _czgj_jiesuo_hudie1 ="czgj_jiesuo_hudie1";
          public static readonly string _czgj_jiesuo_hudie2 ="czgj_jiesuo_hudie2";
          public static readonly string _czgj_jiesuo_hudie3 ="czgj_jiesuo_hudie3";
          public static readonly string _czgj_jiesuo_ren_1 ="czgj_jiesuo_ren_1";
          public static readonly string _czgj_jiesuo_sui1 ="czgj_jiesuo_sui1";
          public static readonly string _czgj_jiesuo_sui2 ="czgj_jiesuo_sui2";
          public static readonly string _czgj_jiesuo_sui3 ="czgj_jiesuo_sui3";
          public static readonly string _czgj_jiesuo_sui4 ="czgj_jiesuo_sui4";
          public static readonly string _czgj_jiesuo_sui5 ="czgj_jiesuo_sui5";

        }


        public class GloryBettingNoticeView : UIAtlasSpriteObject
        {
          public static readonly string _ryzl_faguang ="ryzl_faguang";
          public static readonly string _ryzl_jinbi_big ="ryzl_jinbi_big";
          public static readonly string _ryzl_jingcaichenggong ="ryzl_jingcaichenggong";
          public static readonly string _ryzl_jingcaishibai ="ryzl_jingcaishibai";
          public static readonly string _ryzl_pingju_light ="ryzl_pingju_light";
          public static readonly string _ryzl_pingju_top ="ryzl_pingju_top";
          public static readonly string _ryzl_shibai_bg ="ryzl_shibai_bg";
          public static readonly string _ryzl_shibai_fllow ="ryzl_shibai_fllow";
          public static readonly string _ryzl_shibai_light ="ryzl_shibai_light";
          public static readonly string _ryzl_shibai_top ="ryzl_shibai_top";

        }


        public class GloryRoadAdView : UIAtlasSpriteObject
        {
          public static readonly string _ryzl_di ="ryzl_di";
          public static readonly string _ryzl_dianfengjingji ="ryzl_dianfengjingji";
          public static readonly string _ryzl_di_2 ="ryzl_di_2";
          public static readonly string _ryzl_piao_1 ="ryzl_piao_1";
          public static readonly string _ryzl_piao_2 ="ryzl_piao_2";
          public static readonly string _ryzl_piao_3 ="ryzl_piao_3";
          public static readonly string _ryzl_piao_5 ="ryzl_piao_5";
          public static readonly string _ryzl_piao_6 ="ryzl_piao_6";
          public static readonly string _ryzl_piao_7 ="ryzl_piao_7";
          public static readonly string _ryzl_ren1 ="ryzl_ren1";
          public static readonly string _ryzl_ren2 ="ryzl_ren2";
          public static readonly string _ryzl_ren3 ="ryzl_ren3";
          public static readonly string _ryzl_rongyaozhilu ="ryzl_rongyaozhilu";
          public static readonly string _ryzl_shijiandi ="ryzl_shijiandi";

        }


        public class GloryRoadView : UIAtlasSpriteObject
        {
          public static readonly string _ryzl_button_wxuanz ="ryzl_button_wxuanz";
          public static readonly string _ryzl_button_xuanz ="ryzl_button_xuanz";
          public static readonly string _ryzl_button_zuo ="ryzl_button_zuo";
          public static readonly string _ryzl_diyi ="ryzl_diyi";
          public static readonly string _ryzl_diyim ="ryzl_diyim";
          public static readonly string _ryzl_diyiming_jiangbei ="ryzl_diyiming_jiangbei";
          public static readonly string _ryzl_icon_xinxi ="ryzl_icon_xinxi";
          public static readonly string _ryzl_icon_zhichi ="ryzl_icon_zhichi";
          public static readonly string _ryzl_jingcai_hong ="ryzl_jingcai_hong";
          public static readonly string _ryzl_jingcai_lan ="ryzl_jingcai_lan";
          public static readonly string _ryzl_jingcai_vsdi ="ryzl_jingcai_vsdi";
          public static readonly string _ryzl_jingcai_vs ="ryzl_jingcai_vs";
          public static readonly string _ryzl_jingji_zhongxin ="ryzl_jingji_zhongxin";
          public static readonly string _ryzl_mingzidi ="ryzl_mingzidi";
          public static readonly string _ryzl_rongyaobang_1 ="ryzl_rongyaobang_1";
          public static readonly string _ryzl_rongyaobang_2 ="ryzl_rongyaobang_2";
          public static readonly string _ryzl_rongyaobang_3 ="ryzl_rongyaobang_3";
          public static readonly string _ryzl_rongyaobang_4 ="ryzl_rongyaobang_4";
          public static readonly string _ryzl_rongyaobang ="ryzl_rongyaobang";
          public static readonly string _ryzl_rongyaobang_shuomingdi ="ryzl_rongyaobang_shuomingdi";
          public static readonly string _ryzl_rongyaobang_shuzi4 ="ryzl_rongyaobang_shuzi4";
          public static readonly string _ryzl_rongyaobang_shuzi5 ="ryzl_rongyaobang_shuzi5";
          public static readonly string _ryzl_rongyaobang_shuzi6 ="ryzl_rongyaobang_shuzi6";
          public static readonly string _ryzl_rongyaobang_shuzi7 ="ryzl_rongyaobang_shuzi7";
          public static readonly string _ryzl_rongyaobang_shuzi8 ="ryzl_rongyaobang_shuzi8";
          public static readonly string _ryzl_rongyaobang_zhuangtaidi ="ryzl_rongyaobang_zhuangtaidi";
          public static readonly string _ryzl_xiaotanchuang ="ryzl_xiaotanchuang";
          public static readonly string _ryzl_xuanzhongguang ="ryzl_xuanzhongguang";
          public static readonly string _ryzl_zhuangshi ="ryzl_zhuangshi";

        }


        public class GloryRoadView_NA : UIAtlasSpriteObject
        {
          public static readonly string _ryzl_bg ="ryzl_bg";
          public static readonly string _ryzl_jingji_bg ="ryzl_jingji_bg";

        }


        public class GodOfWarList : UIAtlasSpriteObject
        {
          public static readonly string _leitai_djb_di ="leitai_djb_di";
          public static readonly string _leitai_djb_di0 ="leitai_djb_di0";
          public static readonly string _leitai_lsb_tp_di ="leitai_lsb_tp_di";
          public static readonly string _leitai_lsb_wz_0 ="leitai_lsb_wz_0";
          public static readonly string _leitai_lsb_wz_1 ="leitai_lsb_wz_1";
          public static readonly string _leitai_lsb_wz_2 ="leitai_lsb_wz_2";
          public static readonly string _leitai_lsb_wz_3 ="leitai_lsb_wz_3";
          public static readonly string _leitai_lsb_wz_4 ="leitai_lsb_wz_4";
          public static readonly string _leitai_lsb_wz_5 ="leitai_lsb_wz_5";
          public static readonly string _leitai_lsb_wz_6 ="leitai_lsb_wz_6";
          public static readonly string _leitai_lsb_wz_7 ="leitai_lsb_wz_7";
          public static readonly string _leitai_lsb_wz_8 ="leitai_lsb_wz_8";
          public static readonly string _leitai_lsb_wz_9 ="leitai_lsb_wz_9";
          public static readonly string _leitai_lsb_wz_ls ="leitai_lsb_wz_ls";
          public static readonly string _zsb_bg_kouhao ="zsb_bg_kouhao";
          public static readonly string _zsb_bg_rukou ="zsb_bg_rukou";
          public static readonly string _zsb_btn1 ="zsb_btn1";
          public static readonly string _zsb_btn2 ="zsb_btn2";
          public static readonly string _zsb_btn3 ="zsb_btn3";
          public static readonly string _zsb_cj_rukou ="zsb_cj_rukou";

        }


        public class GodOfWarList_NA : UIAtlasSpriteObject
        {
          public static readonly string _zsb_bg_new ="zsb_bg_new";

        }


        public class GrowthTrack : UIAtlasSpriteObject
        {
          public static readonly string _czgj_songchouka ="czgj_songchouka";
          public static readonly string _czgj_songmoshi ="czgj_songmoshi";

        }


        public class HeadBorder : UIAtlasSpriteObject
        {
          public static readonly string _common_morentouxk ="common_morentouxk";
          public static readonly string _common_touxk_baiyin ="common_touxk_baiyin";
          public static readonly string _common_touxk_bojin ="common_touxk_bojin";
          public static readonly string _common_touxk_huangjin ="common_touxk_huangjin";
          public static readonly string _common_touxk_qingtong ="common_touxk_qingtong";
          public static readonly string _common_touxk_wangzhe ="common_touxk_wangzhe";
          public static readonly string _common_touxk_wangzhep ="common_touxk_wangzhep";
          public static readonly string _common_touxk_zuanshi ="common_touxk_zuanshi";
          public static readonly string _common_viptouxk_1 ="common_viptouxk_1";
          public static readonly string _common_viptouxk_2 ="common_viptouxk_2";
          public static readonly string _common_viptouxk_3 ="common_viptouxk_3";
          public static readonly string _common_viptouxk_4 ="common_viptouxk_4";
          public static readonly string _common_yuanzhengtx ="common_yuanzhengtx";
          public static readonly string _daochang_touxiangkuang ="daochang_touxiangkuang";
          public static readonly string _daochang_touxiangkuang2 ="daochang_touxiangkuang2";
          public static readonly string _head_1000 ="head_1000";
          public static readonly string _head_1001 ="head_1001";
          public static readonly string _head_1002 ="head_1002";
          public static readonly string _head_1003 ="head_1003";
          public static readonly string _head_1004 ="head_1004";
          public static readonly string _head_1005 ="head_1005";
          public static readonly string _head_1006 ="head_1006";
          public static readonly string _head_1007 ="head_1007";
          public static readonly string _head_1008 ="head_1008";
          public static readonly string _head_1009 ="head_1009";
          public static readonly string _head_1010 ="head_1010";
          public static readonly string _head_1011 ="head_1011";
          public static readonly string _head_1012 ="head_1012";
          public static readonly string _head_1013 ="head_1013";
          public static readonly string _head_1014 ="head_1014";
          public static readonly string _head_1015 ="head_1015";
          public static readonly string _head_1016 ="head_1016";
          public static readonly string _head_1017 ="head_1017";
          public static readonly string _head_1018 ="head_1018";
          public static readonly string _head_2000 ="head_2000";
          public static readonly string _head_20001 ="head_20001";
          public static readonly string _head_20002 ="head_20002";
          public static readonly string _head_2001 ="head_2001";
          public static readonly string _head_2002 ="head_2002";
          public static readonly string _head_2003 ="head_2003";
          public static readonly string _head_2004 ="head_2004";
          public static readonly string _head_2005 ="head_2005";
          public static readonly string _head_2006 ="head_2006";
          public static readonly string _head_2007 ="head_2007";
          public static readonly string _head_2008 ="head_2008";
          public static readonly string _head_2009 ="head_2009";
          public static readonly string _head_2010 ="head_2010";
          public static readonly string _head_2011 ="head_2011";
          public static readonly string _head_2012 ="head_2012";
          public static readonly string _head_2013 ="head_2013";
          public static readonly string _head_2014 ="head_2014";
          public static readonly string _head_2015 ="head_2015";
          public static readonly string _head_2016 ="head_2016";
          public static readonly string _head_2017 ="head_2017";
          public static readonly string _head_2018 ="head_2018";
          public static readonly string _head_2019 ="head_2019";
          public static readonly string _head_3000 ="head_3000";
          public static readonly string _head_3001 ="head_3001";
          public static readonly string _head_3002 ="head_3002";
          public static readonly string _head_3003 ="head_3003";
          public static readonly string _head_3004 ="head_3004";
          public static readonly string _head_3005 ="head_3005";
          public static readonly string _head_3006 ="head_3006";
          public static readonly string _head_3007 ="head_3007";
          public static readonly string _head_3008 ="head_3008";
          public static readonly string _head_3009 ="head_3009";
          public static readonly string _head_3010 ="head_3010";
          public static readonly string _head_3011 ="head_3011";
          public static readonly string _head_3012 ="head_3012";
          public static readonly string _head_3013 ="head_3013";
          public static readonly string _head_3014 ="head_3014";
          public static readonly string _head_3015 ="head_3015";
          public static readonly string _head_3016 ="head_3016";
          public static readonly string _head_3017 ="head_3017";
          public static readonly string _head_3018 ="head_3018";
          public static readonly string _head_3019 ="head_3019";
          public static readonly string _head_3020 ="head_3020";
          public static readonly string _head_3021 ="head_3021";
          public static readonly string _head_4000 ="head_4000";
          public static readonly string _head_4001 ="head_4001";
          public static readonly string _head_4002 ="head_4002";
          public static readonly string _head_4003 ="head_4003";
          public static readonly string _head_4004 ="head_4004";
          public static readonly string _head_4005 ="head_4005";
          public static readonly string _head_4006 ="head_4006";
          public static readonly string _head_4007 ="head_4007";
          public static readonly string _head_4008 ="head_4008";
          public static readonly string _head_4009 ="head_4009";
          public static readonly string _head_4010 ="head_4010";
          public static readonly string _head_4011 ="head_4011";
          public static readonly string _head_4012 ="head_4012";
          public static readonly string _head_4013 ="head_4013";
          public static readonly string _head_4014 ="head_4014";
          public static readonly string _head_4015 ="head_4015";
          public static readonly string _head_4016 ="head_4016";
          public static readonly string _head_4017 ="head_4017";
          public static readonly string _head_4018 ="head_4018";
          public static readonly string _head_4019 ="head_4019";
          public static readonly string _head_4020 ="head_4020";
          public static readonly string _head_4021 ="head_4021";
          public static readonly string _head_4022 ="head_4022";
          public static readonly string _head_4023 ="head_4023";
          public static readonly string _head_4024 ="head_4024";
          public static readonly string _head_4025 ="head_4025";
          public static readonly string _head_4026 ="head_4026";
          public static readonly string _head_4027 ="head_4027";
          public static readonly string _head_4028 ="head_4028";
          public static readonly string _head_4029 ="head_4029";
          public static readonly string _head_4030 ="head_4030";
          public static readonly string _head_4031 ="head_4031";
          public static readonly string _head_4032 ="head_4032";
          public static readonly string _head_4033 ="head_4033";
          public static readonly string _head_4034 ="head_4034";
          public static readonly string _head_4035 ="head_4035";
          public static readonly string _head_4036 ="head_4036";
          public static readonly string _head_4037 ="head_4037";
          public static readonly string _head_4038 ="head_4038";
          public static readonly string _head_4039 ="head_4039";
          public static readonly string _head_4040 ="head_4040";
          public static readonly string _head_4041 ="head_4041";
          public static readonly string _head_4042 ="head_4042";
          public static readonly string _head_5001 ="head_5001";
          public static readonly string _juexing_head_anying ="juexing_head_anying";
          public static readonly string _juexing_head_baqidashe ="juexing_head_baqidashe";
          public static readonly string _juexing_head_beixi ="juexing_head_beixi";
          public static readonly string _juexing_head_chuangshi ="juexing_head_chuangshi";
          public static readonly string _juexing_head_dayuanwang ="juexing_head_dayuanwang";
          public static readonly string _juexing_head_jingang ="juexing_head_jingang";
          public static readonly string _juexing_head_jiuwei ="juexing_head_jiuwei";
          public static readonly string _juexing_head_jueduilingdu ="juexing_head_jueduilingdu";
          public static readonly string _juexing_head_linghun ="juexing_head_linghun";
          public static readonly string _juexing_head_meidusha ="juexing_head_meidusha";
          public static readonly string _juexing_head_mojiehua ="juexing_head_mojiehua";
          public static readonly string _juexing_head_munaiyi ="juexing_head_munaiyi";
          public static readonly string _juexing_head_sairen ="juexing_head_sairen";
          public static readonly string _juexing_head_shuangjuren ="juexing_head_shuangjuren";
          public static readonly string _juexing_head_waerjili ="juexing_head_waerjili";
          public static readonly string _juexing_head_weier ="juexing_head_weier";
          public static readonly string _juexing_head_weiweian ="juexing_head_weiweian";
          public static readonly string _juexing_head_wutou ="juexing_head_wutou";
          public static readonly string _juexing_head_xingtian ="juexing_head_xingtian";
          public static readonly string _juexing_head_xiwangmu ="juexing_head_xiwangmu";
          public static readonly string _juexing_head_xixue ="juexing_head_xixue";
          public static readonly string _juexing_head_yongsheng ="juexing_head_yongsheng";
          public static readonly string _juexing_head_zhulong ="juexing_head_zhulong";
          public static readonly string _juexing_head_ziranzhizhu ="juexing_head_ziranzhizhu";
          public static readonly string _zjm_touxiangkuang_di ="zjm_touxiangkuang_di";

        }


        public class HonorWallView : UIAtlasSpriteObject
        {
          public static readonly string _ryq_changshi_1 ="ryq_changshi_1";
          public static readonly string _ryq_changshi_2 ="ryq_changshi_2";
          public static readonly string _ryq_kuafu_1 ="ryq_kuafu_1";
          public static readonly string _ryq_kuafu_2 ="ryq_kuafu_2";
          public static readonly string _ryq_paihang_1 ="ryq_paihang_1";
          public static readonly string _ryq_paihang_2 ="ryq_paihang_2";
          public static readonly string _ryq_paihang_3 ="ryq_paihang_3";
          public static readonly string _ryq_paihang_4 ="ryq_paihang_4";
          public static readonly string _ryq_paihang_5 ="ryq_paihang_5";
          public static readonly string _ryq_paihang_6 ="ryq_paihang_6";
          public static readonly string _ryq_paihang_diyi ="ryq_paihang_diyi";
          public static readonly string _ryq_saiji_1 ="ryq_saiji_1";
          public static readonly string _ryq_saiji_2 ="ryq_saiji_2";
          public static readonly string _ryq_yuweiyidai ="ryq_yuweiyidai";

        }


        public class InsufficientLevelView : UIAtlasSpriteObject
        {
          public static readonly string _djbZ_bg ="djbZ_bg";
          public static readonly string _djbZ_bg_icon ="djbZ_bg_icon";
          public static readonly string _djbZ_icon_daoju ="djbZ_icon_daoju";
          public static readonly string _icon_guaji1 ="icon_guaji1";
          public static readonly string _icon_guaji2 ="icon_guaji2";

        }


        public class InsufficientView : UIAtlasSpriteObject
        {
          public static readonly string _hqtj_beibao ="hqtj_beibao";
          public static readonly string _hqtj_bossta ="hqtj_bossta";
          public static readonly string _hqtj_chengzhangjijin ="hqtj_chengzhangjijin";
          public static readonly string _hqtj_chongzhi ="hqtj_chongzhi";
          public static readonly string _hqtj_chouka ="hqtj_chouka";
          public static readonly string _hqtj_fuwen ="hqtj_fuwen";
          public static readonly string _hqtj_haoyou ="hqtj_haoyou";
          public static readonly string _hqtj_jinbiduihuan ="hqtj_jinbiduihuan";
          public static readonly string _hqtj_jingjichang ="hqtj_jingjichang";
          public static readonly string _hqtj_juexing ="hqtj_juexing";
          public static readonly string _hqtj_kuangqu ="hqtj_kuangqu";
          public static readonly string _hqtj_libao ="hqtj_libao";
          public static readonly string _hqtj_meirirenwu ="hqtj_meirirenwu";
          public static readonly string _hqtj_mijing ="hqtj_mijing";
          public static readonly string _hqtj_miwusenlin ="hqtj_miwusenlin";
          public static readonly string _hqtj_qiandao ="hqtj_qiandao";
          public static readonly string _hqtj_qirimubiao ="hqtj_qirimubiao";
          public static readonly string _hqtj_qiyue ="hqtj_qiyue";
          public static readonly string _hqtj_shangdian ="hqtj_shangdian";
          public static readonly string _hqtj_suipian ="hqtj_suipian";
          public static readonly string _hqtj_vip ="hqtj_vip";
          public static readonly string _hqtj_waidiruqin ="hqtj_waidiruqin";
          public static readonly string _hqtj_wujinjianta ="hqtj_wujinjianta";
          public static readonly string _hqtj_xuanshangdating ="hqtj_xuanshangdating";
          public static readonly string _hqtj_yongqishilian ="hqtj_yongqishilian";
          public static readonly string _hqtj_yuanguzhaohuan ="hqtj_yuanguzhaohuan";
          public static readonly string _hqtj_zhuxian ="hqtj_zhuxian";
          public static readonly string _hqtj_ziyuanfuben ="hqtj_ziyuanfuben";

        }


        public class IntroEffectView : UIAtlasSpriteObject
        {
          public static readonly string _xsyd_gongxihuode ="xsyd_gongxihuode";
          public static readonly string _xsyd_gongxihuode_guang ="xsyd_gongxihuode_guang";
          public static readonly string _xsyd_guang ="xsyd_guang";
          public static readonly string _xsyd_guang_xiaguang ="xsyd_guang_xiaguang";
          public static readonly string _yindao_chuizi_1 ="yindao_chuizi_1";
          public static readonly string _yindao_chuizi_2 ="yindao_chuizi_2";
          public static readonly string _yindao_chuizi_3 ="yindao_chuizi_3";
          public static readonly string _yindao_chuizi_4 ="yindao_chuizi_4";
          public static readonly string _yindao_chuizi_5 ="yindao_chuizi_5";
          public static readonly string _yindao_chuizi_6 ="yindao_chuizi_6";
          public static readonly string _yindao_chuizi_7 ="yindao_chuizi_7";
          public static readonly string _yindao_chuizi_8 ="yindao_chuizi_8";

        }


        public class Item : UIAtlasSpriteObject
        {
          public static readonly string _amber ="amber";
          public static readonly string _amethyst ="amethyst";
          public static readonly string _Beryl ="Beryl";
          public static readonly string _bx_juexing_cj ="bx_juexing_cj";
          public static readonly string _bx_juexing_gj ="bx_juexing_gj";
          public static readonly string _bx_juexing_zj ="bx_juexing_zj";
          public static readonly string _bx_shenqi_fzzy ="bx_shenqi_fzzy";
          public static readonly string _bx_shenqi_jlzg ="bx_shenqi_jlzg";
          public static readonly string _bx_shenqi_myzq ="bx_shenqi_myzq";
          public static readonly string _bx_shenqi_tszc ="bx_shenqi_tszc";
          public static readonly string _bx_shenqi_zrzz ="bx_shenqi_zrzz";
          public static readonly string _bx_shenqi_zszd ="bx_shenqi_zszd";
          public static readonly string _bx_shuiji_chengbs ="bx_shuiji_chengbs";
          public static readonly string _bx_shuiji_diyu ="bx_shuiji_diyu";
          public static readonly string _bx_shuiji_hongbs ="bx_shuiji_hongbs";
          public static readonly string _bx_shuiji_lanbs ="bx_shuiji_lanbs";
          public static readonly string _bx_shuiji_lvbs ="bx_shuiji_lvbs";
          public static readonly string _bx_shuiji_manhuang ="bx_shuiji_manhuang";
          public static readonly string _bx_shuiji_shenyuan ="bx_shuiji_shenyuan";
          public static readonly string _bx_shuiji_zibs ="bx_shuiji_zibs";
          public static readonly string _bx_shuiji_ziran ="bx_shuiji_ziran";
          public static readonly string _chongzhika1280 ="chongzhika1280";
          public static readonly string _chongzhika300 ="chongzhika300";
          public static readonly string _chongzhika3280 ="chongzhika3280";
          public static readonly string _chongzhika60 ="chongzhika60";
          public static readonly string _chongzhika6480 ="chongzhika6480";
          public static readonly string _chongzhika680 ="chongzhika680";
          public static readonly string _common_baoxian_jinbi ="common_baoxian_jinbi";
          public static readonly string _common_baoxian_shengmingshi ="common_baoxian_shengmingshi";
          public static readonly string _common_di_kapai_bai ="common_di_kapai_bai";
          public static readonly string _common_di_kapai_cheng ="common_di_kapai_cheng";
          public static readonly string _common_di_kapai_hong ="common_di_kapai_hong";
          public static readonly string _common_di_kapai_lan ="common_di_kapai_lan";
          public static readonly string _common_di_kapai_lv ="common_di_kapai_lv";
          public static readonly string _common_di_kapai_zi ="common_di_kapai_zi";
          public static readonly string _common_huobi_zuanshi ="common_huobi_zuanshi";
          public static readonly string _common_icon_chutou_jin ="common_icon_chutou_jin";
          public static readonly string _common_icon_chutou_tong ="common_icon_chutou_tong";
          public static readonly string _common_icon_chutou_yin ="common_icon_chutou_yin";
          public static readonly string _common_icon_exp ="common_icon_exp";
          public static readonly string _common_icon_gx ="common_icon_gx";
          public static readonly string _common_icon_suipian ="common_icon_suipian";
          public static readonly string _common_icon_touzi1 ="common_icon_touzi1";
          public static readonly string _common_icon_touzi2 ="common_icon_touzi2";
          public static readonly string _common_icon_wjgx ="common_icon_wjgx";
          public static readonly string _common_icon_xkgx ="common_icon_xkgx";
          public static readonly string _common_qiyuezhishi ="common_qiyuezhishi";
          public static readonly string _dhk_bfml ="dhk_bfml";
          public static readonly string _dhk_hhbfml ="dhk_hhbfml";
          public static readonly string _dhk_hhqgml ="dhk_hhqgml";
          public static readonly string _dhk_hhtkml ="dhk_hhtkml";
          public static readonly string _dhk_hhzlml ="dhk_hhzlml";
          public static readonly string _dhk_qgml ="dhk_qgml";
          public static readonly string _dhk_tkml ="dhk_tkml";
          public static readonly string _dhk_zyml ="dhk_zyml";
          public static readonly string _head_tongyongbai ="head_tongyongbai";
          public static readonly string _head_tongyongcheng ="head_tongyongcheng";
          public static readonly string _head_tongyonghong ="head_tongyonghong";
          public static readonly string _head_tongyonglan ="head_tongyonglan";
          public static readonly string _head_tongyonglv ="head_tongyonglv";
          public static readonly string _head_tongyongshanggu ="head_tongyongshanggu";
          public static readonly string _head_tongyongzi ="head_tongyongzi";
          public static readonly string _icon_amc ="icon_amc";
          public static readonly string _icon_baoxiang1 ="icon_baoxiang1";
          public static readonly string _icon_baoxiang1_k ="icon_baoxiang1_k";
          public static readonly string _icon_baoxiang2 ="icon_baoxiang2";
          public static readonly string _icon_baoxiang2_k ="icon_baoxiang2_k";
          public static readonly string _icon_baoxiang3 ="icon_baoxiang3";
          public static readonly string _icon_baoxiang3_k ="icon_baoxiang3_k";
          public static readonly string _icon_baoxiang4 ="icon_baoxiang4";
          public static readonly string _icon_baoxiang4_k ="icon_baoxiang4_k";
          public static readonly string _icon_baoxiang5 ="icon_baoxiang5";
          public static readonly string _icon_baoxiang5_k ="icon_baoxiang5_k";
          public static readonly string _icon_baoxiang_1 ="icon_baoxiang_1";
          public static readonly string _icon_baoxiang_10 ="icon_baoxiang_10";
          public static readonly string _icon_baoxiang_11 ="icon_baoxiang_11";
          public static readonly string _icon_baoxiang_2 ="icon_baoxiang_2";
          public static readonly string _icon_baoxiang_3 ="icon_baoxiang_3";
          public static readonly string _icon_baoxiang_4 ="icon_baoxiang_4";
          public static readonly string _icon_baoxiang_5 ="icon_baoxiang_5";
          public static readonly string _icon_baoxiang_6 ="icon_baoxiang_6";
          public static readonly string _icon_baoxiang_7 ="icon_baoxiang_7";
          public static readonly string _icon_baoxiang_8 ="icon_baoxiang_8";
          public static readonly string _icon_baoxiang_9 ="icon_baoxiang_9";
          public static readonly string _icon_baoxiang_jin ="icon_baoxiang_jin";
          public static readonly string _icon_baoxiang_mowang ="icon_baoxiang_mowang";
          public static readonly string _icon_baoxiang_tong ="icon_baoxiang_tong";
          public static readonly string _icon_baoxiang_zuan ="icon_baoxiang_zuan";
          public static readonly string _icon_baoyuzhicheng ="icon_baoyuzhicheng";
          public static readonly string _icon_baoyuzhihun ="icon_baoyuzhihun";
          public static readonly string _icon_baoyuzhiqi ="icon_baoyuzhiqi";
          public static readonly string _icon_baoyuzhixin ="icon_baoyuzhixin";
          public static readonly string _icon_caidan_jin ="icon_caidan_jin";
          public static readonly string _icon_caidan_lan ="icon_caidan_lan";
          public static readonly string _icon_caidan_zi ="icon_caidan_zi";
          public static readonly string _icon_caijiquan ="icon_caijiquan";
          public static readonly string _icon_chaduiquan ="icon_chaduiquan";
          public static readonly string _icon_chujizhaohuanquan ="icon_chujizhaohuanquan";
          public static readonly string _icon_daoju_jindan ="icon_daoju_jindan";
          public static readonly string _icon_dianjuan ="icon_dianjuan";
          public static readonly string _icon_fengbaozhita_yaoshi ="icon_fengbaozhita_yaoshi";
          public static readonly string _icon_gaojizhaohuanquan ="icon_gaojizhaohuanquan";
          public static readonly string _icon_gjgx ="icon_gjgx";
          public static readonly string _icon_huobi_tuzi ="icon_huobi_tuzi";
          public static readonly string _icon_jinbi_time_1 ="icon_jinbi_time_1";
          public static readonly string _icon_jinbi_time_2 ="icon_jinbi_time_2";
          public static readonly string _icon_jinbi_time_3 ="icon_jinbi_time_3";
          public static readonly string _icon_jinbi_time_4 ="icon_jinbi_time_4";
          public static readonly string _icon_jingjiabi ="icon_jingjiabi";
          public static readonly string _icon_jingjichangdaibi ="icon_jingjichangdaibi";
          public static readonly string _icon_juexingshi ="icon_juexingshi";
          public static readonly string _icon_kq_cuihuaji ="icon_kq_cuihuaji";
          public static readonly string _icon_kq_huobia ="icon_kq_huobia";
          public static readonly string _icon_kq_huobib ="icon_kq_huobib";
          public static readonly string _icon_leitaisai_xsl1 ="icon_leitaisai_xsl1";
          public static readonly string _icon_leitaisai_xsl2 ="icon_leitaisai_xsl2";
          public static readonly string _icon_leitaisai_xsl3 ="icon_leitaisai_xsl3";
          public static readonly string _icon_leitaisai_xsl4 ="icon_leitaisai_xsl4";
          public static readonly string _icon_lhjhy ="icon_lhjhy";
          public static readonly string _icon_linghunshi ="icon_linghunshi";
          public static readonly string _icon_liulangyinji ="icon_liulangyinji";
          public static readonly string _icon_liulangyinjilv ="icon_liulangyinjilv";
          public static readonly string _icon_liulangyinjizi ="icon_liulangyinjizi";
          public static readonly string _icon_mc ="icon_mc";
          public static readonly string _icon_mijingquan ="icon_mijingquan";
          public static readonly string _icon_mohezhicheng ="icon_mohezhicheng";
          public static readonly string _icon_mohezhihun ="icon_mohezhihun";
          public static readonly string _icon_mohezhiqi ="icon_mohezhiqi";
          public static readonly string _icon_mohezhixin ="icon_mohezhixin";
          public static readonly string _icon_moshi ="icon_moshi";
          public static readonly string _icon_qiyuequan ="icon_qiyuequan";
          public static readonly string _icon_qiyueshi ="icon_qiyueshi";
          public static readonly string _icon_rune_exp_1 ="icon_rune_exp_1";
          public static readonly string _icon_rune_exp_2 ="icon_rune_exp_2";
          public static readonly string _icon_shengmingshi ="icon_shengmingshi";
          public static readonly string _icon_shengmingshi_time_1 ="icon_shengmingshi_time_1";
          public static readonly string _icon_shengmingshi_time_2 ="icon_shengmingshi_time_2";
          public static readonly string _icon_shengmingshi_time_3 ="icon_shengmingshi_time_3";
          public static readonly string _icon_shengmingshi_time_4 ="icon_shengmingshi_time_4";
          public static readonly string _icon_shiguangjuanzhou ="icon_shiguangjuanzhou";
          public static readonly string _icon_tiaozhanquan_1 ="icon_tiaozhanquan_1";
          public static readonly string _icon_tiaozhanquan_2 ="icon_tiaozhanquan_2";
          public static readonly string _icon_xuanshangquan ="icon_xuanshangquan";
          public static readonly string _icon_yongqixunzhang ="icon_yongqixunzhang";
          public static readonly string _icon_youqingdian ="icon_youqingdian";
          public static readonly string _icon_yuangujinghua ="icon_yuangujinghua";
          public static readonly string _icon_yuanguqiyue ="icon_yuanguqiyue";
          public static readonly string _icon_zhuzhanquan ="icon_zhuzhanquan";
          public static readonly string _icon_zuanshibaoxiang ="icon_zuanshibaoxiang";
          public static readonly string _jingjichangmenpiao ="jingjichangmenpiao";
          public static readonly string _jjzh_dy ="jjzh_dy";
          public static readonly string _jjzh_mh ="jjzh_mh";
          public static readonly string _jjzh_qzz ="jjzh_qzz";
          public static readonly string _jjzh_sy ="jjzh_sy";
          public static readonly string _jjzh_zr ="jjzh_zr";
          public static readonly string _juexing_liliang1 ="juexing_liliang1";
          public static readonly string _juexing_liliang2 ="juexing_liliang2";
          public static readonly string _juexing_liliang3 ="juexing_liliang3";
          public static readonly string _juexing_rennai1 ="juexing_rennai1";
          public static readonly string _juexing_rennai2 ="juexing_rennai2";
          public static readonly string _juexing_rennai3 ="juexing_rennai3";
          public static readonly string _juexing_shengming1 ="juexing_shengming1";
          public static readonly string _juexing_shengming2 ="juexing_shengming2";
          public static readonly string _juexing_shengming3 ="juexing_shengming3";
          public static readonly string _leitai_xuanshang_1 ="leitai_xuanshang_1";
          public static readonly string _leitai_xuanshang_2 ="leitai_xuanshang_2";
          public static readonly string _leitai_xuanshang_3 ="leitai_xuanshang_3";
          public static readonly string _leitai_xuanshang_4 ="leitai_xuanshang_4";
          public static readonly string _lfxw_pinzhiguang_bai ="lfxw_pinzhiguang_bai";
          public static readonly string _lfxw_pinzhiguang_cheng ="lfxw_pinzhiguang_cheng";
          public static readonly string _lfxw_pinzhiguang_hong ="lfxw_pinzhiguang_hong";
          public static readonly string _lfxw_pinzhiguang_lan ="lfxw_pinzhiguang_lan";
          public static readonly string _lfxw_pinzhiguang_lv ="lfxw_pinzhiguang_lv";
          public static readonly string _lfxw_pinzhiguang_zi ="lfxw_pinzhiguang_zi";
          public static readonly string _libao1_1280 ="libao1_1280";
          public static readonly string _libao1_300 ="libao1_300";
          public static readonly string _libao1_3280 ="libao1_3280";
          public static readonly string _libao1_60 ="libao1_60";
          public static readonly string _libao1_6480 ="libao1_6480";
          public static readonly string _libao1_680 ="libao1_680";
          public static readonly string _libao2_1280 ="libao2_1280";
          public static readonly string _libao2_300 ="libao2_300";
          public static readonly string _libao2_3280 ="libao2_3280";
          public static readonly string _libao2_60 ="libao2_60";
          public static readonly string _libao2_6480 ="libao2_6480";
          public static readonly string _libao2_680 ="libao2_680";
          public static readonly string _libao3_1280 ="libao3_1280";
          public static readonly string _libao3_300 ="libao3_300";
          public static readonly string _libao3_3280 ="libao3_3280";
          public static readonly string _libao3_60 ="libao3_60";
          public static readonly string _libao3_6480 ="libao3_6480";
          public static readonly string _libao3_680 ="libao3_680";
          public static readonly string _mist_bati ="mist_bati";
          public static readonly string _mist_fangyu ="mist_fangyu";
          public static readonly string _mist_gongji ="mist_gongji";
          public static readonly string _mist_hudun ="mist_hudun";
          public static readonly string _mist_huifu ="mist_huifu";
          public static readonly string _mist_jinyaoshi ="mist_jinyaoshi";
          public static readonly string _mist_lieran ="mist_lieran";
          public static readonly string _mist_qusan ="mist_qusan";
          public static readonly string _mist_tongyaoshi ="mist_tongyaoshi";
          public static readonly string _mist_wannengyaoshi ="mist_wannengyaoshi";
          public static readonly string _mist_xueliang ="mist_xueliang";
          public static readonly string _mist_zuzou ="mist_zuzou";
          public static readonly string _miwusenlinmenpiao ="miwusenlinmenpiao";
          public static readonly string _mizangzhiyao ="mizangzhiyao";
          public static readonly string _mwslrk_icon_gj ="mwslrk_icon_gj";
          public static readonly string _mwsl_lsbs_1 ="mwsl_lsbs_1";
          public static readonly string _mwsl_rw_bx ="mwsl_rw_bx";
          public static readonly string _mwsl_rw_zx ="mwsl_rw_zx";
          public static readonly string _playerskillstone ="playerskillstone";
          public static readonly string _powerssence ="powerssence";
          public static readonly string _rune_suiji ="rune_suiji";
          public static readonly string _rune_suiji_1 ="rune_suiji_1";
          public static readonly string _rune_suiji_2 ="rune_suiji_2";
          public static readonly string _rune_suiji_3 ="rune_suiji_3";
          public static readonly string _rune_suiji_4 ="rune_suiji_4";
          public static readonly string _rune_suiji_5 ="rune_suiji_5";
          public static readonly string _rune_suiji_6 ="rune_suiji_6";
          public static readonly string _rutile ="rutile";
          public static readonly string _sapphire ="sapphire";
          public static readonly string _shenmozhishi ="shenmozhishi";
          public static readonly string _shenqi_icon_chui ="shenqi_icon_chui";
          public static readonly string _shenqi_icon_dun ="shenqi_icon_dun";
          public static readonly string _shenqi_icon_gong ="shenqi_icon_gong";
          public static readonly string _shenqi_icon_qin ="shenqi_icon_qin";
          public static readonly string _shenqi_icon_yuan ="shenqi_icon_yuan";
          public static readonly string _shenqi_icon_zhu ="shenqi_icon_zhu";
          public static readonly string _vip_jingyan_di ="vip_jingyan_di";
          public static readonly string _vip_jingyan_gao ="vip_jingyan_gao";
          public static readonly string _voidessence ="voidessence";
          public static readonly string _voidfragment ="voidfragment";
          public static readonly string _yqsl_suiji ="yqsl_suiji";
          public static readonly string _zfkb_icon_1 ="zfkb_icon_1";
          public static readonly string _zfkb_icon_2 ="zfkb_icon_2";
          public static readonly string _zfkb_icon_3 ="zfkb_icon_3";
          public static readonly string _zfkb_icon_4 ="zfkb_icon_4";
          public static readonly string _zhuagui_icon_menpiao ="zhuagui_icon_menpiao";

        }


        public class LevelUp : UIAtlasSpriteObject
        {
          public static readonly string _dengjitisheng_chibang1 ="dengjitisheng_chibang1";
          public static readonly string _dengjitisheng_chibang2 ="dengjitisheng_chibang2";
          public static readonly string _dengjitisheng_chibang3 ="dengjitisheng_chibang3";
          public static readonly string _dengjitisheng_chibang4 ="dengjitisheng_chibang4";
          public static readonly string _dengjitisheng_di ="dengjitisheng_di";
          public static readonly string _dengjitisheng_guang ="dengjitisheng_guang";
          public static readonly string _dengjitisheng_mz_guang ="dengjitisheng_mz_guang";
          public static readonly string _dengjitisheng_mz_zi ="dengjitisheng_mz_zi";
          public static readonly string _dengjitisheng_quan ="dengjitisheng_quan";
          public static readonly string _jiesuo_chibang1 ="jiesuo_chibang1";
          public static readonly string _jiesuo_chibang2 ="jiesuo_chibang2";
          public static readonly string _jiesuo_chibang3 ="jiesuo_chibang3";
          public static readonly string _jiesuo_di ="jiesuo_di";
          public static readonly string _jiesuo_guangxiao ="jiesuo_guangxiao";
          public static readonly string _jiesuo_icon_jingjichang ="jiesuo_icon_jingjichang";
          public static readonly string _jiesuo_icon_mijingtansuo ="jiesuo_icon_mijingtansuo";
          public static readonly string _jiesuo_icon_miwusenlin ="jiesuo_icon_miwusenlin";
          public static readonly string _jiesuo_icon_mojingkuangmai ="jiesuo_icon_mojingkuangmai";
          public static readonly string _jiesuo_icon_rongyaozhilu ="jiesuo_icon_rongyaozhilu";
          public static readonly string _jiesuo_icon_rongyuqiang ="jiesuo_icon_rongyuqiang";
          public static readonly string _jiesuo_icon_shangdian ="jiesuo_icon_shangdian";
          public static readonly string _jiesuo_icon_wujinjianta ="jiesuo_icon_wujinjianta";
          public static readonly string _jiesuo_icon_xuanshangdating ="jiesuo_icon_xuanshangdating";
          public static readonly string _jiesuo_icon_xukongta ="jiesuo_icon_xukongta";
          public static readonly string _jiesuo_icon_xunlianying ="jiesuo_icon_xunlianying";
          public static readonly string _jiesuo_icon_yongqishilian ="jiesuo_icon_yongqishilian";
          public static readonly string _jiesuo_icon_yuangujitan ="jiesuo_icon_yuangujitan";
          public static readonly string _jiesuo_icon_zhanhuanfazhen ="jiesuo_icon_zhanhuanfazhen";
          public static readonly string _jiesuo_mingchengdi ="jiesuo_mingchengdi";
          public static readonly string _jiesuo_quan ="jiesuo_quan";
          public static readonly string _jiesuo_ziguang ="jiesuo_ziguang";
          public static readonly string _sj_dengjitisheng_1 ="sj_dengjitisheng_1";
          public static readonly string _sj_dengjitisheng_2 ="sj_dengjitisheng_2";
          public static readonly string _sj_dengjitisheng_3 ="sj_dengjitisheng_3";
          public static readonly string _sj_dengjitisheng_4 ="sj_dengjitisheng_4";
          public static readonly string _sj_dengjitisheng_5 ="sj_dengjitisheng_5";
          public static readonly string _sj_dengjitisheng ="sj_dengjitisheng";
          public static readonly string _sj_dengjitisheng_di ="sj_dengjitisheng_di";
          public static readonly string _sj_dengjitisheng_xiaodi ="sj_dengjitisheng_xiaodi";
          public static readonly string _sj_dengjitisheng_xiaom ="sj_dengjitisheng_xiaom";
          public static readonly string _sj_dengjitisheng_xiaoy ="sj_dengjitisheng_xiaoy";
          public static readonly string _uieffect_caihong_002 ="uieffect_caihong_002";
          public static readonly string _xinjianzhukaiqi_mz_guang ="xinjianzhukaiqi_mz_guang";
          public static readonly string _xinjianzhukaiqi_mz_zi ="xinjianzhukaiqi_mz_zi";

        }


        public class LimitLessAchiView : UIAtlasSpriteObject
        {
          public static readonly string _chengjiu_shenqiming ="chengjiu_shenqiming";
          public static readonly string _shenqi_chengjiudi ="shenqi_chengjiudi";
          public static readonly string _shenqi_chengjiu_guang ="shenqi_chengjiu_guang";
          public static readonly string _shenqi_jiangpindi ="shenqi_jiangpindi";
          public static readonly string _shenqi_jindu_gaoguang ="shenqi_jindu_gaoguang";
          public static readonly string _shenqi_loucengdi ="shenqi_loucengdi";
          public static readonly string _shenqi_wujinchengjiudi ="shenqi_wujinchengjiudi";
          public static readonly string _shenqi_wujinchengjiu ="shenqi_wujinchengjiu";

        }


        public class Loading : UIAtlasSpriteObject
        {
          public static readonly string _effect_denglu_jian ="effect_denglu_jian";
          public static readonly string _effect_menguang ="effect_menguang";
          public static readonly string _logView_b ="logView_b";
          public static readonly string _logView_q ="logView_q";

        }


        public class LoadingCommon : UIAtlasSpriteObject
        {
          public static readonly string _yunlian_1 ="yunlian_1";
          public static readonly string _yunlian_2 ="yunlian_2";
          public static readonly string _yunlian_3 ="yunlian_3";

        }


        public class LoadingMist : UIAtlasSpriteObject
        {
          public static readonly string _mwsl_jiazai_xinxi ="mwsl_jiazai_xinxi";

        }


        public class LoadingPvp : UIAtlasSpriteObject
        {
          public static readonly string _jingjichang_icon_jifen ="jingjichang_icon_jifen";
          public static readonly string _jingjichang_vs ="jingjichang_vs";
          public static readonly string _jingjichang_vs_hongdi ="jingjichang_vs_hongdi";
          public static readonly string _jingjichang_vs_landi ="jingjichang_vs_landi";
          public static readonly string _jingjichang_yidaoguang ="jingjichang_yidaoguang";

        }


        public class Loading_1_NA : UIAtlasSpriteObject
        {
          public static readonly string _sp_zhuxian ="sp_zhuxian";

        }


        public class Loading_2_NA : UIAtlasSpriteObject
        {
          public static readonly string _jingjichang_bg ="jingjichang_bg";
          public static readonly string _loading2 ="loading2";

        }


        public class Loading_3_NA : UIAtlasSpriteObject
        {
          public static readonly string _sp_diaoluoduihuan ="sp_diaoluoduihuan";

        }


        public class Loading_4_NA : UIAtlasSpriteObject
        {
          public static readonly string _sp_jifenfuben ="sp_jifenfuben";

        }


        public class Loading_5_NA : UIAtlasSpriteObject
        {
          public static readonly string _sp_jingji ="sp_jingji";

        }


        public class Loading_6_NA : UIAtlasSpriteObject
        {
          public static readonly string _sp_miwusenlin ="sp_miwusenlin";

        }


        public class Loading_7_NA : UIAtlasSpriteObject
        {
          public static readonly string _sp_xinshou ="sp_xinshou";

        }


        public class Loading_8_NA : UIAtlasSpriteObject
        {
          public static readonly string _sp_yuanzheng ="sp_yuanzheng";

        }


        public class LoginView : UIAtlasSpriteObject
        {
          public static readonly string _banhaodi ="banhaodi";
          public static readonly string _denglu_facebook ="denglu_facebook";
          public static readonly string _denglu_fuwukuang ="denglu_fuwukuang";
          public static readonly string _denglu_Gamesenter ="denglu_Gamesenter";
          public static readonly string _denglu_google ="denglu_google";
          public static readonly string _denglu_huanyouzhe ="denglu_huanyouzhe";
          public static readonly string _denglu_icon_donghua ="denglu_icon_donghua";
          public static readonly string _denglu_icon_gonggao ="denglu_icon_gonggao";
          public static readonly string _denglu_icon_wxdl ="denglu_icon_wxdl";
          public static readonly string _denglu_icon_ykdl ="denglu_icon_ykdl";
          public static readonly string _denglu_icon_zfbdl ="denglu_icon_zfbdl";
          public static readonly string _denglu_icon_zhanghao ="denglu_icon_zhanghao";
          public static readonly string _denglu_SigninApple ="denglu_SigninApple";
          public static readonly string _denglu_visitor ="denglu_visitor";
          public static readonly string _denglu_zhijiaokuang ="denglu_zhijiaokuang";
          public static readonly string _dl_baoman ="dl_baoman";
          public static readonly string _dl_botton_kaishiyouxi ="dl_botton_kaishiyouxi";
          public static readonly string _dl_botton_liebiao_weixuanzhong ="dl_botton_liebiao_weixuanzhong";
          public static readonly string _dl_botton_liebiao_xuanzhong ="dl_botton_liebiao_xuanzhong";
          public static readonly string _dl_fuwuqiliebiao ="dl_fuwuqiliebiao";
          public static readonly string _dl_logo_jiadeer_mz ="dl_logo_jiadeer_mz";
          public static readonly string _dl_tongchang ="dl_tongchang";
          public static readonly string _dl_weihu ="dl_weihu";
          public static readonly string _dl_yongji ="dl_yongji";
          public static readonly string _huawei ="huawei";
          public static readonly string _tip ="tip";
          public static readonly string _zc_logo ="zc_logo";

        }


        public class LoginView_NA : UIAtlasSpriteObject
        {
          public static readonly string _dl_new ="dl_new";

        }


        public class LuckRichManView : UIAtlasSpriteObject
        {
          public static readonly string _dafuwong_button_gengduo ="dafuwong_button_gengduo";
          public static readonly string _dafuwong_button_guanbi ="dafuwong_button_guanbi";
          public static readonly string _dafuwong_cishudi ="dafuwong_cishudi";
          public static readonly string _dafuwong_cishuxiaodi ="dafuwong_cishuxiaodi";
          public static readonly string _dafuwong_daojishi ="dafuwong_daojishi";
          public static readonly string _dafuwong_di ="dafuwong_di";
          public static readonly string _dafuwong_di_chengfw ="dafuwong_di_chengfw";
          public static readonly string _dafuwong_di_cishu ="dafuwong_di_cishu";
          public static readonly string _dafuwong_di_yuan ="dafuwong_di_yuan";
          public static readonly string _dafuwong_gezi_1 ="dafuwong_gezi_1";
          public static readonly string _dafuwong_gezi_2 ="dafuwong_gezi_2";
          public static readonly string _dafuwong_icon_chongzhi ="dafuwong_icon_chongzhi";
          public static readonly string _dafuwong_icon_fanhui ="dafuwong_icon_fanhui";
          public static readonly string _dafuwong_icon_shangdian ="dafuwong_icon_shangdian";
          public static readonly string _dafuwong_icon_shaungbei ="dafuwong_icon_shaungbei";
          public static readonly string _dafuwong_icon_shuangbei ="dafuwong_icon_shuangbei";
          public static readonly string _dafuwong_jdt3 ="dafuwong_jdt3";
          public static readonly string _dafuwong_jdt4 ="dafuwong_jdt4";
          public static readonly string _dafuwong_jianjian ="dafuwong_jianjian";
          public static readonly string _dafuwong_kong ="dafuwong_kong";
          public static readonly string _dafuwong_lb_jb ="dafuwong_lb_jb";
          public static readonly string _dafuwong_touying ="dafuwong_touying";
          public static readonly string _dafuwong_touzi_1 ="dafuwong_touzi_1";
          public static readonly string _dafuwong_touzi_2 ="dafuwong_touzi_2";
          public static readonly string _dafuwong_touzi_3 ="dafuwong_touzi_3";
          public static readonly string _dafuwong_touzi_4 ="dafuwong_touzi_4";
          public static readonly string _dafuwong_touzi_5 ="dafuwong_touzi_5";
          public static readonly string _dafuwong_touzi_6 ="dafuwong_touzi_6";
          public static readonly string _dafuwong_touzi_7 ="dafuwong_touzi_7";
          public static readonly string _dafuwong_xiaojiantou ="dafuwong_xiaojiantou";
          public static readonly string _dafuwong_xingyunxunbao ="dafuwong_xingyunxunbao";
          public static readonly string _dafuwong_zhekoudi ="dafuwong_zhekoudi";

        }


        public class Mail : UIAtlasSpriteObject
        {
          public static readonly string _yj_botton_weixuanzhong ="yj_botton_weixuanzhong";
          public static readonly string _yj_botton_xuanzhong ="yj_botton_xuanzhong";
          public static readonly string _yj_botton_yilingqu ="yj_botton_yilingqu";
          public static readonly string _yj_icon_fujian ="yj_icon_fujian";
          public static readonly string _yj_icon_fujian2 ="yj_icon_fujian2";
          public static readonly string _youjian_icon_youjian1 ="youjian_icon_youjian1";
          public static readonly string _youjian_icon_youjian2 ="youjian_icon_youjian2";

        }


        public class MainLine : UIAtlasSpriteObject
        {
          public static readonly string _guajijiangli_bg_yulan ="guajijiangli_bg_yulan";
          public static readonly string _icon_chaqu ="icon_chaqu";
          public static readonly string _icon_guajijiangli_tishi ="icon_guajijiangli_tishi";
          public static readonly string _uieff_mapsix_mask01 ="uieff_mapsix_mask01";
          public static readonly string _ui_textures_08 ="ui_textures_08";
          public static readonly string _xly_bg_rukouxinxi ="xly_bg_rukouxinxi";
          public static readonly string _xunlianying_changjingrukou ="xunlianying_changjingrukou";
          public static readonly string _xunlianying_rukou ="xunlianying_rukou";
          public static readonly string _zhangjieyun_1 ="zhangjieyun_1";
          public static readonly string _zhangjieyun_2 ="zhangjieyun_2";
          public static readonly string _zhangjieyun_3 ="zhangjieyun_3";
          public static readonly string _zhangjieyun_4 ="zhangjieyun_4";
          public static readonly string _zhangjieyun_5 ="zhangjieyun_5";
          public static readonly string _zhangjieyun_6 ="zhangjieyun_6";
          public static readonly string _zhangjieyun_7 ="zhangjieyun_7";
          public static readonly string _zhuxiantongguan ="zhuxiantongguan";
          public static readonly string _zxcg_di_zuijintongguan ="zxcg_di_zuijintongguan";
          public static readonly string _zxcg_guajishouyi ="zxcg_guajishouyi";
          public static readonly string _zxcg_guanqia_chufa_boss ="zxcg_guanqia_chufa_boss";
          public static readonly string _zxcg_guanqia_chufa_chalu ="zxcg_guanqia_chufa_chalu";
          public static readonly string _zxcg_guanqia_chufa_chuansongm ="zxcg_guanqia_chufa_chuansongm";
          public static readonly string _zxcg_guanqia_chufa_jiguan ="zxcg_guanqia_chufa_jiguan";
          public static readonly string _zxcg_guanqia_chufa_jiguanhui ="zxcg_guanqia_chufa_jiguanhui";
          public static readonly string _zxcg_guanqia_chufa_putong ="zxcg_guanqia_chufa_putong";
          public static readonly string _zxcg_guanqia_chufa_putonghui ="zxcg_guanqia_chufa_putonghui";
          public static readonly string _zxcg_guanqia_jiangpin ="zxcg_guanqia_jiangpin";
          public static readonly string _zxcg_guanqia_tongguan ="zxcg_guanqia_tongguan";
          public static readonly string _zxcg_guanqia_tongguo_putong ="zxcg_guanqia_tongguo_putong";
          public static readonly string _zxcg_guanqia_weichufa_boss ="zxcg_guanqia_weichufa_boss";
          public static readonly string _zxcg_guanqia_weichufa_bossdi ="zxcg_guanqia_weichufa_bossdi";
          public static readonly string _zxcg_guanqia_weichufa_chalu ="zxcg_guanqia_weichufa_chalu";
          public static readonly string _zxcg_guanqia_weichufa_chuansongm ="zxcg_guanqia_weichufa_chuansongm";
          public static readonly string _zxcg_guanqia_weichufa_jiguan ="zxcg_guanqia_weichufa_jiguan";
          public static readonly string _zxcg_guanqia_weichufa_kong ="zxcg_guanqia_weichufa_kong";
          public static readonly string _zxcg_guanqia_weichufa_putong ="zxcg_guanqia_weichufa_putong";
          public static readonly string _zxcg_guanqia_weichufa_wushi ="zxcg_guanqia_weichufa_wushi";
          public static readonly string _zxcg_guanqia_xuanzhong ="zxcg_guanqia_xuanzhong";
          public static readonly string _zxcg_guanqia_yicaozuo_boss ="zxcg_guanqia_yicaozuo_boss";
          public static readonly string _zxcg_guanqia_yicaozuo_chalu ="zxcg_guanqia_yicaozuo_chalu";
          public static readonly string _zxcg_guanqia_yicaozuo_chaunsongm ="zxcg_guanqia_yicaozuo_chaunsongm";
          public static readonly string _zxcg_guanqia_yicaozuo_jiguan ="zxcg_guanqia_yicaozuo_jiguan";
          public static readonly string _zxcg_guanqia_yicaozuo_putong ="zxcg_guanqia_yicaozuo_putong";
          public static readonly string _zxcg_icon_biaoti ="zxcg_icon_biaoti";
          public static readonly string _zxcg_icon_paihangbang ="zxcg_icon_paihangbang";
          public static readonly string _zxcg_icon_shijieditu ="zxcg_icon_shijieditu";
          public static readonly string _zxcg_icon_yitongguo ="zxcg_icon_yitongguo";
          public static readonly string _zxcg_icon_zhuxianjuqing ="zxcg_icon_zhuxianjuqing";
          public static readonly string _zxcg_tiaozhan_hongdi ="zxcg_tiaozhan_hongdi";
          public static readonly string _zxcg_tiaozhan_hongdix ="zxcg_tiaozhan_hongdix";
          public static readonly string _zxcg_waidiruqin ="zxcg_waidiruqin";

        }


        public class MainLine1 : UIAtlasSpriteObject
        {
          public static readonly string _mapone2_1 ="mapone2_1";
          public static readonly string _mapone_1 ="mapone_1";

        }


        public class MainLine1_Temp : UIAtlasSpriteObject
        {
          public static readonly string _zxcg_mijing1_1 ="zxcg_mijing1_1";

        }


        public class MainLine2 : UIAtlasSpriteObject
        {
          public static readonly string _maptwo2_1 ="maptwo2_1";
          public static readonly string _maptwo_1 ="maptwo_1";

        }


        public class MainLine2_Temp : UIAtlasSpriteObject
        {
          public static readonly string _fensan_001 ="fensan_001";
          public static readonly string _fensan_002 ="fensan_002";
          public static readonly string _MapTwo_fw_001 ="MapTwo_fw_001";
          public static readonly string _MapTwo_fw_002 ="MapTwo_fw_002";
          public static readonly string _MapTwo_fw_003 ="MapTwo_fw_003";
          public static readonly string _MapTwo_fw_004 ="MapTwo_fw_004";
          public static readonly string _shan1 ="shan1";
          public static readonly string _shui ="shui";
          public static readonly string _zxcg_mijing2_1 ="zxcg_mijing2_1";

        }


        public class MainLine3_NA : UIAtlasSpriteObject
        {
          public static readonly string _mapthree2 ="mapthree2";
          public static readonly string _mapthree_1 ="mapthree_1";

        }


        public class MainLine3_Temp : UIAtlasSpriteObject
        {
          public static readonly string _chuan1 ="chuan1";
          public static readonly string _chuan2 ="chuan2";
          public static readonly string _chuan3 ="chuan3";
          public static readonly string _he1 ="he1";
          public static readonly string _he2 ="he2";
          public static readonly string _men ="men";
          public static readonly string _qi ="qi";
          public static readonly string _taizi1 ="taizi1";
          public static readonly string _taizi2 ="taizi2";
          public static readonly string _yucun ="yucun";
          public static readonly string _yucun2 ="yucun2";
          public static readonly string _zxcg_mijing3_1 ="zxcg_mijing3_1";

        }


        public class MainLine4_NA : UIAtlasSpriteObject
        {
          public static readonly string _mapfour2_1 ="mapfour2_1";
          public static readonly string _mapfour_1 ="mapfour_1";

        }


        public class MainLine4_Temp : UIAtlasSpriteObject
        {
          public static readonly string _mapfour_dao2 ="mapfour_dao2";
          public static readonly string _mapfour_duanqiao2 ="mapfour_duanqiao2";
          public static readonly string _mapfour_shan ="mapfour_shan";
          public static readonly string _ui_eff_binggong_01 ="ui_eff_binggong_01";
          public static readonly string _ui_eff_binggong_02 ="ui_eff_binggong_02";
          public static readonly string _ui_eff_diaosu ="ui_eff_diaosu";
          public static readonly string _zxcg_mijing4_1 ="zxcg_mijing4_1";

        }


        public class MainLine4_Temp_NA : UIAtlasSpriteObject
        {
          public static readonly string _mapfour_dao1 ="mapfour_dao1";
          public static readonly string _mapfour_duanqiao1 ="mapfour_duanqiao1";

        }


        public class MainLine5_NA : UIAtlasSpriteObject
        {
          public static readonly string _mapfive1_1 ="mapfive1_1";
          public static readonly string _mapfive2_1 ="mapfive2_1";

        }


        public class MainLine5_Temp : UIAtlasSpriteObject
        {
          public static readonly string _cunluo ="cunluo";
          public static readonly string _jinzita1 ="jinzita1";
          public static readonly string _jinzita2 ="jinzita2";
          public static readonly string _rongyan ="rongyan";
          public static readonly string _shitou ="shitou";
          public static readonly string _ui_mapfive_zhezhao1 ="ui_mapfive_zhezhao1";
          public static readonly string _ui_mapfive_zhezhao2 ="ui_mapfive_zhezhao2";
          public static readonly string _ui_mapfive_zhezhao3 ="ui_mapfive_zhezhao3";
          public static readonly string _ui_mapfive_zhezhao4 ="ui_mapfive_zhezhao4";

        }


        public class MainLine5_Temp_NA : UIAtlasSpriteObject
        {
          public static readonly string _dong ="dong";
          public static readonly string _yiji ="yiji";

        }


        public class MainLine6 : UIAtlasSpriteObject
        {
          public static readonly string _mapsix_01 ="mapsix_01";
          public static readonly string _mapsix_02_2 ="mapsix_02_2";

        }


        public class MainLine6_NA : UIAtlasSpriteObject
        {
          public static readonly string _mapsix_01_1 ="mapsix_01_1";

        }


        public class MainLine6_Temp : UIAtlasSpriteObject
        {
          public static readonly string _lu ="lu";
          public static readonly string _mapsix_dengguang_01 ="mapsix_dengguang_01";
          public static readonly string _mapsix_he_01 ="mapsix_he_01";
          public static readonly string _mapsix_men_01 ="mapsix_men_01";
          public static readonly string _mapsix_shan_01 ="mapsix_shan_01";
          public static readonly string _mapsix_shu_01 ="mapsix_shu_01";
          public static readonly string _mapsix_ta1 ="mapsix_ta1";
          public static readonly string _mapsix_ta2 ="mapsix_ta2";
          public static readonly string _mapsix_yanjiang_01 ="mapsix_yanjiang_01";
          public static readonly string _mapsix_zhezhao_01 ="mapsix_zhezhao_01";
          public static readonly string _mapsix_zhezhao_02 ="mapsix_zhezhao_02";

        }


        public class MainLine7 : UIAtlasSpriteObject
        {
          public static readonly string _mapseven_01_1 ="mapseven_01_1";
          public static readonly string _mapseven_02_1 ="mapseven_02_1";

        }


        public class MainLine7_NA : UIAtlasSpriteObject
        {
          public static readonly string _mapseven_di01 ="mapseven_di01";
          public static readonly string _mapseven_di02 ="mapseven_di02";

        }


        public class MainLine7_Temp : UIAtlasSpriteObject
        {
          public static readonly string _mapseven_chengbao ="mapseven_chengbao";
          public static readonly string _mapseven_yunshang1 ="mapseven_yunshang1";
          public static readonly string _mapseven_yunshang2 ="mapseven_yunshang2";
          public static readonly string _mapseven_yunxia1 ="mapseven_yunxia1";
          public static readonly string _mapseven_yunxia2 ="mapseven_yunxia2";
          public static readonly string _uieff_mapseven_liefeng_01 ="uieff_mapseven_liefeng_01";
          public static readonly string _uieff_mapseven_light_01 ="uieff_mapseven_light_01";
          public static readonly string _uieff_mapseven_ts_01 ="uieff_mapseven_ts_01";
          public static readonly string _uieff_mapseven_ts_02 ="uieff_mapseven_ts_02";
          public static readonly string _uieff_mapseven_ts_03 ="uieff_mapseven_ts_03";
          public static readonly string _uieff_mapseven_xuanwo_01 ="uieff_mapseven_xuanwo_01";

        }


        public class MainLineArtifact1 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_shenqi_01_01bj ="manhua_shenqi_01_01bj";
          public static readonly string _manhua_shenqi_01_01bj2 ="manhua_shenqi_01_01bj2";
          public static readonly string _manhua_shenqi_01_01cz ="manhua_shenqi_01_01cz";
          public static readonly string _manhua_shenqi_01_01gx1 ="manhua_shenqi_01_01gx1";
          public static readonly string _manhua_shenqi_01_01gx2 ="manhua_shenqi_01_01gx2";
          public static readonly string _manhua_shenqi_01_01gx3 ="manhua_shenqi_01_01gx3";
          public static readonly string _manhua_shenqi_01_01gz ="manhua_shenqi_01_01gz";
          public static readonly string _manhua_shenqi_01_01tu ="manhua_shenqi_01_01tu";
          public static readonly string _manhua_shenqi_01_01tu2 ="manhua_shenqi_01_01tu2";
          public static readonly string _manhua_shenqi_01_02bj_Sex_0 ="manhua_shenqi_01_02bj_Sex_0";
          public static readonly string _manhua_shenqi_01_02bj_Sex_1 ="manhua_shenqi_01_02bj_Sex_1";
          public static readonly string _manhua_shenqi_01_02zi1 ="manhua_shenqi_01_02zi1";
          public static readonly string _manhua_shenqi_01_03bj ="manhua_shenqi_01_03bj";
          public static readonly string _manhua_shenqi_01_03heixian ="manhua_shenqi_01_03heixian";
          public static readonly string _manhua_shenqi_01_03huo1 ="manhua_shenqi_01_03huo1";
          public static readonly string _manhua_shenqi_01_03huo2 ="manhua_shenqi_01_03huo2";
          public static readonly string _manhua_shenqi_01_03zi1 ="manhua_shenqi_01_03zi1";
          public static readonly string _manhua_shenqi_01_04di ="manhua_shenqi_01_04di";
          public static readonly string _manhua_shenqi_01_04sx ="manhua_shenqi_01_04sx";
          public static readonly string _manhua_shenqi_01_04xian ="manhua_shenqi_01_04xian";
          public static readonly string _manhua_shenqi_01_04yeti ="manhua_shenqi_01_04yeti";
          public static readonly string _manhua_shenqi_01_04zi1 ="manhua_shenqi_01_04zi1";
          public static readonly string _manhua_shenqi_01_05di ="manhua_shenqi_01_05di";
          public static readonly string _manhua_shenqi_01_05mjh ="manhua_shenqi_01_05mjh";
          public static readonly string _manhua_shenqi_01_05zi1 ="manhua_shenqi_01_05zi1";
          public static readonly string _manhua_shenqi_01_06chui ="manhua_shenqi_01_06chui";
          public static readonly string _manhua_shenqi_01_06di1 ="manhua_shenqi_01_06di1";
          public static readonly string _manhua_shenqi_01_06gz ="manhua_shenqi_01_06gz";
          public static readonly string _manhua_shenqi_01_06heixian ="manhua_shenqi_01_06heixian";
          public static readonly string _manhua_shenqi_01_06sj ="manhua_shenqi_01_06sj";
          public static readonly string _manhua_shenqi_01_06tx1 ="manhua_shenqi_01_06tx1";
          public static readonly string _manhua_shenqi_01_06tx2 ="manhua_shenqi_01_06tx2";
          public static readonly string _manhua_shenqi_01_06tx3 ="manhua_shenqi_01_06tx3";
          public static readonly string _manhua_shenqi_01_06zi1 ="manhua_shenqi_01_06zi1";
          public static readonly string _manhua_shenqi_01_06zi2 ="manhua_shenqi_01_06zi2";

        }


        public class MainLineArtifact2 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_shenqi_02_00k ="manhua_shenqi_02_00k";
          public static readonly string _manhua_shenqi_02_00shu ="manhua_shenqi_02_00shu";
          public static readonly string _manhua_shenqi_02_00yun ="manhua_shenqi_02_00yun";
          public static readonly string _manhua_shenqi_02_01 ="manhua_shenqi_02_01";
          public static readonly string _manhua_shenqi_02_01bj ="manhua_shenqi_02_01bj";
          public static readonly string _manhua_shenqi_02_01ren_Sex_0 ="manhua_shenqi_02_01ren_Sex_0";
          public static readonly string _manhua_shenqi_02_01ren_Sex_1 ="manhua_shenqi_02_01ren_Sex_1";
          public static readonly string _manhua_shenqi_02_01shu ="manhua_shenqi_02_01shu";
          public static readonly string _manhua_shenqi_02_01zi ="manhua_shenqi_02_01zi";
          public static readonly string _manhua_shenqi_02_02di ="manhua_shenqi_02_02di";
          public static readonly string _manhua_shenqi_02_02k ="manhua_shenqi_02_02k";
          public static readonly string _manhua_shenqi_02_02shu_Sex_0 ="manhua_shenqi_02_02shu_Sex_0";
          public static readonly string _manhua_shenqi_02_02shu_Sex_1 ="manhua_shenqi_02_02shu_Sex_1";
          public static readonly string _manhua_shenqi_02_02zi ="manhua_shenqi_02_02zi";
          public static readonly string _manhua_shenqi_02_03bj ="manhua_shenqi_02_03bj";
          public static readonly string _manhua_shenqi_02_03bk ="manhua_shenqi_02_03bk";
          public static readonly string _manhua_shenqi_02_03zi ="manhua_shenqi_02_03zi";
          public static readonly string _manhua_shenqi_02_04bj ="manhua_shenqi_02_04bj";
          public static readonly string _manhua_shenqi_02_04bk ="manhua_shenqi_02_04bk";
          public static readonly string _manhua_shenqi_02_04ren_Sex_0 ="manhua_shenqi_02_04ren_Sex_0";
          public static readonly string _manhua_shenqi_02_04ren_Sex_1 ="manhua_shenqi_02_04ren_Sex_1";
          public static readonly string _manhua_shenqi_02_05bj ="manhua_shenqi_02_05bj";
          public static readonly string _manhua_shenqi_02_05bk ="manhua_shenqi_02_05bk";
          public static readonly string _manhua_shenqi_02_05ren_Sex_0 ="manhua_shenqi_02_05ren_Sex_0";
          public static readonly string _manhua_shenqi_02_05ren_Sex_1 ="manhua_shenqi_02_05ren_Sex_1";
          public static readonly string _manhua_shenqi_02_05shu ="manhua_shenqi_02_05shu";
          public static readonly string _manhua_shenqi_02_05sq ="manhua_shenqi_02_05sq";
          public static readonly string _manhua_shenqi_02_05tex ="manhua_shenqi_02_05tex";
          public static readonly string _manhua_shenqi_02_06bj ="manhua_shenqi_02_06bj";
          public static readonly string _manhua_shenqi_02_06bk ="manhua_shenqi_02_06bk";
          public static readonly string _manhua_shenqi_02_06shu ="manhua_shenqi_02_06shu";
          public static readonly string _manhua_shenqi_02_06sq ="manhua_shenqi_02_06sq";
          public static readonly string _manhua_shenqi_02_07bj ="manhua_shenqi_02_07bj";
          public static readonly string _manhua_shenqi_02_07bk ="manhua_shenqi_02_07bk";
          public static readonly string _manhua_shenqi_02_07rw_Sex_0 ="manhua_shenqi_02_07rw_Sex_0";
          public static readonly string _manhua_shenqi_02_07rw_Sex_1 ="manhua_shenqi_02_07rw_Sex_1";
          public static readonly string _manhua_shenqi_02_07sq ="manhua_shenqi_02_07sq";
          public static readonly string _manhua_shenqi_02_zi ="manhua_shenqi_02_zi";

        }


        public class MainLineArtifact2_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_shenqi_02_00bj ="manhua_shenqi_02_00bj";

        }


        public class MainLineArtifact3 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_shenqi_03_00bj ="manhua_shenqi_03_00bj";
          public static readonly string _manhua_shenqi_03_01bj ="manhua_shenqi_03_01bj";
          public static readonly string _manhua_shenqi_03_01bk ="manhua_shenqi_03_01bk";
          public static readonly string _manhua_shenqi_03_01ren_Sex_0 ="manhua_shenqi_03_01ren_Sex_0";
          public static readonly string _manhua_shenqi_03_01ren_Sex_1 ="manhua_shenqi_03_01ren_Sex_1";
          public static readonly string _manhua_shenqi_03_01yan1 ="manhua_shenqi_03_01yan1";
          public static readonly string _manhua_shenqi_03_01yan2 ="manhua_shenqi_03_01yan2";
          public static readonly string _manhua_shenqi_03_02bj ="manhua_shenqi_03_02bj";
          public static readonly string _manhua_shenqi_03_02bk ="manhua_shenqi_03_02bk";
          public static readonly string _manhua_shenqi_03_02niao1 ="manhua_shenqi_03_02niao1";
          public static readonly string _manhua_shenqi_03_02niao2 ="manhua_shenqi_03_02niao2";
          public static readonly string _manhua_shenqi_03_02ren_Sex_0 ="manhua_shenqi_03_02ren_Sex_0";
          public static readonly string _manhua_shenqi_03_02ren_Sex_1 ="manhua_shenqi_03_02ren_Sex_1";
          public static readonly string _manhua_shenqi_03_03bk ="manhua_shenqi_03_03bk";
          public static readonly string _manhua_shenqi_03_03ci ="manhua_shenqi_03_03ci";
          public static readonly string _manhua_shenqi_03_03di ="manhua_shenqi_03_03di";
          public static readonly string _manhua_shenqi_03_03fq ="manhua_shenqi_03_03fq";
          public static readonly string _manhua_shenqi_03_03ren_Sex_0 ="manhua_shenqi_03_03ren_Sex_0";
          public static readonly string _manhua_shenqi_03_03ren_Sex_1 ="manhua_shenqi_03_03ren_Sex_1";
          public static readonly string _manhua_shenqi_03_03zi ="manhua_shenqi_03_03zi";
          public static readonly string _manhua_shenqi_03_04bk ="manhua_shenqi_03_04bk";
          public static readonly string _manhua_shenqi_03_04zi2 ="manhua_shenqi_03_04zi2";
          public static readonly string _manhua_shenqi_03_04zi ="manhua_shenqi_03_04zi";
          public static readonly string _manhua_shenqi_04_04di ="manhua_shenqi_04_04di";
          public static readonly string _manhua_shenqi_04_05di ="manhua_shenqi_04_05di";
          public static readonly string _manhua_shenqi_04_05guiying ="manhua_shenqi_04_05guiying";
          public static readonly string _manhua_shenqi_04_05k ="manhua_shenqi_04_05k";
          public static readonly string _manhua_shenqi_04_05zi ="manhua_shenqi_04_05zi";
          public static readonly string _manhua_shenqi_04_06di ="manhua_shenqi_04_06di";
          public static readonly string _manhua_shenqi_04_06fuhao ="manhua_shenqi_04_06fuhao";
          public static readonly string _manhua_shenqi_04_06k ="manhua_shenqi_04_06k";
          public static readonly string _manhua_shenqi_04_06ren_Sex_0 ="manhua_shenqi_04_06ren_Sex_0";
          public static readonly string _manhua_shenqi_04_06ren_Sex_1 ="manhua_shenqi_04_06ren_Sex_1";
          public static readonly string _manhua_shenqi_04_07di ="manhua_shenqi_04_07di";
          public static readonly string _manhua_shenqi_04_07guai ="manhua_shenqi_04_07guai";
          public static readonly string _manhua_shenqi_04_07k ="manhua_shenqi_04_07k";
          public static readonly string _manhua_shenqi_04_07mojing ="manhua_shenqi_04_07mojing";
          public static readonly string _manhua_shenqi_04_07ren_Sex_0 ="manhua_shenqi_04_07ren_Sex_0";
          public static readonly string _manhua_shenqi_04_07ren_Sex_1 ="manhua_shenqi_04_07ren_Sex_1";
          public static readonly string _manhua_shenqi_04_07zi ="manhua_shenqi_04_07zi";
          public static readonly string _manhua_shenqi_04_08k ="manhua_shenqi_04_08k";

        }


        public class MainLineArtifact4 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_shenqi_04_01_001 ="manhua_shenqi_04_01_001";
          public static readonly string _manhua_shenqi_04_01_002 ="manhua_shenqi_04_01_002";
          public static readonly string _manhua_shenqi_04_02_001 ="manhua_shenqi_04_02_001";
          public static readonly string _manhua_shenqi_04_02_002 ="manhua_shenqi_04_02_002";
          public static readonly string _manhua_shenqi_04_02_003 ="manhua_shenqi_04_02_003";
          public static readonly string _manhua_shenqi_04_02_004_Sex_0 ="manhua_shenqi_04_02_004_Sex_0";
          public static readonly string _manhua_shenqi_04_02_004_Sex_1 ="manhua_shenqi_04_02_004_Sex_1";
          public static readonly string _manhua_shenqi_04_02_005 ="manhua_shenqi_04_02_005";
          public static readonly string _manhua_shenqi_04_03_001 ="manhua_shenqi_04_03_001";
          public static readonly string _manhua_shenqi_04_03_002 ="manhua_shenqi_04_03_002";
          public static readonly string _manhua_shenqi_04_03_003 ="manhua_shenqi_04_03_003";
          public static readonly string _manhua_shenqi_04_03_004 ="manhua_shenqi_04_03_004";
          public static readonly string _manhua_shenqi_04_03_006 ="manhua_shenqi_04_03_006";
          public static readonly string _manhua_shenqi_04_04_001 ="manhua_shenqi_04_04_001";
          public static readonly string _manhua_shenqi_04_04_002 ="manhua_shenqi_04_04_002";
          public static readonly string _manhua_shenqi_04_04_003 ="manhua_shenqi_04_04_003";
          public static readonly string _manhua_shenqi_04_04_004 ="manhua_shenqi_04_04_004";
          public static readonly string _manhua_shenqi_04_04_005 ="manhua_shenqi_04_04_005";
          public static readonly string _manhua_shenqi_04_05_001 ="manhua_shenqi_04_05_001";
          public static readonly string _manhua_shenqi_04_05_002 ="manhua_shenqi_04_05_002";
          public static readonly string _manhua_shenqi_04_05_003 ="manhua_shenqi_04_05_003";
          public static readonly string _manhua_shenqi_04_05_004 ="manhua_shenqi_04_05_004";
          public static readonly string _manhua_shenqi_04_05_005 ="manhua_shenqi_04_05_005";
          public static readonly string _manhua_shenqi_04_05_006 ="manhua_shenqi_04_05_006";
          public static readonly string _manhua_shenqi_04_06_001 ="manhua_shenqi_04_06_001";
          public static readonly string _manhua_shenqi_04_06_002 ="manhua_shenqi_04_06_002";

        }


        public class MainLineArtifact4_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_shenqi_04_06_003 ="manhua_shenqi_04_06_003";

        }


        public class MainLineBarrageView : UIAtlasSpriteObject
        {
          public static readonly string _button_danmu ="button_danmu";
          public static readonly string _button_danmu_guanbi1 ="button_danmu_guanbi1";
          public static readonly string _button_danmu_guanbi2 ="button_danmu_guanbi2";
          public static readonly string _danmu_bg ="danmu_bg";
          public static readonly string _danmu_shurukuang ="danmu_shurukuang";

        }


        public class MainLineComics1_1 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_01_02bf1 ="manhua_01_02bf1";
          public static readonly string _manhua_01_02bf2 ="manhua_01_02bf2";
          public static readonly string _manhua_01_02bf3 ="manhua_01_02bf3";
          public static readonly string _manhua_01_02bf4 ="manhua_01_02bf4";
          public static readonly string _manhua_01_02bf5 ="manhua_01_02bf5";
          public static readonly string _manhua_01_02bf6 ="manhua_01_02bf6";
          public static readonly string _manhua_01_02guai2 ="manhua_01_02guai2";
          public static readonly string _manhua_01_02guai3 ="manhua_01_02guai3";
          public static readonly string _manhua_01_02guai4 ="manhua_01_02guai4";
          public static readonly string _manhua_01_02guai6 ="manhua_01_02guai6";
          public static readonly string _manhua_01_02huo ="manhua_01_02huo";
          public static readonly string _manhua_01_02wz1 ="manhua_01_02wz1";
          public static readonly string _manhua_01_02wz2 ="manhua_01_02wz2";
          public static readonly string _manhua_01_03 ="manhua_01_03";
          public static readonly string _manhua_01_04bj ="manhua_01_04bj";
          public static readonly string _manhua_01_04bj_xian_0 ="manhua_01_04bj_xian_0";
          public static readonly string _manhua_01_04guai ="manhua_01_04guai";
          public static readonly string _manhua_01_04wz1 ="manhua_01_04wz1";
          public static readonly string _manhua_01_05bj ="manhua_01_05bj";
          public static readonly string _manhua_01_05bj_Sex_0 ="manhua_01_05bj_Sex_0";
          public static readonly string _manhua_01_05bj_Sex_1 ="manhua_01_05bj_Sex_1";
          public static readonly string _manhua_01_05wz ="manhua_01_05wz";
          public static readonly string _manhua_01_06wz ="manhua_01_06wz";
          public static readonly string _manhua_01_07bj ="manhua_01_07bj";
          public static readonly string _manhua_01_07fuwen1 ="manhua_01_07fuwen1";
          public static readonly string _manhua_01_07fuwen2 ="manhua_01_07fuwen2";
          public static readonly string _manhua_01_07rw_y ="manhua_01_07rw_y";
          public static readonly string _manhua_01_07rw_z ="manhua_01_07rw_z";
          public static readonly string _manhua_01_07shenqi1 ="manhua_01_07shenqi1";
          public static readonly string _manhua_01_07shenqi2 ="manhua_01_07shenqi2";
          public static readonly string _manhua_01_07shenqi3 ="manhua_01_07shenqi3";
          public static readonly string _manhua_01_07shenqi4 ="manhua_01_07shenqi4";
          public static readonly string _manhua_01_07shenqi5 ="manhua_01_07shenqi5";
          public static readonly string _manhua_01_07shenqi6 ="manhua_01_07shenqi6";
          public static readonly string _manhua_01_07tex ="manhua_01_07tex";

        }


        public class MainLineComics1_1_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_01_01bj ="manhua_01_01bj";

        }


        public class MainLineComics1_2 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_01_09di1 ="manhua_01_09di1";
          public static readonly string _manhua_01_09di1_Sex_0 ="manhua_01_09di1_Sex_0";
          public static readonly string _manhua_01_09di1_Sex_1 ="manhua_01_09di1_Sex_1";
          public static readonly string _manhua_01_09di1_xian ="manhua_01_09di1_xian";
          public static readonly string _manhua_01_09di2 ="manhua_01_09di2";
          public static readonly string _manhua_01_09di2_Sex_0 ="manhua_01_09di2_Sex_0";
          public static readonly string _manhua_01_09di2_Sex_1 ="manhua_01_09di2_Sex_1";
          public static readonly string _manhua_01_09di3 ="manhua_01_09di3";
          public static readonly string _manhua_01_09di3xian ="manhua_01_09di3xian";
          public static readonly string _manhua_01_09di4_Sex_0 ="manhua_01_09di4_Sex_0";
          public static readonly string _manhua_01_09di4_Sex_1 ="manhua_01_09di4_Sex_1";
          public static readonly string _manhua_01_09hb1 ="manhua_01_09hb1";
          public static readonly string _manhua_01_09hb2 ="manhua_01_09hb2";
          public static readonly string _manhua_01_09wz ="manhua_01_09wz";
          public static readonly string _manhua_01_09yan1_Sex_0 ="manhua_01_09yan1_Sex_0";
          public static readonly string _manhua_01_09yan1_Sex_1 ="manhua_01_09yan1_Sex_1";
          public static readonly string _manhua_01_09yan2_Sex_0 ="manhua_01_09yan2_Sex_0";
          public static readonly string _manhua_01_09yan2_Sex_1 ="manhua_01_09yan2_Sex_1";

        }


        public class MainLineComics2_1 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_02_01bj2 ="manhua_02_01bj2";
          public static readonly string _manhua_02_01taizi ="manhua_02_01taizi";
          public static readonly string _manhua_02_01zhuzi ="manhua_02_01zhuzi";
          public static readonly string _manhua_02_01_zi ="manhua_02_01_zi";
          public static readonly string _manhua_02_02di ="manhua_02_02di";
          public static readonly string _manhua_02_02jingang ="manhua_02_02jingang";
          public static readonly string _manhua_02_02mask ="manhua_02_02mask";
          public static readonly string _manhua_02_02shan ="manhua_02_02shan";
          public static readonly string _manhua_02_02shibing ="manhua_02_02shibing";
          public static readonly string _manhua_02_02shu ="manhua_02_02shu";
          public static readonly string _manhua_02_02xian ="manhua_02_02xian";
          public static readonly string _manhua_02_02zi ="manhua_02_02zi";
          public static readonly string _manhua_02_03di ="manhua_02_03di";
          public static readonly string _manhua_02_03jingang ="manhua_02_03jingang";
          public static readonly string _manhua_02_03k ="manhua_02_03k";
          public static readonly string _manhua_02_03weibin1 ="manhua_02_03weibin1";
          public static readonly string _manhua_02_03weibin2 ="manhua_02_03weibin2";
          public static readonly string _manhua_02_03zi ="manhua_02_03zi";
          public static readonly string _manhua_02_04di ="manhua_02_04di";
          public static readonly string _manhua_02_04jingang ="manhua_02_04jingang";
          public static readonly string _manhua_02_04kuang ="manhua_02_04kuang";

        }


        public class MainLineComics2_2 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_02_05cy1 ="manhua_02_05cy1";
          public static readonly string _manhua_02_05di ="manhua_02_05di";
          public static readonly string _manhua_02_05dik ="manhua_02_05dik";
          public static readonly string _manhua_02_06di_Sex_0 ="manhua_02_06di_Sex_0";
          public static readonly string _manhua_02_06di_Sex_1 ="manhua_02_06di_Sex_1";
          public static readonly string _manhua_02_06zi ="manhua_02_06zi";
          public static readonly string _manhua_02_07di ="manhua_02_07di";
          public static readonly string _manhua_02_07jiao ="manhua_02_07jiao";
          public static readonly string _manhua_02_07k ="manhua_02_07k";
          public static readonly string _manhua_02_07weibing ="manhua_02_07weibing";
          public static readonly string _manhua_02_07xk ="manhua_02_07xk";
          public static readonly string _manhua_02_07z ="manhua_02_07z";
          public static readonly string _manhua_02_08di ="manhua_02_08di";
          public static readonly string _manhua_02_08jian1 ="manhua_02_08jian1";
          public static readonly string _manhua_02_09di ="manhua_02_09di";
          public static readonly string _manhua_02_09ren_Sex_0 ="manhua_02_09ren_Sex_0";
          public static readonly string _manhua_02_09ren_Sex_1 ="manhua_02_09ren_Sex_1";
          public static readonly string _manhua_02_09zi ="manhua_02_09zi";

        }


        public class MainLineComics2_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_02_01bj ="manhua_02_01bj";

        }


        public class MainLineComics3_1 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_03_05guang ="manhua_03_05guang";
          public static readonly string _manhua_03_05qunzong1 ="manhua_03_05qunzong1";
          public static readonly string _manhua_03_05qunzong2 ="manhua_03_05qunzong2";
          public static readonly string _manhua_03_05qunzong3 ="manhua_03_05qunzong3";
          public static readonly string _manhua_03_05shitai ="manhua_03_05shitai";
          public static readonly string _manhua_03_05wenzi1 ="manhua_03_05wenzi1";
          public static readonly string _manhua_03_05wenzi2 ="manhua_03_05wenzi2";
          public static readonly string _manhua_03_05wenzi3 ="manhua_03_05wenzi3";
          public static readonly string _manhua_03_05wenzi4 ="manhua_03_05wenzi4";
          public static readonly string _manhua_03_06ditu ="manhua_03_06ditu";
          public static readonly string _manhua_03_06guang ="manhua_03_06guang";
          public static readonly string _manhua_03_06renwu1 ="manhua_03_06renwu1";
          public static readonly string _manhua_03_06renwu2 ="manhua_03_06renwu2";
          public static readonly string _manhua_03_06renwu3 ="manhua_03_06renwu3";
          public static readonly string _manhua_03_06xian ="manhua_03_06xian";

        }


        public class MainLineComics3_1_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_03_05ditu ="manhua_03_05ditu";

        }


        public class MainLineComics3_2 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_03_02ji ="manhua_03_02ji";
          public static readonly string _manhua_03_02qianshu ="manhua_03_02qianshu";
          public static readonly string _manhua_03_02shitouren ="manhua_03_02shitouren";
          public static readonly string _manhua_03_02shuren ="manhua_03_02shuren";
          public static readonly string _manhua_03_02tengman ="manhua_03_02tengman";
          public static readonly string _manhua_03_02tengman1 ="manhua_03_02tengman1";
          public static readonly string _manhua_03_02tm ="manhua_03_02tm";
          public static readonly string _manhua_03_02tm2 ="manhua_03_02tm2";
          public static readonly string _manhua_03_02xiaoguai ="manhua_03_02xiaoguai";
          public static readonly string _manhua_03_02xiaoguai1 ="manhua_03_02xiaoguai1";
          public static readonly string _manhua_03_03heimu ="manhua_03_03heimu";

        }


        public class MainLineComics3_2_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_03_02bj ="manhua_03_02bj";
          public static readonly string _manhua_03_03ditu ="manhua_03_03ditu";

        }


        public class MainLineComics4_1 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_04_01_01_001 ="manhua_04_01_01_001";
          public static readonly string _manhua_04_01_01_002 ="manhua_04_01_01_002";
          public static readonly string _manhua_04_01_01_003 ="manhua_04_01_01_003";
          public static readonly string _manhua_04_01_01_004 ="manhua_04_01_01_004";
          public static readonly string _manhua_04_01_01_005 ="manhua_04_01_01_005";
          public static readonly string _manhua_04_01_01_006 ="manhua_04_01_01_006";
          public static readonly string _manhua_04_01_01_007 ="manhua_04_01_01_007";
          public static readonly string _manhua_04_01_01_008 ="manhua_04_01_01_008";
          public static readonly string _manhua_04_01_01_009 ="manhua_04_01_01_009";
          public static readonly string _manhua_04_01_01_010 ="manhua_04_01_01_010";
          public static readonly string _manhua_04_01_01_011 ="manhua_04_01_01_011";
          public static readonly string _manhua_04_01_01_012 ="manhua_04_01_01_012";
          public static readonly string _manhua_04_01_01_013 ="manhua_04_01_01_013";
          public static readonly string _manhua_04_01_01_014 ="manhua_04_01_01_014";
          public static readonly string _manhua_04_01_01_015 ="manhua_04_01_01_015";
          public static readonly string _manhua_04_01_01_016 ="manhua_04_01_01_016";
          public static readonly string _manhua_04_01_01_017 ="manhua_04_01_01_017";
          public static readonly string _manhua_04_01_01_018 ="manhua_04_01_01_018";
          public static readonly string _manhua_04_01_01_019 ="manhua_04_01_01_019";
          public static readonly string _manhua_04_01_01_020 ="manhua_04_01_01_020";
          public static readonly string _manhua_04_01_01_021 ="manhua_04_01_01_021";
          public static readonly string _manhua_04_01_01_022 ="manhua_04_01_01_022";
          public static readonly string _manhua_04_01_02_001 ="manhua_04_01_02_001";
          public static readonly string _manhua_04_01_02_002 ="manhua_04_01_02_002";
          public static readonly string _manhua_04_01_02_003 ="manhua_04_01_02_003";
          public static readonly string _manhua_04_01_02_004 ="manhua_04_01_02_004";
          public static readonly string _manhua_04_01_02_005 ="manhua_04_01_02_005";
          public static readonly string _manhua_04_01_02_006 ="manhua_04_01_02_006";
          public static readonly string _manhua_04_01_02_007 ="manhua_04_01_02_007";
          public static readonly string _manhua_04_01_02_008 ="manhua_04_01_02_008";
          public static readonly string _manhua_04_01_02_009 ="manhua_04_01_02_009";
          public static readonly string _manhua_04_01_02_010 ="manhua_04_01_02_010";
          public static readonly string _manhua_04_01_02_011 ="manhua_04_01_02_011";
          public static readonly string _manhua_04_01_02_012 ="manhua_04_01_02_012";
          public static readonly string _manhua_04_01_02_013 ="manhua_04_01_02_013";
          public static readonly string _manhua_04_01_02_014 ="manhua_04_01_02_014";
          public static readonly string _manhua_04_01_02_015 ="manhua_04_01_02_015";
          public static readonly string _manhua_04_01_03_001 ="manhua_04_01_03_001";
          public static readonly string _manhua_04_01_03_002 ="manhua_04_01_03_002";
          public static readonly string _manhua_04_01_03_003 ="manhua_04_01_03_003";
          public static readonly string _manhua_04_01_03_004 ="manhua_04_01_03_004";
          public static readonly string _manhua_04_01_04_001 ="manhua_04_01_04_001";
          public static readonly string _manhua_04_01_04_002 ="manhua_04_01_04_002";
          public static readonly string _manhua_04_01_04_003 ="manhua_04_01_04_003";
          public static readonly string _manhua_04_01_04_004 ="manhua_04_01_04_004";

        }


        public class MainLineComics4_1_NA : UIAtlasSpriteObject
        {

        }


        public class MainLineComics4_2 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_04_02_01_001 ="manhua_04_02_01_001";
          public static readonly string _manhua_04_02_01_002 ="manhua_04_02_01_002";
          public static readonly string _manhua_04_02_01_003 ="manhua_04_02_01_003";
          public static readonly string _manhua_04_02_01_004 ="manhua_04_02_01_004";
          public static readonly string _manhua_04_02_01_005 ="manhua_04_02_01_005";
          public static readonly string _manhua_04_02_01_006 ="manhua_04_02_01_006";
          public static readonly string _manhua_04_02_01_007 ="manhua_04_02_01_007";
          public static readonly string _manhua_04_02_01_008 ="manhua_04_02_01_008";
          public static readonly string _manhua_04_02_01_009 ="manhua_04_02_01_009";
          public static readonly string _manhua_04_02_01_010 ="manhua_04_02_01_010";
          public static readonly string _manhua_04_02_01_011 ="manhua_04_02_01_011";
          public static readonly string _manhua_04_02_01_012 ="manhua_04_02_01_012";
          public static readonly string _manhua_04_02_01_013 ="manhua_04_02_01_013";
          public static readonly string _manhua_04_02_01_014 ="manhua_04_02_01_014";
          public static readonly string _manhua_04_02_02_001 ="manhua_04_02_02_001";
          public static readonly string _manhua_04_02_02_002 ="manhua_04_02_02_002";
          public static readonly string _manhua_04_02_02_003 ="manhua_04_02_02_003";
          public static readonly string _manhua_04_02_02_004 ="manhua_04_02_02_004";
          public static readonly string _manhua_04_02_02_005 ="manhua_04_02_02_005";
          public static readonly string _manhua_04_02_02_006 ="manhua_04_02_02_006";
          public static readonly string _manhua_04_02_02_007 ="manhua_04_02_02_007";
          public static readonly string _manhua_04_02_03_001 ="manhua_04_02_03_001";
          public static readonly string _manhua_04_02_03_002 ="manhua_04_02_03_002";
          public static readonly string _manhua_04_02_03_003 ="manhua_04_02_03_003";
          public static readonly string _manhua_04_02_03_004 ="manhua_04_02_03_004";
          public static readonly string _manhua_04_02_03_005 ="manhua_04_02_03_005";
          public static readonly string _manhua_04_02_03_006 ="manhua_04_02_03_006";
          public static readonly string _manhua_04_02_03_007 ="manhua_04_02_03_007";
          public static readonly string _manhua_04_02_03_008 ="manhua_04_02_03_008";
          public static readonly string _manhua_04_02_03_009 ="manhua_04_02_03_009";
          public static readonly string _manhua_04_02_03_010 ="manhua_04_02_03_010";
          public static readonly string _manhua_04_02_03_011 ="manhua_04_02_03_011";
          public static readonly string _manhua_04_02_03_012 ="manhua_04_02_03_012";
          public static readonly string _manhua_04_02_03_013 ="manhua_04_02_03_013";
          public static readonly string _manhua_04_02_03_014 ="manhua_04_02_03_014";
          public static readonly string _manhua_04_02_03_015 ="manhua_04_02_03_015";
          public static readonly string _manhua_04_02_03_016 ="manhua_04_02_03_016";
          public static readonly string _manhua_04_02_04_001 ="manhua_04_02_04_001";
          public static readonly string _manhua_04_02_04_002 ="manhua_04_02_04_002";
          public static readonly string _manhua_04_02_04_003 ="manhua_04_02_04_003";
          public static readonly string _manhua_04_02_04_004 ="manhua_04_02_04_004";
          public static readonly string _manhua_04_02_04_005 ="manhua_04_02_04_005";
          public static readonly string _manhua_04_02_04_006 ="manhua_04_02_04_006";
          public static readonly string _manhua_04_02_04_007 ="manhua_04_02_04_007";
          public static readonly string _manhua_04_02_04_008 ="manhua_04_02_04_008";
          public static readonly string _manhua_04_02_04_009 ="manhua_04_02_04_009";
          public static readonly string _manhua_04_02_04_010 ="manhua_04_02_04_010";
          public static readonly string _manhua_04_02_04_011 ="manhua_04_02_04_011";
          public static readonly string _manhua_04_02_04_012 ="manhua_04_02_04_012";
          public static readonly string _manhua_04_02_04_013 ="manhua_04_02_04_013";
          public static readonly string _manhua_04_02_04_014 ="manhua_04_02_04_014";
          public static readonly string _manhua_04_02_04_015 ="manhua_04_02_04_015";
          public static readonly string _manhua_04_02_04_016 ="manhua_04_02_04_016";
          public static readonly string _manhua_04_02_04_017 ="manhua_04_02_04_017";
          public static readonly string _manhua_04_02_04_018 ="manhua_04_02_04_018";
          public static readonly string _manhua_04_02_04_019 ="manhua_04_02_04_019";
          public static readonly string _manhua_04_02_04_020 ="manhua_04_02_04_020";
          public static readonly string _manhua_04_02_05_001 ="manhua_04_02_05_001";
          public static readonly string _manhua_04_02_05_002 ="manhua_04_02_05_002";
          public static readonly string _manhua_04_02_05_003 ="manhua_04_02_05_003";
          public static readonly string _manhua_04_02_05_004 ="manhua_04_02_05_004";
          public static readonly string _manhua_04_02_05_005 ="manhua_04_02_05_005";
          public static readonly string _manhua_04_02_05_006 ="manhua_04_02_05_006";

        }


        public class MainLineComics4_2_NA : UIAtlasSpriteObject
        {

        }


        public class MainLineComics5_1 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_05_01_01_001 ="manhua_05_01_01_001";
          public static readonly string _manhua_05_01_01_002 ="manhua_05_01_01_002";
          public static readonly string _manhua_05_01_01_003 ="manhua_05_01_01_003";
          public static readonly string _manhua_05_01_01_004 ="manhua_05_01_01_004";
          public static readonly string _manhua_05_01_01_005 ="manhua_05_01_01_005";
          public static readonly string _manhua_05_01_01_006 ="manhua_05_01_01_006";
          public static readonly string _manhua_05_01_02_001 ="manhua_05_01_02_001";
          public static readonly string _manhua_05_01_02_002 ="manhua_05_01_02_002";
          public static readonly string _manhua_05_01_02_003 ="manhua_05_01_02_003";
          public static readonly string _manhua_05_01_03_001 ="manhua_05_01_03_001";
          public static readonly string _manhua_05_01_03_002 ="manhua_05_01_03_002";
          public static readonly string _manhua_05_01_03_003 ="manhua_05_01_03_003";
          public static readonly string _manhua_05_01_03_004 ="manhua_05_01_03_004";
          public static readonly string _manhua_05_01_03_005 ="manhua_05_01_03_005";
          public static readonly string _manhua_05_01_03_006 ="manhua_05_01_03_006";
          public static readonly string _manhua_05_01_03_007 ="manhua_05_01_03_007";
          public static readonly string _manhua_05_01_03_008 ="manhua_05_01_03_008";
          public static readonly string _manhua_05_01_04_001 ="manhua_05_01_04_001";
          public static readonly string _manhua_05_01_04_002 ="manhua_05_01_04_002";
          public static readonly string _manhua_05_01_04_003 ="manhua_05_01_04_003";
          public static readonly string _manhua_05_01_04_004 ="manhua_05_01_04_004";
          public static readonly string _manhua_05_01_04_005 ="manhua_05_01_04_005";
          public static readonly string _manhua_05_01_04_006 ="manhua_05_01_04_006";
          public static readonly string _manhua_05_01_04_007 ="manhua_05_01_04_007";
          public static readonly string _manhua_05_01_04_008 ="manhua_05_01_04_008";
          public static readonly string _manhua_05_01_04_009 ="manhua_05_01_04_009";
          public static readonly string _manhua_05_01_04_010 ="manhua_05_01_04_010";
          public static readonly string _manhua_05_01_04_011 ="manhua_05_01_04_011";
          public static readonly string _manhua_05_01_05_001 ="manhua_05_01_05_001";
          public static readonly string _manhua_05_01_05_002 ="manhua_05_01_05_002";
          public static readonly string _manhua_05_01_05_003 ="manhua_05_01_05_003";
          public static readonly string _manhua_05_01_06_001 ="manhua_05_01_06_001";
          public static readonly string _manhua_05_01_06_002 ="manhua_05_01_06_002";
          public static readonly string _manhua_05_01_06_003 ="manhua_05_01_06_003";
          public static readonly string _manhua_05_01_06_004 ="manhua_05_01_06_004";
          public static readonly string _manhua_05_01_06_005 ="manhua_05_01_06_005";
          public static readonly string _manhua_05_01_06_006 ="manhua_05_01_06_006";
          public static readonly string _manhua_05_01_06_007 ="manhua_05_01_06_007";
          public static readonly string _manhua_05_01_06_009 ="manhua_05_01_06_009";

        }


        public class MainLineComics5_1_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_05_01_06_008 ="manhua_05_01_06_008";

        }


        public class MainLineComics5_2 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_05_02_01_001 ="manhua_05_02_01_001";
          public static readonly string _manhua_05_02_01_002 ="manhua_05_02_01_002";
          public static readonly string _manhua_05_02_01_003 ="manhua_05_02_01_003";
          public static readonly string _manhua_05_02_01_004 ="manhua_05_02_01_004";
          public static readonly string _manhua_05_02_01_005 ="manhua_05_02_01_005";
          public static readonly string _manhua_05_02_02_001 ="manhua_05_02_02_001";
          public static readonly string _manhua_05_02_02_002 ="manhua_05_02_02_002";
          public static readonly string _manhua_05_02_02_003 ="manhua_05_02_02_003";
          public static readonly string _manhua_05_02_02_004 ="manhua_05_02_02_004";
          public static readonly string _manhua_05_02_03_001 ="manhua_05_02_03_001";
          public static readonly string _manhua_05_02_03_002 ="manhua_05_02_03_002";
          public static readonly string _manhua_05_02_03_003 ="manhua_05_02_03_003";
          public static readonly string _manhua_05_02_03_004 ="manhua_05_02_03_004";
          public static readonly string _manhua_05_02_03_005 ="manhua_05_02_03_005";
          public static readonly string _manhua_05_02_04_001 ="manhua_05_02_04_001";
          public static readonly string _manhua_05_02_04_002 ="manhua_05_02_04_002";
          public static readonly string _manhua_05_02_04_003 ="manhua_05_02_04_003";
          public static readonly string _manhua_05_02_04_004 ="manhua_05_02_04_004";
          public static readonly string _manhua_05_02_04_005 ="manhua_05_02_04_005";
          public static readonly string _manhua_05_02_04_006 ="manhua_05_02_04_006";
          public static readonly string _manhua_05_02_05_001 ="manhua_05_02_05_001";
          public static readonly string _manhua_05_02_05_002 ="manhua_05_02_05_002";
          public static readonly string _manhua_05_02_05_003 ="manhua_05_02_05_003";
          public static readonly string _manhua_05_02_05_004 ="manhua_05_02_05_004";
          public static readonly string _manhua_05_02_05_005 ="manhua_05_02_05_005";
          public static readonly string _manhua_05_02_06_001 ="manhua_05_02_06_001";
          public static readonly string _manhua_05_02_06_002 ="manhua_05_02_06_002";
          public static readonly string _manhua_05_02_06_003 ="manhua_05_02_06_003";
          public static readonly string _manhua_05_02_06_004 ="manhua_05_02_06_004";
          public static readonly string _manhua_05_02_06_005 ="manhua_05_02_06_005";
          public static readonly string _manhua_05_02_06_006 ="manhua_05_02_06_006";

        }


        public class MainLineComics5_2_NA : UIAtlasSpriteObject
        {

        }


        public class MainLineComics6_1 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_06_00fz ="manhua_06_00fz";
          public static readonly string _manhua_06_00gx1 ="manhua_06_00gx1";
          public static readonly string _manhua_06_00gx2 ="manhua_06_00gx2";
          public static readonly string _manhua_06_00lr ="manhua_06_00lr";
          public static readonly string _manhua_06_00qz ="manhua_06_00qz";
          public static readonly string _manhua_06_00ty ="manhua_06_00ty";
          public static readonly string _manhua_06_00tz ="manhua_06_00tz";
          public static readonly string _manhua_06_00yun ="manhua_06_00yun";
          public static readonly string _manhua_06_00zcr ="manhua_06_00zcr";
          public static readonly string _manhua_06_01ditu ="manhua_06_01ditu";
          public static readonly string _manhua_06_01k ="manhua_06_01k";
          public static readonly string _manhua_06_01wenzi1 ="manhua_06_01wenzi1";
          public static readonly string _manhua_06_02dittug ="manhua_06_02dittug";
          public static readonly string _manhua_06_02ditu1 ="manhua_06_02ditu1";
          public static readonly string _manhua_06_02dun ="manhua_06_02dun";
          public static readonly string _manhua_06_02k ="manhua_06_02k";
          public static readonly string _manhua_06_02wenzi1 ="manhua_06_02wenzi1";
          public static readonly string _manhua_06_02wenzi2 ="manhua_06_02wenzi2";
          public static readonly string _manhua_06_03dk ="manhua_06_03dk";
          public static readonly string _manhua_06_03dk2 ="manhua_06_03dk2";
          public static readonly string _manhua_06_03gw1 ="manhua_06_03gw1";
          public static readonly string _manhua_06_03gw2 ="manhua_06_03gw2";
          public static readonly string _manhua_06_03gw3 ="manhua_06_03gw3";
          public static readonly string _manhua_06_03paizi1 ="manhua_06_03paizi1";
          public static readonly string _manhua_06_03wz1 ="manhua_06_03wz1";
          public static readonly string _manhua_06_03wz2 ="manhua_06_03wz2";
          public static readonly string _manhua_06_03wz3 ="manhua_06_03wz3";
          public static readonly string _manhua_06_04bjrw ="manhua_06_04bjrw";
          public static readonly string _manhua_06_04dk3 ="manhua_06_04dk3";
          public static readonly string _manhua_06_04dt ="manhua_06_04dt";
          public static readonly string _manhua_06_04rw ="manhua_06_04rw";

        }


        public class MainLineComics6_1_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_06_00bj ="manhua_06_00bj";

        }


        public class MainLineComics6_2 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_06_05dg ="manhua_06_05dg";
          public static readonly string _manhua_06_05zw ="manhua_06_05zw";
          public static readonly string _manhua_06_06bj ="manhua_06_06bj";
          public static readonly string _manhua_06_06k ="manhua_06_06k";
          public static readonly string _manhua_06_06tui ="manhua_06_06tui";
          public static readonly string _manhua_06_07bj ="manhua_06_07bj";
          public static readonly string _manhua_06_07k ="manhua_06_07k";
          public static readonly string _manhua_06_07rw ="manhua_06_07rw";
          public static readonly string _manhua_06_07zi ="manhua_06_07zi";
          public static readonly string _manhua_06_08bj ="manhua_06_08bj";
          public static readonly string _manhua_06_08k ="manhua_06_08k";
          public static readonly string _manhua_06_08rw ="manhua_06_08rw";
          public static readonly string _manhua_06_08zi ="manhua_06_08zi";
          public static readonly string _manhua_06_09k ="manhua_06_09k";
          public static readonly string _manhua_06_09rw ="manhua_06_09rw";
          public static readonly string _manhua_06_09zi ="manhua_06_09zi";
          public static readonly string _manhua_06_10bj ="manhua_06_10bj";
          public static readonly string _manhua_06_10k ="manhua_06_10k";
          public static readonly string _manhua_06_10wz ="manhua_06_10wz";
          public static readonly string _manhua_06_10zw ="manhua_06_10zw";
          public static readonly string _manhua_06_10zz ="manhua_06_10zz";

        }


        public class MainLineComics6_2_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_06_05bj ="manhua_06_05bj";

        }


        public class MainLineComics7_1 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_07_01_01_001 ="manhua_07_01_01_001";
          public static readonly string _manhua_07_01_01_002 ="manhua_07_01_01_002";
          public static readonly string _manhua_07_01_01_003 ="manhua_07_01_01_003";
          public static readonly string _manhua_07_01_01_004 ="manhua_07_01_01_004";
          public static readonly string _manhua_07_01_01_005 ="manhua_07_01_01_005";
          public static readonly string _manhua_07_01_01_006 ="manhua_07_01_01_006";
          public static readonly string _manhua_07_01_01_007 ="manhua_07_01_01_007";
          public static readonly string _manhua_07_01_01_008 ="manhua_07_01_01_008";
          public static readonly string _manhua_07_01_01_009 ="manhua_07_01_01_009";
          public static readonly string _manhua_07_01_01_010 ="manhua_07_01_01_010";
          public static readonly string _manhua_07_01_01_011 ="manhua_07_01_01_011";
          public static readonly string _manhua_07_01_01_012 ="manhua_07_01_01_012";
          public static readonly string _manhua_07_01_01_013 ="manhua_07_01_01_013";
          public static readonly string _manhua_07_01_02_001 ="manhua_07_01_02_001";
          public static readonly string _manhua_07_01_02_002 ="manhua_07_01_02_002";
          public static readonly string _manhua_07_01_02_003 ="manhua_07_01_02_003";
          public static readonly string _manhua_07_01_02_004 ="manhua_07_01_02_004";
          public static readonly string _manhua_07_01_02_005 ="manhua_07_01_02_005";
          public static readonly string _manhua_07_01_02_006 ="manhua_07_01_02_006";
          public static readonly string _manhua_07_01_02_007 ="manhua_07_01_02_007";
          public static readonly string _manhua_07_01_02_008 ="manhua_07_01_02_008";
          public static readonly string _manhua_07_01_03_001 ="manhua_07_01_03_001";
          public static readonly string _manhua_07_01_03_002 ="manhua_07_01_03_002";
          public static readonly string _manhua_07_01_03_003 ="manhua_07_01_03_003";
          public static readonly string _manhua_07_01_03_004 ="manhua_07_01_03_004";
          public static readonly string _manhua_07_01_03_005 ="manhua_07_01_03_005";
          public static readonly string _manhua_07_01_03_006 ="manhua_07_01_03_006";
          public static readonly string _manhua_07_01_03_007 ="manhua_07_01_03_007";
          public static readonly string _manhua_07_01_03_008 ="manhua_07_01_03_008";

        }


        public class MainLineComics7_1_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_07_01_01_014 ="manhua_07_01_01_014";

        }


        public class MainLineComics7_2 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_07_01_03_009 ="manhua_07_01_03_009";
          public static readonly string _manhua_07_01_03_010 ="manhua_07_01_03_010";
          public static readonly string _manhua_07_01_03_011 ="manhua_07_01_03_011";
          public static readonly string _manhua_07_02_01_001 ="manhua_07_02_01_001";
          public static readonly string _manhua_07_02_01_002 ="manhua_07_02_01_002";
          public static readonly string _manhua_07_02_02_001 ="manhua_07_02_02_001";
          public static readonly string _manhua_07_02_02_002 ="manhua_07_02_02_002";
          public static readonly string _manhua_07_02_03_001 ="manhua_07_02_03_001";
          public static readonly string _manhua_07_02_04_001 ="manhua_07_02_04_001";
          public static readonly string _manhua_07_02_04_002_Sex_0 ="manhua_07_02_04_002_Sex_0";
          public static readonly string _manhua_07_02_04_002_Sex_1 ="manhua_07_02_04_002_Sex_1";
          public static readonly string _manhua_07_02_05_001 ="manhua_07_02_05_001";
          public static readonly string _manhua_07_02_05_002_Sex_0 ="manhua_07_02_05_002_Sex_0";
          public static readonly string _manhua_07_02_05_002_Sex_1 ="manhua_07_02_05_002_Sex_1";
          public static readonly string _manhua_07_02_05_003 ="manhua_07_02_05_003";
          public static readonly string _manhua_07_02_05_004 ="manhua_07_02_05_004";
          public static readonly string _manhua_07_02_06_001 ="manhua_07_02_06_001";
          public static readonly string _manhua_07_02_06_002 ="manhua_07_02_06_002";
          public static readonly string _manhua_07_02_06_003 ="manhua_07_02_06_003";
          public static readonly string _manhua_07_02_06_004 ="manhua_07_02_06_004";
          public static readonly string _manhua_07_02_06_005 ="manhua_07_02_06_005";
          public static readonly string _manhua_07_02_06_006 ="manhua_07_02_06_006";

        }


        public class MainLineComics7_2_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_07_02_07_001 ="manhua_07_02_07_001";

        }


        public class MainLineComics8_1 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_08_01_001 ="manhua_08_01_001";
          public static readonly string _manhua_08_01_002 ="manhua_08_01_002";
          public static readonly string _manhua_08_01_003 ="manhua_08_01_003";
          public static readonly string _manhua_08_01_004 ="manhua_08_01_004";
          public static readonly string _manhua_08_01_005 ="manhua_08_01_005";
          public static readonly string _manhua_08_01_006 ="manhua_08_01_006";
          public static readonly string _manhua_08_01_007 ="manhua_08_01_007";
          public static readonly string _manhua_08_01_008_Sex_0 ="manhua_08_01_008_Sex_0";
          public static readonly string _manhua_08_01_008_Sex_1 ="manhua_08_01_008_Sex_1";
          public static readonly string _manhua_08_01_010 ="manhua_08_01_010";
          public static readonly string _manhua_08_01_011 ="manhua_08_01_011";
          public static readonly string _manhua_08_01_012 ="manhua_08_01_012";
          public static readonly string _manhua_08_01_013 ="manhua_08_01_013";
          public static readonly string _manhua_08_01_014 ="manhua_08_01_014";
          public static readonly string _manhua_08_01_015 ="manhua_08_01_015";
          public static readonly string _manhua_08_01_016 ="manhua_08_01_016";
          public static readonly string _manhua_08_01_017 ="manhua_08_01_017";

        }


        public class MainLineComics8_1_NA : UIAtlasSpriteObject
        {

        }


        public class MainLineComics8_2 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_08_01gw1 ="manhua_08_01gw1";
          public static readonly string _manhua_08_01gw2 ="manhua_08_01gw2";
          public static readonly string _manhua_08_01gw3 ="manhua_08_01gw3";
          public static readonly string _manhua_08_02bj ="manhua_08_02bj";
          public static readonly string _manhua_08_02ren ="manhua_08_02ren";
          public static readonly string _manhua_08_02zi ="manhua_08_02zi";
          public static readonly string _manhua_08_03bj ="manhua_08_03bj";
          public static readonly string _manhua_08_03ren_Sex_0 ="manhua_08_03ren_Sex_0";
          public static readonly string _manhua_08_03ren_Sex_1 ="manhua_08_03ren_Sex_1";
          public static readonly string _manhua_08_03zi ="manhua_08_03zi";
          public static readonly string _manhua_08_04bj ="manhua_08_04bj";
          public static readonly string _manhua_08_04guai1 ="manhua_08_04guai1";
          public static readonly string _manhua_08_04guai2 ="manhua_08_04guai2";
          public static readonly string _manhua_08_04ren ="manhua_08_04ren";
          public static readonly string _manhua_08_05bj ="manhua_08_05bj";
          public static readonly string _manhua_08_05cy ="manhua_08_05cy";
          public static readonly string _manhua_08_05cy2 ="manhua_08_05cy2";
          public static readonly string _manhua_08_05jianci ="manhua_08_05jianci";
          public static readonly string _manhua_08_05liang ="manhua_08_05liang";
          public static readonly string _manhua_08_05yun ="manhua_08_05yun";
          public static readonly string _manhua_08_06ren_Sex_1 ="manhua_08_06ren_Sex_1";
          public static readonly string _manhua_08_07shitou ="manhua_08_07shitou";
          public static readonly string _manhua_08_07yun ="manhua_08_07yun";
          public static readonly string _manhua_08_07yun2 ="manhua_08_07yun2";
          public static readonly string _manhua_08_08taizi ="manhua_08_08taizi";
          public static readonly string _manhua_08_08taizi2 ="manhua_08_08taizi2";
          public static readonly string _manhua_08_08taizi3 ="manhua_08_08taizi3";
          public static readonly string _manhua_08_08taizi4 ="manhua_08_08taizi4";
          public static readonly string _manhua_08_08taizi5 ="manhua_08_08taizi5";
          public static readonly string _manhua_08_08taizi6 ="manhua_08_08taizi6";

        }


        public class MainLineComics8_2_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_08_01bj ="manhua_08_01bj";
          public static readonly string _manhua_08_07bj ="manhua_08_07bj";

        }


        public class MainLineComics8_3 : UIAtlasSpriteObject
        {
          public static readonly string _manhua_08_03_002 ="manhua_08_03_002";
          public static readonly string _manhua_08_03_003 ="manhua_08_03_003";
          public static readonly string _manhua_08_03_004 ="manhua_08_03_004";
          public static readonly string _manhua_08_03_005 ="manhua_08_03_005";
          public static readonly string _manhua_08_03_006 ="manhua_08_03_006";
          public static readonly string _manhua_08_03_007 ="manhua_08_03_007";
          public static readonly string _manhua_08_03_008 ="manhua_08_03_008";
          public static readonly string _manhua_08_03_009 ="manhua_08_03_009";
          public static readonly string _manhua_08_03_011 ="manhua_08_03_011";
          public static readonly string _manhua_08_03_012 ="manhua_08_03_012";
          public static readonly string _manhua_08_03_013 ="manhua_08_03_013";
          public static readonly string _manhua_08_03_014 ="manhua_08_03_014";
          public static readonly string _manhua_08_03_015 ="manhua_08_03_015";
          public static readonly string _manhua_08_03_016 ="manhua_08_03_016";
          public static readonly string _manhua_08_03_017 ="manhua_08_03_017";
          public static readonly string _manhua_08_03_018 ="manhua_08_03_018";
          public static readonly string _manhua_08_03_019 ="manhua_08_03_019";

        }


        public class MainLineComics8_3_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhua_08_03_001 ="manhua_08_03_001";
          public static readonly string _manhua_08_03_010 ="manhua_08_03_010";

        }


        public class MainlineDone : UIAtlasSpriteObject
        {
          public static readonly string _czgj_jiesuo_ren_2 ="czgj_jiesuo_ren_2";
          public static readonly string _czgj_tongguanzhuxian ="czgj_tongguanzhuxian";

        }


        public class MainLineEpisodeView : UIAtlasSpriteObject
        {
          public static readonly string _chaqu_adron_jiantou ="chaqu_adron_jiantou";
          public static readonly string _chaqu_adron_shuben ="chaqu_adron_shuben";
          public static readonly string _chaqu_flag_xin ="chaqu_flag_xin";
          public static readonly string _chaqu_frame_info ="chaqu_frame_info";
          public static readonly string _chaqu_frame_juqing ="chaqu_frame_juqing";
          public static readonly string _chaqu_frame_mengban ="chaqu_frame_mengban";
          public static readonly string _chaqu_frame_mengban02 ="chaqu_frame_mengban02";
          public static readonly string _chaqu_frame_title ="chaqu_frame_title";
          public static readonly string _chaqu_icon_juqing ="chaqu_icon_juqing";
          public static readonly string _chaqu_icon_shijian ="chaqu_icon_shijian";
          public static readonly string _chaqu_icon_weizhi ="chaqu_icon_weizhi";
          public static readonly string _chaqu_icon_zhandou ="chaqu_icon_zhandou";
          public static readonly string _chaqu_pic_01 ="chaqu_pic_01";
          public static readonly string _chaqu_pic_02 ="chaqu_pic_02";
          public static readonly string _chaqu_pic_03 ="chaqu_pic_03";
          public static readonly string _chaqu_pic_04 ="chaqu_pic_04";
          public static readonly string _chaqu_pic_05 ="chaqu_pic_05";
          public static readonly string _chaqu_pic_06 ="chaqu_pic_06";
          public static readonly string _chaqu_pic_07 ="chaqu_pic_07";
          public static readonly string _chaqu_pic_08 ="chaqu_pic_08";
          public static readonly string _chaqu_pic_09 ="chaqu_pic_09";
          public static readonly string _chaqu_pic_10 ="chaqu_pic_10";
          public static readonly string _chaqu_xianlu01 ="chaqu_xianlu01";
          public static readonly string _chaqu_xuanzhong_kuang ="chaqu_xuanzhong_kuang";
          public static readonly string _chaqu_xuanzhong_mengban ="chaqu_xuanzhong_mengban";

        }


        public class MainLineEpisodeViewLine2 : UIAtlasSpriteObject
        {
          public static readonly string _chaqu_xianlu02 ="chaqu_xianlu02";
          public static readonly string _chaqu_xianlu03 ="chaqu_xianlu03";
          public static readonly string _chaqu_xianlu04 ="chaqu_xianlu04";
          public static readonly string _chaqu_xianlu05 ="chaqu_xianlu05";
          public static readonly string _chaqu_xianlu06 ="chaqu_xianlu06";
          public static readonly string _chaqu_xianlu07 ="chaqu_xianlu07";
          public static readonly string _chaqu_xianlu08 ="chaqu_xianlu08";

        }


        public class MainLineEpisodeViewLine3 : UIAtlasSpriteObject
        {
          public static readonly string _chaqu_xianlu09 ="chaqu_xianlu09";
          public static readonly string _chaqu_xianlu10 ="chaqu_xianlu10";
          public static readonly string _chaqu_xianlu11 ="chaqu_xianlu11";
          public static readonly string _chaqu_xianlu12 ="chaqu_xianlu12";
          public static readonly string _chaqu_xianlu13 ="chaqu_xianlu13";
          public static readonly string _chaqu_xianlu14 ="chaqu_xianlu14";

        }


        public class MainLineEpisodeViewLine4 : UIAtlasSpriteObject
        {
          public static readonly string _chaqu_xianlu15 ="chaqu_xianlu15";
          public static readonly string _chaqu_xianlu16 ="chaqu_xianlu16";
          public static readonly string _chaqu_xianlu17 ="chaqu_xianlu17";
          public static readonly string _chaqu_xianlu18 ="chaqu_xianlu18";
          public static readonly string _chaqu_xianlu19 ="chaqu_xianlu19";
          public static readonly string _chaqu_xianlu20 ="chaqu_xianlu20";
          public static readonly string _chaqu_xianlu21 ="chaqu_xianlu21";

        }


        public class MainLineEpisodeView_NA : UIAtlasSpriteObject
        {
          public static readonly string _chaqu_bg ="chaqu_bg";
          public static readonly string _chaqu_ditu_bg ="chaqu_ditu_bg";

        }


        public class MainLineKeyNode1_1 : UIAtlasSpriteObject
        {
          public static readonly string _mainline_1_1_1 ="mainline_1_1_1";
          public static readonly string _mainline_1_2_1 ="mainline_1_2_1";
          public static readonly string _mainline_1_3_1 ="mainline_1_3_1";
          public static readonly string _mainline_1_4_1 ="mainline_1_4_1";
          public static readonly string _mainline_1_5_1 ="mainline_1_5_1";
          public static readonly string _mainline_1_5_2 ="mainline_1_5_2";

        }


        public class MainLineKeyNode2_1 : UIAtlasSpriteObject
        {
          public static readonly string _mainline_2_1_1 ="mainline_2_1_1";
          public static readonly string _mainline_2_2_1 ="mainline_2_2_1";
          public static readonly string _mainline_2_3_1 ="mainline_2_3_1";
          public static readonly string _mainline_2_4_1 ="mainline_2_4_1";

        }


        public class MainLineKeyNode3_1 : UIAtlasSpriteObject
        {
          public static readonly string _mainline_3_1_1 ="mainline_3_1_1";
          public static readonly string _mainline_3_2_1 ="mainline_3_2_1";
          public static readonly string _mainline_3_3_1 ="mainline_3_3_1";
          public static readonly string _mainline_3_4_1 ="mainline_3_4_1";
          public static readonly string _mainline_3_5_1 ="mainline_3_5_1";

        }


        public class MainLineKeyNode4_1 : UIAtlasSpriteObject
        {
          public static readonly string _mainline_4_1_1 ="mainline_4_1_1";
          public static readonly string _mainline_4_2_1 ="mainline_4_2_1";
          public static readonly string _mainline_4_3_1 ="mainline_4_3_1";
          public static readonly string _mainline_4_3_2 ="mainline_4_3_2";
          public static readonly string _mainline_4_4_1 ="mainline_4_4_1";

        }


        public class MainLineKeyNode5_1 : UIAtlasSpriteObject
        {
          public static readonly string _mainline_5_1_1 ="mainline_5_1_1";
          public static readonly string _mainline_5_2_1 ="mainline_5_2_1";
          public static readonly string _mainline_5_3_1 ="mainline_5_3_1";
          public static readonly string _mainline_5_4_1 ="mainline_5_4_1";
          public static readonly string _mainline_5_5_1 ="mainline_5_5_1";

        }


        public class MainLineKeyNode6_1 : UIAtlasSpriteObject
        {
          public static readonly string _mainline_6_1_1 ="mainline_6_1_1";
          public static readonly string _mainline_6_2_1 ="mainline_6_2_1";
          public static readonly string _mainline_6_3_1 ="mainline_6_3_1";
          public static readonly string _mainline_6_4_1 ="mainline_6_4_1";

        }


        public class MainLineKeyNode7_1 : UIAtlasSpriteObject
        {
          public static readonly string _mainline_7_1_1 ="mainline_7_1_1";
          public static readonly string _mainline_7_1_2 ="mainline_7_1_2";
          public static readonly string _mainline_7_2_1 ="mainline_7_2_1";
          public static readonly string _mainline_7_3_1 ="mainline_7_3_1";
          public static readonly string _mainline_7_4_1 ="mainline_7_4_1";

        }


        public class MainLineKeyNode8_1 : UIAtlasSpriteObject
        {
          public static readonly string _mainline_8_1_1 ="mainline_8_1_1";
          public static readonly string _mainline_8_2_1 ="mainline_8_2_1";
          public static readonly string _mainline_8_3_1 ="mainline_8_3_1";
          public static readonly string _mainline_8_3_2 ="mainline_8_3_2";
          public static readonly string _mainline_8_3_3 ="mainline_8_3_3";
          public static readonly string _mainline_8_3_4 ="mainline_8_3_4";
          public static readonly string _mainline_8_4_1 ="mainline_8_4_1";
          public static readonly string _mainline_8_5_1 ="mainline_8_5_1";

        }


        public class MainlineMapKeyNode_1 : UIAtlasSpriteObject
        {
          public static readonly string _1_1_diermozai_1 ="1_1_diermozai_1";
          public static readonly string _1_3_xianduruila ="1_3_xianduruila";
          public static readonly string _1_5_2_manhuangjuexing_1 ="1_5_2_manhuangjuexing_1";

        }


        public class MainlineMapKeyNode_2 : UIAtlasSpriteObject
        {
          public static readonly string _2_4_faguanggushu ="2_4_faguanggushu";

        }


        public class MainlineMapKeyNode_3 : UIAtlasSpriteObject
        {
          public static readonly string _3_1_mojingzhicheng_1 ="3_1_mojingzhicheng_1";
          public static readonly string _3_2_xukonghaitan_1 ="3_2_xukonghaitan_1";
          public static readonly string _3_3_linshixinbiao_1 ="3_3_linshixinbiao_1";
          public static readonly string _3_4_shanlingshengshengdian_1 ="3_4_shanlingshengshengdian_1";
          public static readonly string _3_5_jiafeierde_1 ="3_5_jiafeierde_1";

        }


        public class MainlineMapKeyNode_4 : UIAtlasSpriteObject
        {
          public static readonly string _4_2_yunshangchuanshuo ="4_2_yunshangchuanshuo";
          public static readonly string _4_3_zhuifengdeyun_1 ="4_3_zhuifengdeyun_1";
          public static readonly string _4_3_zhuifengzhimi ="4_3_zhuifengzhimi";
          public static readonly string _4_4_maatexianluo ="4_4_maatexianluo";

        }


        public class MainlineMapKeyNode_5 : UIAtlasSpriteObject
        {
          public static readonly string _5_4_monengjubian_1 ="5_4_monengjubian_1";

        }


        public class MainlineMapKeyNode_6 : UIAtlasSpriteObject
        {
          public static readonly string _6_4_miwuzuozhe_1 ="6_4_miwuzuozhe_1";

        }


        public class MainlineMapKeyNode_7 : UIAtlasSpriteObject
        {
          public static readonly string _7_1_1_dongjizhidian_1 ="7_1_1_dongjizhidian_1";
          public static readonly string _7_1_2_kuangxinbuluo_1 ="7_1_2_kuangxinbuluo_1";
          public static readonly string _7_2_xinbiaobengsui_1 ="7_2_xinbiaobengsui_1";
          public static readonly string _7_3_shenlingzhenxiang_1 ="7_3_shenlingzhenxiang_1";

        }


        public class MainlineMapKeyNode_8 : UIAtlasSpriteObject
        {

        }


        public class MainLinePlotTaskView : UIAtlasSpriteObject
        {
          public static readonly string _common_button_xiangqing2 ="common_button_xiangqing2";
          public static readonly string _zxrwxg_tb_1 ="zxrwxg_tb_1";
          public static readonly string _zxrwxg_tb_2 ="zxrwxg_tb_2";
          public static readonly string _zxrwxg_tb_3 ="zxrwxg_tb_3";
          public static readonly string _zxrwxg_tb_4 ="zxrwxg_tb_4";
          public static readonly string _zxrwxg_tb_5 ="zxrwxg_tb_5";
          public static readonly string _zxrwxg_tp_0 ="zxrwxg_tp_0";
          public static readonly string _zxrwxg_tp_1 ="zxrwxg_tp_1";
          public static readonly string _zxrwxg_tp_2 ="zxrwxg_tp_2";
          public static readonly string _zxrw_mask ="zxrw_mask";

        }


        public class MainView : UIAtlasSpriteObject
        {
          public static readonly string _common_dianchi ="common_dianchi";
          public static readonly string _common_dianliang ="common_dianliang";
          public static readonly string _common_icon_baike ="common_icon_baike";
          public static readonly string _common_icon_dafuwong ="common_icon_dafuwong";
          public static readonly string _common_icon_gongxun ="common_icon_gongxun";
          public static readonly string _common_icon_kefu ="common_icon_kefu";
          public static readonly string _common_jianbianzhezhao ="common_jianbianzhezhao";
          public static readonly string _common_xinhao1 ="common_xinhao1";
          public static readonly string _common_xinhao2 ="common_xinhao2";
          public static readonly string _common_xinhao3 ="common_xinhao3";
          public static readonly string _mlddb_rk_tb ="mlddb_rk_tb";
          public static readonly string _mwsl_di_qipao ="mwsl_di_qipao";
          public static readonly string _ui_zjm_bossta_001 ="ui_zjm_bossta_001";
          public static readonly string _ui_zjm_fzq_001 ="ui_zjm_fzq_001";
          public static readonly string _ui_zjm_fzq_002 ="ui_zjm_fzq_002";
          public static readonly string _ui_zjm_fzq_003 ="ui_zjm_fzq_003";
          public static readonly string _ui_zjm_fzq_004 ="ui_zjm_fzq_004";
          public static readonly string _ui_zjm_gh_001 ="ui_zjm_gh_001";
          public static readonly string _ui_zjm_gz2_002 ="ui_zjm_gz2_002";
          public static readonly string _ui_zjm_gz_001 ="ui_zjm_gz_001";
          public static readonly string _ui_zjm_jjc_01 ="ui_zjm_jjc_01";
          public static readonly string _ui_zjm_jtsg_001 ="ui_zjm_jtsg_001";
          public static readonly string _ui_zjm_mf_001 ="ui_zjm_mf_001";
          public static readonly string _ui_zjm_qyzsl_001 ="ui_zjm_qyzsl_001";
          public static readonly string _ui_zjm_qyzsl_002_2 ="ui_zjm_qyzsl_002_2";
          public static readonly string _ui_zjm_qyzsl_003 ="ui_zjm_qyzsl_003";
          public static readonly string _ui_zjm_qyzsl_003_1 ="ui_zjm_qyzsl_003_1";
          public static readonly string _ui_zjm_qyzsl_004 ="ui_zjm_qyzsl_004";
          public static readonly string _ui_zjm_shuijing_001 ="ui_zjm_shuijing_001";
          public static readonly string _ui_zjm_wjx_005 ="ui_zjm_wjx_005";
          public static readonly string _ui_zjm_zy_001 ="ui_zjm_zy_001";
          public static readonly string _wdrq_button_mlfh ="wdrq_button_mlfh";
          public static readonly string _wdrq_di_jiaobiao ="wdrq_di_jiaobiao";
          public static readonly string _wdrq_di_xianshi ="wdrq_di_xianshi";
          public static readonly string _xkbz_icon ="xkbz_icon";
          public static readonly string _zjm_Aren ="zjm_Aren";
          public static readonly string _zjm_beibao ="zjm_beibao";
          public static readonly string _zjm_beizhan ="zjm_beizhan";
          public static readonly string _zjm_button_renwushensuodi ="zjm_button_renwushensuodi";
          public static readonly string _zjm_button_shensuodi_shang ="zjm_button_shensuodi_shang";
          public static readonly string _zjm_button_shensuo_shang ="zjm_button_shensuo_shang";
          public static readonly string _zjm_chongzhi ="zjm_chongzhi";
          public static readonly string _zjm_di ="zjm_di";
          public static readonly string _zjm_di_vip2 ="zjm_di_vip2";
          public static readonly string _zjm_di_wanjiaxinxi ="zjm_di_wanjiaxinxi";
          public static readonly string _zjm_di_wanjiaxinxiy ="zjm_di_wanjiaxinxiy";
          public static readonly string _zjm_di_youshanggongneng ="zjm_di_youshanggongneng";
          public static readonly string _zjm_gongnengdi_1 ="zjm_gongnengdi_1";
          public static readonly string _zjm_gongneng_bosszhan ="zjm_gongneng_bosszhan";
          public static readonly string _zjm_gongneng_chengzhangguiji ="zjm_gongneng_chengzhangguiji";
          public static readonly string _zjm_gongneng_fuli ="zjm_gongneng_fuli";
          public static readonly string _zjm_gongneng_fulihuodong ="zjm_gongneng_fulihuodong";
          public static readonly string _zjm_gongneng_fuwenmizang ="zjm_gongneng_fuwenmizang";
          public static readonly string _zjm_gongneng_hadsdebaoz ="zjm_gongneng_hadsdebaoz";
          public static readonly string _zjm_gongneng_huodong ="zjm_gongneng_huodong";
          public static readonly string _zjm_gongneng_huodong_2 ="zjm_gongneng_huodong_2";
          public static readonly string _zjm_gongneng_jieriboss ="zjm_gongneng_jieriboss";
          public static readonly string _zjm_gongneng_jihuabiao ="zjm_gongneng_jihuabiao";
          public static readonly string _zjm_gongneng_juntuanruqin ="zjm_gongneng_juntuanruqin";
          public static readonly string _zjm_gongneng_kai ="zjm_gongneng_kai";
          public static readonly string _zjm_gongneng_meirichongzhi ="zjm_gongneng_meirichongzhi";
          public static readonly string _zjm_gongneng_miwusenlin ="zjm_gongneng_miwusenlin";
          public static readonly string _zjm_gongneng_mljianglin ="zjm_gongneng_mljianglin";
          public static readonly string _zjm_gongneng_qiandao ="zjm_gongneng_qiandao";
          public static readonly string _zjm_gongneng_qirimubiao ="zjm_gongneng_qirimubiao";
          public static readonly string _zjm_gongneng_shouchong ="zjm_gongneng_shouchong";
          public static readonly string _zjm_gongneng_wakuang ="zjm_gongneng_wakuang";
          public static readonly string _zjm_gongneng_xianshilibao ="zjm_gongneng_xianshilibao";
          public static readonly string _zjm_gongneng_xuyuan ="zjm_gongneng_xuyuan";
          public static readonly string _zjm_gongneng_yueka ="zjm_gongneng_yueka";
          public static readonly string _zjm_gongneng_zaixianjiangli ="zjm_gongneng_zaixianjiangli";
          public static readonly string _zjm_gongneng_zhigoulibao ="zjm_gongneng_zhigoulibao";
          public static readonly string _zjm_haoyou ="zjm_haoyou";
          public static readonly string _zjm_huodongdi ="zjm_huodongdi";
          public static readonly string _zjm_lts ="zjm_lts";
          public static readonly string _zjm_mf ="zjm_mf";
          public static readonly string _zjm_mjkm ="zjm_mjkm";
          public static readonly string _zjm_mjkm1 ="zjm_mjkm1";
          public static readonly string _zjm_mjkm2 ="zjm_mjkm2";
          public static readonly string _zjm_mjts ="zjm_mjts";
          public static readonly string _zjm_mwsl ="zjm_mwsl";
          public static readonly string _zjm_qian ="zjm_qian";
          public static readonly string _zjm_qian2 ="zjm_qian2";
          public static readonly string _zjm_qianshu ="zjm_qianshu";
          public static readonly string _zjm_qyzsl ="zjm_qyzsl";
          public static readonly string _zjm_renwu_1 ="zjm_renwu_1";
          public static readonly string _zjm_ryq1 ="zjm_ryq1";
          public static readonly string _zjm_ryq2 ="zjm_ryq2";
          public static readonly string _zjm_ryzl ="zjm_ryzl";
          public static readonly string _zjm_ryzl_glow ="zjm_ryzl_glow";
          public static readonly string _zjm_sd ="zjm_sd";
          public static readonly string _zjm_shenqi ="zjm_shenqi";
          public static readonly string _zjm_tujian ="zjm_tujian";
          public static readonly string _zjm_wanfaming ="zjm_wanfaming";
          public static readonly string _zjm_wjjt ="zjm_wjjt";
          public static readonly string _zjm_xinxi ="zjm_xinxi";
          public static readonly string _zjm_xinxi_jinyanjindu ="zjm_xinxi_jinyanjindu";
          public static readonly string _zjm_xkt ="zjm_xkt";
          public static readonly string _zjm_xljjc ="zjm_xljjc";
          public static readonly string _zjm_xly ="zjm_xly";
          public static readonly string _zjm_xsdt ="zjm_xsdt";
          public static readonly string _zjm_ygjt ="zjm_ygjt";
          public static readonly string _zjm_yjbs ="zjm_yjbs";
          public static readonly string _zjm_youjian ="zjm_youjian";
          public static readonly string _zjm_yqsl ="zjm_yqsl";
          public static readonly string _zjm_zhanyi ="zjm_zhanyi";
          public static readonly string _zjm_zhfz ="zjm_zhfz";
          public static readonly string _zjm_zhong ="zjm_zhong";
          public static readonly string _zjm_zhong2 ="zjm_zhong2";

        }


        public class Manhuangshuxing_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhuangshuxing_bg ="manhuangshuxing_bg";

        }


        public class Manhuangzhanshi_NA : UIAtlasSpriteObject
        {
          public static readonly string _manhuangzhanshi_bg ="manhuangzhanshi_bg";

        }


        public class MapMainView : UIAtlasSpriteObject
        {
          public static readonly string _di ="di";
          public static readonly string _fazhezhiyuan ="fazhezhiyuan";
          public static readonly string _jinglingzhigong ="jinglingzhigong";
          public static readonly string _leishengzhicui ="leishengzhicui";
          public static readonly string _mingyunzhiqing ="mingyunzhiqing";
          public static readonly string _tj_icon_lianjie ="tj_icon_lianjie";
          public static readonly string _tj_icon_lianjie2 ="tj_icon_lianjie2";
          public static readonly string _tj_icon_shenqi ="tj_icon_shenqi";
          public static readonly string _tj_icon_shenqi2 ="tj_icon_shenqi2";
          public static readonly string _tujian_anyingzhizhu ="tujian_anyingzhizhu";
          public static readonly string _tujian_baqidashe ="tujian_baqidashe";
          public static readonly string _tujian_beiximosi ="tujian_beiximosi";
          public static readonly string _tujian_bg_1 ="tujian_bg_1";
          public static readonly string _tujian_bg_10 ="tujian_bg_10";
          public static readonly string _tujian_bg_11 ="tujian_bg_11";
          public static readonly string _tujian_bg_2 ="tujian_bg_2";
          public static readonly string _tujian_bg_3 ="tujian_bg_3";
          public static readonly string _tujian_bg_4 ="tujian_bg_4";
          public static readonly string _tujian_bg_5 ="tujian_bg_5";
          public static readonly string _tujian_bg_6 ="tujian_bg_6";
          public static readonly string _tujian_bg_7 ="tujian_bg_7";
          public static readonly string _tujian_bg_8 ="tujian_bg_8";
          public static readonly string _tujian_bg_9 ="tujian_bg_9";
          public static readonly string _tujian_bg_mingzi ="tujian_bg_mingzi";
          public static readonly string _tujian_bujikuang ="tujian_bujikuang";
          public static readonly string _tujian_cangshizhiguang ="tujian_cangshizhiguang";
          public static readonly string _tujian_dayuanwang ="tujian_dayuanwang";
          public static readonly string _tujian_jingang ="tujian_jingang";
          public static readonly string _tujian_jiuwei ="tujian_jiuwei";
          public static readonly string _tujian_jueduilingdu ="tujian_jueduilingdu";
          public static readonly string _tujian_lianjie_suo ="tujian_lianjie_suo";
          public static readonly string _tujian_linghunshougezhe ="tujian_linghunshougezhe";
          public static readonly string _tujian_meidusha ="tujian_meidusha";
          public static readonly string _tujian_mojiehua ="tujian_mojiehua";
          public static readonly string _tujian_munaiyi ="tujian_munaiyi";
          public static readonly string _tujian_sairen ="tujian_sairen";
          public static readonly string _tujian_shuangjuren ="tujian_shuangjuren";
          public static readonly string _tujian_waerjili ="tujian_waerjili";
          public static readonly string _tujian_weier ="tujian_weier";
          public static readonly string _tujian_weiweian ="tujian_weiweian";
          public static readonly string _tujian_wutouqishi ="tujian_wutouqishi";
          public static readonly string _tujian_xianxuenvwang ="tujian_xianxuenvwang";
          public static readonly string _tujian_xintian ="tujian_xintian";
          public static readonly string _tujian_xiwangmu ="tujian_xiwangmu";
          public static readonly string _tujian_yongshengzhiyan ="tujian_yongshengzhiyan";
          public static readonly string _tujian_zhulong ="tujian_zhulong";
          public static readonly string _tujian_ziranzhizhu ="tujian_ziranzhizhu";
          public static readonly string _zhanshenzhidun ="zhanshenzhidun";
          public static readonly string _zhiranzhizhu ="zhiranzhizhu";

        }


        public class MinecraftTipView : UIAtlasSpriteObject
        {
          public static readonly string _icon_chanchuzhufu ="icon_chanchuzhufu";
          public static readonly string _icon_jiasuzhufu ="icon_jiasuzhufu";
          public static readonly string _icon_kuangqujingyan ="icon_kuangqujingyan";
          public static readonly string _mine0 ="mine0";
          public static readonly string _mine1_0 ="mine1_0";
          public static readonly string _mine1_1 ="mine1_1";
          public static readonly string _mine1_2 ="mine1_2";
          public static readonly string _mine1_3 ="mine1_3";
          public static readonly string _mine1_4 ="mine1_4";
          public static readonly string _mine1_5 ="mine1_5";
          public static readonly string _mine1_6 ="mine1_6";
          public static readonly string _mine2_0 ="mine2_0";
          public static readonly string _mine2_1 ="mine2_1";
          public static readonly string _mine2_2 ="mine2_2";
          public static readonly string _mine2_3 ="mine2_3";
          public static readonly string _mine2_4 ="mine2_4";
          public static readonly string _mine2_5 ="mine2_5";
          public static readonly string _mine2_6 ="mine2_6";
          public static readonly string _mine3_0 ="mine3_0";
          public static readonly string _mine3_1 ="mine3_1";
          public static readonly string _mine3_2 ="mine3_2";
          public static readonly string _mine3_3 ="mine3_3";
          public static readonly string _mine3_4 ="mine3_4";
          public static readonly string _mine3_5 ="mine3_5";
          public static readonly string _mine3_6 ="mine3_6";
          public static readonly string _mine4 ="mine4";

        }


        public class MinecraftView : UIAtlasSpriteObject
        {
          public static readonly string _common_di_biananzhezhao ="common_di_biananzhezhao";
          public static readonly string _kqzd_di ="kqzd_di";
          public static readonly string _kqzd_di_kuangming ="kqzd_di_kuangming";
          public static readonly string _kqzd_di_shuangbeiguan ="kqzd_di_shuangbeiguan";
          public static readonly string _kqzd_di_shuangbeikai ="kqzd_di_shuangbeikai";
          public static readonly string _kqzd_di_tiaozhantishi ="kqzd_di_tiaozhantishi";
          public static readonly string _kqzd_di_xuetiaodi ="kqzd_di_xuetiaodi";
          public static readonly string _kqzd_icon_di ="kqzd_icon_di";
          public static readonly string _kqzd_icon_jinrichanchu ="kqzd_icon_jinrichanchu";
          public static readonly string _kqzd_icon_kelingjiang ="kqzd_icon_kelingjiang";
          public static readonly string _kqzd_icon_zhandouzhong ="kqzd_icon_zhandouzhong";
          public static readonly string _kqzd_icon_zhuzhenduiwu ="kqzd_icon_zhuzhenduiwu";
          public static readonly string _kqzd_jindu ="kqzd_jindu";
          public static readonly string _kqzd_jindudi ="kqzd_jindudi";
          public static readonly string _kqzd_kuangkuang ="kqzd_kuangkuang";
          public static readonly string _kqzd_shengji1 ="kqzd_shengji1";
          public static readonly string _kqzd_shuaxin ="kqzd_shuaxin";
          public static readonly string _kqzd_timebg ="kqzd_timebg";
          public static readonly string _kqzd_titleBG ="kqzd_titleBG";
          public static readonly string _kqzd_waifaguang ="kqzd_waifaguang";
          public static readonly string _kqzd_xian ="kqzd_xian";

        }


        public class MinecraftView_NA : UIAtlasSpriteObject
        {
          public static readonly string _mine_1 ="mine_1";
          public static readonly string _mine_2 ="mine_2";
          public static readonly string _mine_3 ="mine_3";
          public static readonly string _mine_4 ="mine_4";

        }


        public class MineRewardSelectView : UIAtlasSpriteObject
        {
          public static readonly string _icon_jinbi_big ="icon_jinbi_big";
          public static readonly string _icon_juexingshi_big ="icon_juexingshi_big";
          public static readonly string _icon_moshi_big ="icon_moshi_big";
          public static readonly string _icon_qiyueshi_big ="icon_qiyueshi_big";
          public static readonly string _icon_shengmingshi_big ="icon_shengmingshi_big";
          public static readonly string _icon_yuangujinhua_big ="icon_yuangujinhua_big";
          public static readonly string _kqzd_ziyuandu_1 ="kqzd_ziyuandu_1";
          public static readonly string _kqzd_ziyuandu_2 ="kqzd_ziyuandu_2";
          public static readonly string _kqzd_ziyuandu_3 ="kqzd_ziyuandu_3";
          public static readonly string _kqzd_ziyuandu_4 ="kqzd_ziyuandu_4";
          public static readonly string _kqzd_ziyuandu_5 ="kqzd_ziyuandu_5";
          public static readonly string _kqzd_ziyuandu_xuanzhong ="kqzd_ziyuandu_xuanzhong";

        }


        public class MissionView : UIAtlasSpriteObject
        {
          public static readonly string _chengjiu2_mz ="chengjiu2_mz";
          public static readonly string _chengjiu_mz ="chengjiu_mz";
          public static readonly string _gongxun_shuliangdi ="gongxun_shuliangdi";
          public static readonly string _richang2_mz ="richang2_mz";
          public static readonly string _richang_mz ="richang_mz";

        }


        public class MistCallBossView : UIAtlasSpriteObject
        {
          public static readonly string _ui_zhycbs_001 ="ui_zhycbs_001";
          public static readonly string _ui_zhycbs_002 ="ui_zhycbs_002";
          public static readonly string _ui_zhycbs_003 ="ui_zhycbs_003";
          public static readonly string _ui_zhycbs_004 ="ui_zhycbs_004";

        }


        public class MistChooseBusinessWindow : UIAtlasSpriteObject
        {
          public static readonly string _common_wenzidi ="common_wenzidi";
          public static readonly string _mwsl_bg_gx ="mwsl_bg_gx";
          public static readonly string _mwsl_bg_yh ="mwsl_bg_yh";
          public static readonly string _mwsl_biaoti_gx ="mwsl_biaoti_gx";
          public static readonly string _mwsl_biaoti_yh ="mwsl_biaoti_yh";
          public static readonly string _mwsl_button_da ="mwsl_button_da";
          public static readonly string _mwsl_button_xiao ="mwsl_button_xiao";
          public static readonly string _mwsl_button_yuan ="mwsl_button_yuan";
          public static readonly string _mwsl_caimi_jiantou ="mwsl_caimi_jiantou";
          public static readonly string _mwsl_kapai_1 ="mwsl_kapai_1";
          public static readonly string _mwsl_kapai_2 ="mwsl_kapai_2";
          public static readonly string _mwsl_kapai_3 ="mwsl_kapai_3";
          public static readonly string _mwsl_kapai_4 ="mwsl_kapai_4";
          public static readonly string _mwsl_kapai_5 ="mwsl_kapai_5";
          public static readonly string _mwsl_kapai_6 ="mwsl_kapai_6";
          public static readonly string _mwsl_kapai_7 ="mwsl_kapai_7";
          public static readonly string _mwsl_kapai_8 ="mwsl_kapai_8";
          public static readonly string _mwsl_kapai_9 ="mwsl_kapai_9";
          public static readonly string _mwsl_kapai_bei ="mwsl_kapai_bei";
          public static readonly string _mwsl_kapai_zheng ="mwsl_kapai_zheng";

        }


        public class MistForestBattleUI : UIAtlasSpriteObject
        {
          public static readonly string _buff_citie ="buff_citie";
          public static readonly string _buff_damage ="buff_damage";
          public static readonly string _buff_defense ="buff_defense";
          public static readonly string _buff_fixed ="buff_fixed";
          public static readonly string _buff_huicheng ="buff_huicheng";
          public static readonly string _buff_hunluan ="buff_hunluan";
          public static readonly string _buff_Invisible ="buff_Invisible";
          public static readonly string _buff_mofadun ="buff_mofadun";
          public static readonly string _buff_speed ="buff_speed";
          public static readonly string _buff_weak ="buff_weak";
          public static readonly string _buff_xiaoshengjuanzhou ="buff_xiaoshengjuanzhou";
          public static readonly string _buff_yingshen ="buff_yingshen";
          public static readonly string _buff_yingyan ="buff_yingyan";
          public static readonly string _buff_zhaojiling ="buff_zhaojiling";
          public static readonly string _buff_zhufujuanzhou  ="buff_zhufujuanzhou ";
          public static readonly string _common_mwsl_bg_tanchuang ="common_mwsl_bg_tanchuang";
          public static readonly string _ditu_icon_1 ="ditu_icon_1";
          public static readonly string _ditu_icon_2 ="ditu_icon_2";
          public static readonly string _ditu_icon_3 ="ditu_icon_3";
          public static readonly string _ditu_icon_4 ="ditu_icon_4";
          public static readonly string _ditu_icon_5 ="ditu_icon_5";
          public static readonly string _float_dd_di1 ="float_dd_di1";
          public static readonly string _float_di2 ="float_di2";
          public static readonly string _lianjinshi_0_1 ="lianjinshi_0_1";
          public static readonly string _lianjinshi_0_2 ="lianjinshi_0_2";
          public static readonly string _lianjinshi_0_3 ="lianjinshi_0_3";
          public static readonly string _mist_blockgrid_tex_01 ="mist_blockgrid_tex_01";
          public static readonly string _mist_blockgrid_tex_02 ="mist_blockgrid_tex_02";
          public static readonly string _mist_blockgrid_tex_03 ="mist_blockgrid_tex_03";
          public static readonly string _mist_blockgrid_tex_04 ="mist_blockgrid_tex_04";
          public static readonly string _musl_bg_daditu ="musl_bg_daditu";
          public static readonly string _musl_bg_xiaoditu ="musl_bg_xiaoditu";
          public static readonly string _musl_ditu_guanbi ="musl_ditu_guanbi";
          public static readonly string _musl_ditu_kuang ="musl_ditu_kuang";
          public static readonly string _musl_jineng_1 ="musl_jineng_1";
          public static readonly string _musl_jineng_2 ="musl_jineng_2";
          public static readonly string _musl_jineng_3 ="musl_jineng_3";
          public static readonly string _musl_jineng_4 ="musl_jineng_4";
          public static readonly string _musl_jineng_5 ="musl_jineng_5";
          public static readonly string _musl_jineng_6 ="musl_jineng_6";
          public static readonly string _mwsl_anquanqu ="mwsl_anquanqu";
          public static readonly string _mwsl_bg_daojishi ="mwsl_bg_daojishi";
          public static readonly string _mwsl_bg_duihuakuang ="mwsl_bg_duihuakuang";
          public static readonly string _mwsl_bg_duihuakuang_jiantou ="mwsl_bg_duihuakuang_jiantou";
          public static readonly string _mwsl_bg_jindutiao2 ="mwsl_bg_jindutiao2";
          public static readonly string _mwsl_bg_jineng ="mwsl_bg_jineng";
          public static readonly string _mwsl_bg_touxiang_jindutiao ="mwsl_bg_touxiang_jindutiao";
          public static readonly string _mwsl_bg_xunluo ="mwsl_bg_xunluo";
          public static readonly string _mwsl_bobao ="mwsl_bobao";
          public static readonly string _mwsl_boss_bg_jindutiao ="mwsl_boss_bg_jindutiao";
          public static readonly string _mwsl_boss_jineng ="mwsl_boss_jineng";
          public static readonly string _mwsl_botton_chuangjian ="mwsl_botton_chuangjian";
          public static readonly string _mwsl_botton_weixuanzhong ="mwsl_botton_weixuanzhong";
          public static readonly string _mwsl_botton_xuanzhong ="mwsl_botton_xuanzhong";
          public static readonly string _mwsl_buffdi ="mwsl_buffdi";
          public static readonly string _mwsl_button_duiwu ="mwsl_button_duiwu";
          public static readonly string _mwsl_button_quanbu ="mwsl_button_quanbu";
          public static readonly string _mwsl_daojudi ="mwsl_daojudi";
          public static readonly string _mwsl_di_baoxiangshu ="mwsl_di_baoxiangshu";
          public static readonly string _mwsl_di_biaoqingdi ="mwsl_di_biaoqingdi";
          public static readonly string _mwsl_di_jlsjindu ="mwsl_di_jlsjindu";
          public static readonly string _mwsl_di_mingzidi ="mwsl_di_mingzidi";
          public static readonly string _mwsl_di_mingzifenge ="mwsl_di_mingzifenge";
          public static readonly string _mwsl_di_paihang ="mwsl_di_paihang";
          public static readonly string _mwsl_di_renwu ="mwsl_di_renwu";
          public static readonly string _mwsl_di_shuangbeikai ="mwsl_di_shuangbeikai";
          public static readonly string _mwsl_di_tishi ="mwsl_di_tishi";
          public static readonly string _mwsl_di_toptouxiang ="mwsl_di_toptouxiang";
          public static readonly string _mwsl_di_toptouxiang2 ="mwsl_di_toptouxiang2";
          public static readonly string _mwsl_di_touxiangkuang ="mwsl_di_touxiangkuang";
          public static readonly string _mwsl_di_wode ="mwsl_di_wode";
          public static readonly string _mwsl_di_ysjindu ="mwsl_di_ysjindu";
          public static readonly string _mwsl_di_zuduidi ="mwsl_di_zuduidi";
          public static readonly string _mwsl_faguangdi ="mwsl_faguangdi";
          public static readonly string _mwsl_fanhui ="mwsl_fanhui";
          public static readonly string _mwsl_fengexian2 ="mwsl_fengexian2";
          public static readonly string _mwsl_icon_biaoqing ="mwsl_icon_biaoqing";
          public static readonly string _mwsl_icon_boss ="mwsl_icon_boss";
          public static readonly string _mwsl_icon_boss1 ="mwsl_icon_boss1";
          public static readonly string _mwsl_icon_bossshijian ="mwsl_icon_bossshijian";
          public static readonly string _mwsl_icon_bossshijian_yishiqu ="mwsl_icon_bossshijian_yishiqu";
          public static readonly string _mwsl_icon_bossyaoshi ="mwsl_icon_bossyaoshi";
          public static readonly string _mwsl_icon_boss_kulou ="mwsl_icon_boss_kulou";
          public static readonly string _mwsl_icon_boss_yishiqu ="mwsl_icon_boss_yishiqu";
          public static readonly string _mwsl_icon_chuangjian ="mwsl_icon_chuangjian";
          public static readonly string _mwsl_icon_duihuakuang ="mwsl_icon_duihuakuang";
          public static readonly string _mwsl_icon_duijue1 ="mwsl_icon_duijue1";
          public static readonly string _mwsl_icon_duijue2 ="mwsl_icon_duijue2";
          public static readonly string _mwsl_icon_duiwu ="mwsl_icon_duiwu";
          public static readonly string _mwsl_icon_duizhang ="mwsl_icon_duizhang";
          public static readonly string _mwsl_icon_duizhanzhong ="mwsl_icon_duizhanzhong";
          public static readonly string _mwsl_icon_duizhanzhong_2 ="mwsl_icon_duizhanzhong_2";
          public static readonly string _mwsl_icon_fangdajing ="mwsl_icon_fangdajing";
          public static readonly string _mwsl_icon_fangdajing2 ="mwsl_icon_fangdajing2";
          public static readonly string _mwsl_icon_fanhui ="mwsl_icon_fanhui";
          public static readonly string _mwsl_icon_gantanhao ="mwsl_icon_gantanhao";
          public static readonly string _mwsl_icon_heping1 ="mwsl_icon_heping1";
          public static readonly string _mwsl_icon_heping2 ="mwsl_icon_heping2";
          public static readonly string _mwsl_icon_jinbi ="mwsl_icon_jinbi";
          public static readonly string _mwsl_icon_jinglianshi ="mwsl_icon_jinglianshi";
          public static readonly string _mwsl_icon_jyg ="mwsl_icon_jyg";
          public static readonly string _mwsl_icon_liaotian ="mwsl_icon_liaotian";
          public static readonly string _mwsl_icon_lueduo1 ="mwsl_icon_lueduo1";
          public static readonly string _mwsl_icon_lueduo2 ="mwsl_icon_lueduo2";
          public static readonly string _mwsl_icon_mubiao ="mwsl_icon_mubiao";
          public static readonly string _mwsl_icon_paihangbang ="mwsl_icon_paihangbang";
          public static readonly string _mwsl_icon_renwu ="mwsl_icon_renwu";
          public static readonly string _mwsl_icon_shanghai ="mwsl_icon_shanghai";
          public static readonly string _mwsl_icon_shengmingshi ="mwsl_icon_shengmingshi";
          public static readonly string _mwsl_icon_tianjia ="mwsl_icon_tianjia";
          public static readonly string _mwsl_icon_tiaozhuan ="mwsl_icon_tiaozhuan";
          public static readonly string _mwsl_icon_tili ="mwsl_icon_tili";
          public static readonly string _mwsl_icon_tongji ="mwsl_icon_tongji";
          public static readonly string _mwsl_icon_tuichu ="mwsl_icon_tuichu";
          public static readonly string _mwsl_icon_xiaohuizhang ="mwsl_icon_xiaohuizhang";
          public static readonly string _mwsl_icon_yaogan ="mwsl_icon_yaogan";
          public static readonly string _mwsl_icon_yaogan2 ="mwsl_icon_yaogan2";
          public static readonly string _mwsl_icon_zhaohuan ="mwsl_icon_zhaohuan";
          public static readonly string _mwsl_icon_zuanshi ="mwsl_icon_zuanshi";
          public static readonly string _mwsl_jian ="mwsl_jian";
          public static readonly string _mwsl_jindutiao_hong2 ="mwsl_jindutiao_hong2";
          public static readonly string _mwsl_jineng_1 ="mwsl_jineng_1";
          public static readonly string _mwsl_jineng_2 ="mwsl_jineng_2";
          public static readonly string _mwsl_kuang_biaoqing ="mwsl_kuang_biaoqing";
          public static readonly string _mwsl_liaotian_xian ="mwsl_liaotian_xian";
          public static readonly string _mwsl_renwuwancheng_hongdi ="mwsl_renwuwancheng_hongdi";
          public static readonly string _mwsl_renwuwancheng_shang ="mwsl_renwuwancheng_shang";
          public static readonly string _mwsl_renwuwancheng_xia ="mwsl_renwuwancheng_xia";
          public static readonly string _mwsl_rwwc ="mwsl_rwwc";
          public static readonly string _mwsl_rwwc_di ="mwsl_rwwc_di";
          public static readonly string _mwsl_shanchu ="mwsl_shanchu";
          public static readonly string _mwsl_tx_klw ="mwsl_tx_klw";
          public static readonly string _mwsl_tx_slmw ="mwsl_tx_slmw";
          public static readonly string _mwsl_tx_srh ="mwsl_tx_srh";
          public static readonly string _mwsl_tx_sxg ="mwsl_tx_sxg";
          public static readonly string _mwsl_xiaoditu_di ="mwsl_xiaoditu_di";
          public static readonly string _mwsl_xiaoditu_diren1 ="mwsl_xiaoditu_diren1";
          public static readonly string _mwsl_xiaoditu_diren2 ="mwsl_xiaoditu_diren2";
          public static readonly string _mwsl_xiaoditu_duiyou1 ="mwsl_xiaoditu_duiyou1";
          public static readonly string _mwsl_xiaoditu_duiyou2 ="mwsl_xiaoditu_duiyou2";
          public static readonly string _mwsl_xiaoditu_fanwei ="mwsl_xiaoditu_fanwei";
          public static readonly string _mwsl_xiaoditu_mingcheng ="mwsl_xiaoditu_mingcheng";
          public static readonly string _mwsl_xiaoditu_ziji ="mwsl_xiaoditu_ziji";
          public static readonly string _mwsl_xjiantou ="mwsl_xjiantou";
          public static readonly string _mwsl_xuetiao ="mwsl_xuetiao";
          public static readonly string _mwsl_xuetiao03 ="mwsl_xuetiao03";
          public static readonly string _mwsl_xuetiaodi ="mwsl_xuetiaodi";
          public static readonly string _mwsl_yaogan ="mwsl_yaogan";
          public static readonly string _mwsl_yaogandi ="mwsl_yaogandi";
          public static readonly string _mwsl_yaoqingdi ="mwsl_yaoqingdi";
          public static readonly string _mwsl_yaoqingqizi ="mwsl_yaoqingqizi";
          public static readonly string _mwsl_zhandou_mz_1 ="mwsl_zhandou_mz_1";
          public static readonly string _mwsl_zhandou_mz_2 ="mwsl_zhandou_mz_2";
          public static readonly string _mwsl_zhandou_mz_3 ="mwsl_zhandou_mz_3";
          public static readonly string _mwsl_zhaohuan_taizi ="mwsl_zhaohuan_taizi";
          public static readonly string _mwsl_zhuangtaidi ="mwsl_zhuangtaidi";
          public static readonly string _uieffect_glow_004 ="uieffect_glow_004";
          public static readonly string _uieffect_glow_006 ="uieffect_glow_006";
          public static readonly string _ui_mist_shop01 ="ui_mist_shop01";
          public static readonly string _ui_mist_shop02 ="ui_mist_shop02";
          public static readonly string _zhandou_bg_boss ="zhandou_bg_boss";
          public static readonly string _zhandou_bg_boss1 ="zhandou_bg_boss1";

        }


        public class MistForestEntry : UIAtlasSpriteObject
        {
          public static readonly string _common_icon_kaizhan ="common_icon_kaizhan";
          public static readonly string _common_icon_kuafupaihang ="common_icon_kuafupaihang";
          public static readonly string _common_icon_suo4 ="common_icon_suo4";
          public static readonly string _mwslrk_di_xiao ="mwslrk_di_xiao";
          public static readonly string _mwsl_bg_tab ="mwsl_bg_tab";
          public static readonly string _mwsl_di_jieshushijian ="mwsl_di_jieshushijian";
          public static readonly string _mwsl_di_liebiao ="mwsl_di_liebiao";
          public static readonly string _mwsl_icon_chakan ="mwsl_icon_chakan";
          public static readonly string _mwsl_jxz ="mwsl_jxz";
          public static readonly string _mwsl_mask_kapai ="mwsl_mask_kapai";
          public static readonly string _mwsl_tips_1 ="mwsl_tips_1";
          public static readonly string _mwsl_tips_2 ="mwsl_tips_2";
          public static readonly string _mwsl_tips_3 ="mwsl_tips_3";
          public static readonly string _mwsl_xuanzhong ="mwsl_xuanzhong";
          public static readonly string _mwsl_ytg ="mwsl_ytg";
          public static readonly string _mwsl_ziyuandu_xuanzhong ="mwsl_ziyuandu_xuanzhong";
          public static readonly string _ui_mist_anniu01 ="ui_mist_anniu01";
          public static readonly string _ui_mist_anniu02 ="ui_mist_anniu02";
          public static readonly string _wanchengdubaoxiang ="wanchengdubaoxiang";

        }


        public class MistForestEntry2 : UIAtlasSpriteObject
        {
          public static readonly string _mwsl_rukou_1 ="mwsl_rukou_1";
          public static readonly string _mwsl_rukou_2 ="mwsl_rukou_2";
          public static readonly string _mwsl_rukou_3 ="mwsl_rukou_3";
          public static readonly string _mwsl_rukou_4 ="mwsl_rukou_4";
          public static readonly string _mwsl_rukou_5 ="mwsl_rukou_5";

        }


        public class MistForestEntry_NA : UIAtlasSpriteObject
        {
          public static readonly string _mwsl_bg ="mwsl_bg";

        }


        public class MistForestMap1 : UIAtlasSpriteObject
        {
          public static readonly string _caodidiaoshu_0_1 ="caodidiaoshu_0_1";
          public static readonly string _caodishibei1_0_1 ="caodishibei1_0_1";
          public static readonly string _caodishibei2_0_1 ="caodishibei2_0_1";
          public static readonly string _caodishibei3_0_1 ="caodishibei3_0_1";
          public static readonly string _caodishibei4_0_1 ="caodishibei4_0_1";
          public static readonly string _caodishibei5_0_1 ="caodishibei5_0_1";
          public static readonly string _shandong_0_0 ="shandong_0_0";

        }


        public class MistForestMap2 : UIAtlasSpriteObject
        {
          public static readonly string _shandong_0_1 ="shandong_0_1";
          public static readonly string _xuedidiaoshu0_0_1 ="xuedidiaoshu0_0_1";
          public static readonly string _xuerennpc_0_1 ="xuerennpc_0_1";

        }


        public class MistForestMap3 : UIAtlasSpriteObject
        {
          public static readonly string _baoshi1_0_1 ="baoshi1_0_1";
          public static readonly string _baoshi2_0_1 ="baoshi2_0_1";
          public static readonly string _baoshi3_0_1 ="baoshi3_0_1";
          public static readonly string _common_icon_zhiye_diyu3 ="common_icon_zhiye_diyu3";
          public static readonly string _common_icon_zhiye_manhuang3 ="common_icon_zhiye_manhuang3";
          public static readonly string _common_icon_zhiye_shenyuan3 ="common_icon_zhiye_shenyuan3";
          public static readonly string _common_icon_zhiye_ziran3 ="common_icon_zhiye_ziran3";
          public static readonly string _shamodiaoshu_0_1 ="shamodiaoshu_0_1";
          public static readonly string _shibei1_0_1 ="shibei1_0_1";
          public static readonly string _shibei2_0_1 ="shibei2_0_1";
          public static readonly string _shibei_0_1 ="shibei_0_1";
          public static readonly string _shimendaoju1_0_1 ="shimendaoju1_0_1";
          public static readonly string _shimendaoju2_0_1 ="shimendaoju2_0_1";
          public static readonly string _shimendaoju3_0_1 ="shimendaoju3_0_1";
          public static readonly string _shimendaoju4_0_1 ="shimendaoju4_0_1";
          public static readonly string _shimen_0_0 ="shimen_0_0";
          public static readonly string _shitai1_0_1 ="shitai1_0_1";

        }


        public class MistForestMap4 : UIAtlasSpriteObject
        {
          public static readonly string _huizhang_0_1 ="huizhang_0_1";
          public static readonly string _huoshandiaoshu_0_1 ="huoshandiaoshu_0_1";
          public static readonly string _lava_lord_warning_circle ="lava_lord_warning_circle";
          public static readonly string _mianyidaoju_0_1 ="mianyidaoju_0_1";
          public static readonly string _rongdong_0_1 ="rongdong_0_1";
          public static readonly string _shitai2_0_1 ="shitai2_0_1";

        }


        public class MistForestMap5 : UIAtlasSpriteObject
        {
          public static readonly string _zhaozediaoshu_0_1 ="zhaozediaoshu_0_1";

        }


        public class MistForestNewbie : UIAtlasSpriteObject
        {
          public static readonly string _mwsl_chaokong_fangxiang ="mwsl_chaokong_fangxiang";
          public static readonly string _mwsl_chaokong_yuan1 ="mwsl_chaokong_yuan1";
          public static readonly string _mwsl_chaokong_yuan2 ="mwsl_chaokong_yuan2";
          public static readonly string _mwsl_zhandou_fangxiang ="mwsl_zhandou_fangxiang";
          public static readonly string _mwsl_zhandou_shou ="mwsl_zhandou_shou";

        }


        public class MistGhostView : UIAtlasSpriteObject
        {
          public static readonly string _zhuagui_button_gengduo ="zhuagui_button_gengduo";
          public static readonly string _zhuagui_daojishidi ="zhuagui_daojishidi";
          public static readonly string _zhuagui_huodongjieshu ="zhuagui_huodongjieshu";
          public static readonly string _zhuagui_icon_gui_1 ="zhuagui_icon_gui_1";
          public static readonly string _zhuagui_icon_gui_2 ="zhuagui_icon_gui_2";
          public static readonly string _zhuagui_icon_gui_3 ="zhuagui_icon_gui_3";
          public static readonly string _zhuagui_icon_jifen ="zhuagui_icon_jifen";
          public static readonly string _zhuagui_jiludi ="zhuagui_jiludi";
          public static readonly string _zhuagui_shijiandi ="zhuagui_shijiandi";
          public static readonly string _zhuagui_shuomingdi ="zhuagui_shuomingdi";

        }


        public class MistGhostView_NA : UIAtlasSpriteObject
        {
          public static readonly string _zhuagui_bg ="zhuagui_bg";

        }


        public class MistItemShop : UIAtlasSpriteObject
        {
          public static readonly string _dilao ="dilao";
          public static readonly string _huifuyaoji ="huifuyaoji";
          public static readonly string _huntertrap ="huntertrap";
          public static readonly string _Invisible ="Invisible";
          public static readonly string _mist_delivery ="mist_delivery";
          public static readonly string _mist_flash ="mist_flash";
          public static readonly string _mist_neutral ="mist_neutral";
          public static readonly string _mist_speed ="mist_speed";
          public static readonly string _mist_speedall ="mist_speedall";
          public static readonly string _mist_zuanshiyaoshi ="mist_zuanshiyaoshi";
          public static readonly string _mwsl_shangdian_daojudi ="mwsl_shangdian_daojudi";
          public static readonly string _purify ="purify";
          public static readonly string _Runaway ="Runaway";
          public static readonly string _runestone ="runestone";
          public static readonly string _yingyanyaoji ="yingyanyaoji";
          public static readonly string _zhufujuanzhou ="zhufujuanzhou";

        }


        public class MistMaze : UIAtlasSpriteObject
        {
          public static readonly string _migong_caoyuanmigong ="migong_caoyuanmigong";
          public static readonly string _migong_icon_libao ="migong_icon_libao";
          public static readonly string _migong_icon_suipian2 ="migong_icon_suipian2";

        }


        public class MistNBTaskView : UIAtlasSpriteObject
        {
          public static readonly string _mwsl_bg_tips ="mwsl_bg_tips";
          public static readonly string _mwsl_biaoti ="mwsl_biaoti";
          public static readonly string _mwsl_djs_daojukuang ="mwsl_djs_daojukuang";
          public static readonly string _mwsl_djs_daojukuang_xz ="mwsl_djs_daojukuang_xz";

        }


        public class MonthlyCard : UIAtlasSpriteObject
        {
          public static readonly string _icon_tequanka1 ="icon_tequanka1";
          public static readonly string _icon_tequanka2 ="icon_tequanka2";
          public static readonly string _ui_Monthly_010 ="ui_Monthly_010";
          public static readonly string _ui_Monthly_02 ="ui_Monthly_02";
          public static readonly string _ui_Monthly_05 ="ui_Monthly_05";
          public static readonly string _ui_Monthly_06 ="ui_Monthly_06";
          public static readonly string _ui_Monthly_07 ="ui_Monthly_07";
          public static readonly string _ui_Monthly_08 ="ui_Monthly_08";
          public static readonly string _ui_Monthly_09 ="ui_Monthly_09";
          public static readonly string _yk_di1 ="yk_di1";
          public static readonly string _yk_di2 ="yk_di2";
          public static readonly string _yk_di_youxianqi ="yk_di_youxianqi";
          public static readonly string _yk_gjyk ="yk_gjyk";
          public static readonly string _yk_icon_gaojiyueka ="yk_icon_gaojiyueka";
          public static readonly string _yk_icon_putongyueka ="yk_icon_putongyueka";
          public static readonly string _yk_shibeifanli1 ="yk_shibeifanli1";
          public static readonly string _yk_shibeifanli2 ="yk_shibeifanli2";
          public static readonly string _yk_ykbt ="yk_ykbt";

        }


        public class NewbeeIntroImage : UIAtlasSpriteObject
        {
          public static readonly string _xsyd_dian1 ="xsyd_dian1";
          public static readonly string _xsyd_dian2 ="xsyd_dian2";
          public static readonly string _xsyd_dikuang ="xsyd_dikuang";

        }


        public class Newbeekuangqu : UIAtlasSpriteObject
        {
          public static readonly string _xsyd_kuangqu1 ="xsyd_kuangqu1";
          public static readonly string _xsyd_kuangqu2 ="xsyd_kuangqu2";
          public static readonly string _xsyd_kuangqu3 ="xsyd_kuangqu3";

        }


        public class Newbeemijing : UIAtlasSpriteObject
        {
          public static readonly string _xsyd_mijing1 ="xsyd_mijing1";
          public static readonly string _xsyd_mijing2 ="xsyd_mijing2";
          public static readonly string _xsyd_mijing3 ="xsyd_mijing3";

        }


        public class Newbeemiwusenlin : UIAtlasSpriteObject
        {
          public static readonly string _xsyd_miwusenlin2 ="xsyd_miwusenlin2";
          public static readonly string _xsyd_miwusenlin3 ="xsyd_miwusenlin3";
          public static readonly string _xsyd_miwusenlin4 ="xsyd_miwusenlin4";
          public static readonly string _xsyd_miwusenlin ="xsyd_miwusenlin";

        }


        public class NewbeeTheWar : UIAtlasSpriteObject
        {
          public static readonly string _xsyd_yuanzheng1 ="xsyd_yuanzheng1";
          public static readonly string _xsyd_yuanzheng2 ="xsyd_yuanzheng2";
          public static readonly string _xsyd_yuanzheng3 ="xsyd_yuanzheng3";
          public static readonly string _xsyd_yuanzheng4 ="xsyd_yuanzheng4";

        }


        public class NewbeeUI : UIAtlasSpriteObject
        {
          public static readonly string _yindao_di_tishi ="yindao_di_tishi";
          public static readonly string _yindao_duihuandi ="yindao_duihuandi";
          public static readonly string _yindao_icon_shou ="yindao_icon_shou";
          public static readonly string _yindao_jiantou ="yindao_jiantou";
          public static readonly string _yindao_jixujiantou ="yindao_jixujiantou";
          public static readonly string _yindao_texiaoquan ="yindao_texiaoquan";

        }


        public class Newbeeygzh : UIAtlasSpriteObject
        {
          public static readonly string _xsyd_ygzh1 ="xsyd_ygzh1";
          public static readonly string _xsyd_ygzh2 ="xsyd_ygzh2";

        }


        public class Newbeeyqsl : UIAtlasSpriteObject
        {
          public static readonly string _xsyd_yongqishilian1 ="xsyd_yongqishilian1";
          public static readonly string _xsyd_yongqishilian2 ="xsyd_yongqishilian2";

        }


        public class NewEnemyIntrusion : UIAtlasSpriteObject
        {
          public static readonly string _wdrq_di_waidi ="wdrq_di_waidi";
          public static readonly string _wdrq_icon_jifen ="wdrq_icon_jifen";
          public static readonly string _wdrq_icon_libao ="wdrq_icon_libao";
          public static readonly string _wdrq_icon_waidi ="wdrq_icon_waidi";
          public static readonly string _wdrq_jdt1 ="wdrq_jdt1";
          public static readonly string _wdrq_jdt2 ="wdrq_jdt2";
          public static readonly string _wdrq_tu ="wdrq_tu";

        }


        public class NewTitle : UIAtlasSpriteObject
        {
          public static readonly string _common_chenghao_1 ="common_chenghao_1";
          public static readonly string _common_chenghao_2 ="common_chenghao_2";
          public static readonly string _common_chenghao_3 ="common_chenghao_3";
          public static readonly string _common_dianfeng_1 ="common_dianfeng_1";
          public static readonly string _common_dianfeng_1_zhezhao ="common_dianfeng_1_zhezhao";
          public static readonly string _common_dianfeng_2 ="common_dianfeng_2";
          public static readonly string _common_dianfeng_3 ="common_dianfeng_3";
          public static readonly string _common_jingji_1 ="common_jingji_1";
          public static readonly string _common_jingji_1_zhezhao ="common_jingji_1_zhezhao";
          public static readonly string _common_jingji_2 ="common_jingji_2";
          public static readonly string _common_jingji_3 ="common_jingji_3";
          public static readonly string _common_senlin_1 ="common_senlin_1";
          public static readonly string _common_senlin_2 ="common_senlin_2";
          public static readonly string _common_senlin_3 ="common_senlin_3";
          public static readonly string _common_yuanzheng_1 ="common_yuanzheng_1";
          public static readonly string _common_yuanzheng_2 ="common_yuanzheng_2";
          public static readonly string _common_yuanzheng_3 ="common_yuanzheng_3";
          public static readonly string _jjc_chenghao_1 ="jjc_chenghao_1";
          public static readonly string _jjc_chenghao_2 ="jjc_chenghao_2";
          public static readonly string _jjc_chenghao_3 ="jjc_chenghao_3";
          public static readonly string _jjc_chenghao_4 ="jjc_chenghao_4";
          public static readonly string _jjc_chenghao_5 ="jjc_chenghao_5";
          public static readonly string _jjc_chenghao_6 ="jjc_chenghao_6";

        }


        public class OfferReward : UIAtlasSpriteObject
        {
          public static readonly string _common_xs_bg_cheng ="common_xs_bg_cheng";
          public static readonly string _common_xs_bg_hong ="common_xs_bg_hong";
          public static readonly string _common_xs_bg_lan ="common_xs_bg_lan";
          public static readonly string _common_xs_bg_mingzi ="common_xs_bg_mingzi";
          public static readonly string _common_xs_bg_xinxi ="common_xs_bg_xinxi";
          public static readonly string _common_xs_bg_zi ="common_xs_bg_zi";
          public static readonly string _common_xs_xingxing ="common_xs_xingxing";
          public static readonly string _common_xs_xingxing2 ="common_xs_xingxing2";
          public static readonly string _xuanshang_adron_icon ="xuanshang_adron_icon";
          public static readonly string _xuanshang_adron_icon02 ="xuanshang_adron_icon02";
          public static readonly string _xuanshang_adron_title ="xuanshang_adron_title";
          public static readonly string _xuanshang_btn_shanchu ="xuanshang_btn_shanchu";
          public static readonly string _xuanshang_frame_info ="xuanshang_frame_info";
          public static readonly string _xuanshang_frame_name ="xuanshang_frame_name";
          public static readonly string _xuanshang_line_fenge ="xuanshang_line_fenge";
          public static readonly string _xuanshang_line_fenge02 ="xuanshang_line_fenge02";
          public static readonly string _xuanshang_pata_zi ="xuanshang_pata_zi";
          public static readonly string _xuanshang_yeqian_weixuan ="xuanshang_yeqian_weixuan";

        }


        public class PetDelegate : UIAtlasSpriteObject
        {
          public static readonly string _cwwt_di_xinxi ="cwwt_di_xinxi";
          public static readonly string _cwwt_di_zuida ="cwwt_di_zuida";
          public static readonly string _cwwt_gongxi ="cwwt_gongxi";
          public static readonly string _cwwt_icon_renwudengji ="cwwt_icon_renwudengji";
          public static readonly string _cwwt_icon_renwudengjixing ="cwwt_icon_renwudengjixing";
          public static readonly string _cwwt_shengji1 ="cwwt_shengji1";
          public static readonly string _cwwt_shengji_chibang ="cwwt_shengji_chibang";
          public static readonly string _cwwt_shengji_di ="cwwt_shengji_di";
          public static readonly string _cwwt_wenhao ="cwwt_wenhao";
          public static readonly string _grxx_xianshi_biaoqian ="grxx_xianshi_biaoqian";
          public static readonly string _tequandengjitisheng ="tequandengjitisheng";

        }


        public class PetEscapeActivityView : UIAtlasSpriteObject
        {
          public static readonly string _mlddb_bt ="mlddb_bt";
          public static readonly string _mlddb_bz ="mlddb_bz";
          public static readonly string _mlddb_djs1 ="mlddb_djs1";
          public static readonly string _mlddb_djs2 ="mlddb_djs2";
          public static readonly string _mlddb_djs3 ="mlddb_djs3";
          public static readonly string _mlddb_djs_di ="mlddb_djs_di";
          public static readonly string _mlddb_guanbi ="mlddb_guanbi";
          public static readonly string _mlddb_jies ="mlddb_jies";
          public static readonly string _mlddb_jl ="mlddb_jl";
          public static readonly string _mlddb_ks_anniu ="mlddb_ks_anniu";
          public static readonly string _mlddb_ks_btg ="mlddb_ks_btg";
          public static readonly string _mlddb_ks_zz ="mlddb_ks_zz";
          public static readonly string _mlddb_kuang ="mlddb_kuang";
          public static readonly string _mlddb_ml_1 ="mlddb_ml_1";
          public static readonly string _mlddb_ml_2 ="mlddb_ml_2";
          public static readonly string _mlddb_ml_3 ="mlddb_ml_3";
          public static readonly string _mlddb_ml_4 ="mlddb_ml_4";
          public static readonly string _mlddb_ml_5 ="mlddb_ml_5";
          public static readonly string _mlddb_phb ="mlddb_phb";
          public static readonly string _mlddb_xingxing ="mlddb_xingxing";
          public static readonly string _mlddb_xingxingh ="mlddb_xingxingh";
          public static readonly string _mlddb_xingxingz ="mlddb_xingxingz";
          public static readonly string _mlddb_yxjm_txk ="mlddb_yxjm_txk";

        }


        public class PetFightSettleView : UIAtlasSpriteObject
        {
          public static readonly string _common_di_vip04 ="common_di_vip04";
          public static readonly string _eff_jiesuan_zhuti_di ="eff_jiesuan_zhuti_di";
          public static readonly string _eff_jiesuan_zhuti_jian ="eff_jiesuan_zhuti_jian";
          public static readonly string _jiesuan_bg_di_lose ="jiesuan_bg_di_lose";
          public static readonly string _jiesuan_bg_lose_text ="jiesuan_bg_lose_text";
          public static readonly string _jiesuan_bg_text ="jiesuan_bg_text";
          public static readonly string _jiesuan_bg_xinxi ="jiesuan_bg_xinxi";
          public static readonly string _jiesuan_bg_xinxi_lose ="jiesuan_bg_xinxi_lose";
          public static readonly string _jiesuan_icon_fang ="jiesuan_icon_fang";
          public static readonly string _jiesuan_icon_xiangqing ="jiesuan_icon_xiangqing";
          public static readonly string _jiesuan_iocn_zhjt ="jiesuan_iocn_zhjt";
          public static readonly string _jiesuan_settle_bg_di ="jiesuan_settle_bg_di";
          public static readonly string _jiesuan_text_jieshuzhandou ="jiesuan_text_jieshuzhandou";
          public static readonly string _jiesuan_text_lose ="jiesuan_text_lose";
          public static readonly string _jiesuan_text_lose_01 ="jiesuan_text_lose_01";
          public static readonly string _jiesuan_text_lose_02 ="jiesuan_text_lose_02";
          public static readonly string _jiesuan_text_lose_03 ="jiesuan_text_lose_03";
          public static readonly string _jiesuan_text_lose_04 ="jiesuan_text_lose_04";
          public static readonly string _jiesuan_text_lose_05 ="jiesuan_text_lose_05";
          public static readonly string _jiesuan_text_lose_06 ="jiesuan_text_lose_06";
          public static readonly string _jiesuan_text_lose_07 ="jiesuan_text_lose_07";
          public static readonly string _jiesuan_text_ping ="jiesuan_text_ping";
          public static readonly string _jiesuan_text_win ="jiesuan_text_win";
          public static readonly string _jiesuan_zhuti_chibang01 ="jiesuan_zhuti_chibang01";
          public static readonly string _jiesuan_zhuti_chibang02 ="jiesuan_zhuti_chibang02";
          public static readonly string _jiesuan_zhuti_chibang03 ="jiesuan_zhuti_chibang03";
          public static readonly string _jiesuan_zhuti_chibang04 ="jiesuan_zhuti_chibang04";
          public static readonly string _jiesuan_zhuti_chibang04_01 ="jiesuan_zhuti_chibang04_01";
          public static readonly string _jiesuan_zhuti_chibang04_02 ="jiesuan_zhuti_chibang04_02";
          public static readonly string _jiesuan_zhuti_chibang04_03 ="jiesuan_zhuti_chibang04_03";
          public static readonly string _jiesuan_zhuti_chibang05 ="jiesuan_zhuti_chibang05";
          public static readonly string _jiesuan_zhuti_chibang05_01 ="jiesuan_zhuti_chibang05_01";
          public static readonly string _jiesuan_zhuti_chibang06 ="jiesuan_zhuti_chibang06";
          public static readonly string _jiesuan_zhuti_chibang06_01 ="jiesuan_zhuti_chibang06_01";
          public static readonly string _jiesuan_zhuti_di ="jiesuan_zhuti_di";
          public static readonly string _jiesuan_zhuti_di02 ="jiesuan_zhuti_di02";
          public static readonly string _jiesuan_zhuti_jian ="jiesuan_zhuti_jian";
          public static readonly string _jiesuan_zhuti_jian02 ="jiesuan_zhuti_jian02";
          public static readonly string _jiesuan_zhuti_qi01 ="jiesuan_zhuti_qi01";
          public static readonly string _jiesuan_zhuti_qi02 ="jiesuan_zhuti_qi02";
          public static readonly string _shibai_fengexian ="shibai_fengexian";
          public static readonly string _shibai_tishengkuang ="shibai_tishengkuang";
          public static readonly string _shibai_tishengming ="shibai_tishengming";
          public static readonly string _yz_shengli_xingxing1 ="yz_shengli_xingxing1";
          public static readonly string _yz_shengli_xingxing2 ="yz_shengli_xingxing2";

        }


        public class PetFightView : UIAtlasSpriteObject
        {
          public static readonly string _danmu_btn_tuichu ="danmu_btn_tuichu";
          public static readonly string _uieff_zdzd_eff01 ="uieff_zdzd_eff01";
          public static readonly string _uieff_zdzd_eff02 ="uieff_zdzd_eff02";
          public static readonly string _zhandou_bg_bossjindutiao ="zhandou_bg_bossjindutiao";
          public static readonly string _zhandou_bg_duihuakuang ="zhandou_bg_duihuakuang";
          public static readonly string _zhandou_bg_jindutiao_xiao ="zhandou_bg_jindutiao_xiao";
          public static readonly string _zhandou_bg_molingtouxiang_xiao ="zhandou_bg_molingtouxiang_xiao";
          public static readonly string _zhandou_button_1bei ="zhandou_button_1bei";
          public static readonly string _zhandou_button_2bei ="zhandou_button_2bei";
          public static readonly string _zhandou_button_tiaoguo ="zhandou_button_tiaoguo";
          public static readonly string _zhandou_button_touxiang ="zhandou_button_touxiang";
          public static readonly string _zhandou_button_zhuzhen ="zhandou_button_zhuzhen";
          public static readonly string _zhandou_button_zidong ="zhandou_button_zidong";
          public static readonly string _zhandou_button_zidongzhong ="zhandou_button_zidongzhong";
          public static readonly string _zhandou_difangshengyu ="zhandou_difangshengyu";
          public static readonly string _zhandou_di_difang ="zhandou_di_difang";
          public static readonly string _zhandou_di_difang2 ="zhandou_di_difang2";
          public static readonly string _zhandou_di_kapai2 ="zhandou_di_kapai2";
          public static readonly string _zhandou_di_shijian ="zhandou_di_shijian";
          public static readonly string _zhandou_di_tishi ="zhandou_di_tishi";
          public static readonly string _zhandou_di_tishijian ="zhandou_di_tishijian";
          public static readonly string _zhandou_di_wofang ="zhandou_di_wofang";
          public static readonly string _zhandou_di_wofang2 ="zhandou_di_wofang2";
          public static readonly string _zhandou_di_xuanxiang ="zhandou_di_xuanxiang";
          public static readonly string _zhandou_di_xuanxiang2 ="zhandou_di_xuanxiang2";
          public static readonly string _zhandou_di_xuanxiang3 ="zhandou_di_xuanxiang3";
          public static readonly string _zhandou_di_xuanxiangjian ="zhandou_di_xuanxiangjian";
          public static readonly string _zhandou_di_xuetiao ="zhandou_di_xuetiao";
          public static readonly string _zhandou_di_xuetiao1 ="zhandou_di_xuetiao1";
          public static readonly string _zhandou_duihuakuang ="zhandou_duihuakuang";
          public static readonly string _zhandou_jindutiao_boss ="zhandou_jindutiao_boss";
          public static readonly string _zhandou_jindutiao_boss_texiao ="zhandou_jindutiao_boss_texiao";
          public static readonly string _zhandou_jindutiao_xiao ="zhandou_jindutiao_xiao";
          public static readonly string _zhandou_jingshi ="zhandou_jingshi";
          public static readonly string _zhandou_mz_1 ="zhandou_mz_1";
          public static readonly string _zhandou_mz_2 ="zhandou_mz_2";
          public static readonly string _zhandou_mz_3 ="zhandou_mz_3";
          public static readonly string _zhandou_mz_kaishi ="zhandou_mz_kaishi";
          public static readonly string _zhandou_ruchangji ="zhandou_ruchangji";
          public static readonly string _zhandou_shuliangdi ="zhandou_shuliangdi";
          public static readonly string _zhandou_xuetiao_bossxuetiao ="zhandou_xuetiao_bossxuetiao";
          public static readonly string _zhandou_xuetiao_di ="zhandou_xuetiao_di";
          public static readonly string _zhandou_xuetiao_di1 ="zhandou_xuetiao_di1";
          public static readonly string _zhandou_xuetiao_di2 ="zhandou_xuetiao_di2";
          public static readonly string _zhandou_xuetiao_di3 ="zhandou_xuetiao_di3";
          public static readonly string _zhandou_xuetiao_di4 ="zhandou_xuetiao_di4";
          public static readonly string _zhandou_xuetiao_difangcanxue ="zhandou_xuetiao_difangcanxue";
          public static readonly string _zhandou_xuetiao_difangxuetiao ="zhandou_xuetiao_difangxuetiao";
          public static readonly string _zhandou_xuetiao_gezi ="zhandou_xuetiao_gezi";
          public static readonly string _zhandou_xuetiao_jidicanxue ="zhandou_xuetiao_jidicanxue";
          public static readonly string _zhandou_xuetiao_jidixuetiao ="zhandou_xuetiao_jidixuetiao";
          public static readonly string _zhandou_xuetiao_nuqi ="zhandou_xuetiao_nuqi";
          public static readonly string _zhandou_xuetiao_pinzhi_bai ="zhandou_xuetiao_pinzhi_bai";
          public static readonly string _zhandou_xuetiao_pinzhi_cheng ="zhandou_xuetiao_pinzhi_cheng";
          public static readonly string _zhandou_xuetiao_pinzhi_di ="zhandou_xuetiao_pinzhi_di";
          public static readonly string _zhandou_xuetiao_pinzhi_hong ="zhandou_xuetiao_pinzhi_hong";
          public static readonly string _zhandou_xuetiao_pinzhi_jia ="zhandou_xuetiao_pinzhi_jia";
          public static readonly string _zhandou_xuetiao_pinzhi_lan ="zhandou_xuetiao_pinzhi_lan";
          public static readonly string _zhandou_xuetiao_pinzhi_lv ="zhandou_xuetiao_pinzhi_lv";
          public static readonly string _zhandou_xuetiao_pinzhi_zi ="zhandou_xuetiao_pinzhi_zi";
          public static readonly string _zhandou_xuetiao_wofangcanxue ="zhandou_xuetiao_wofangcanxue";
          public static readonly string _zhandou_xuetiao_wofangxuetiao ="zhandou_xuetiao_wofangxuetiao";

        }


        public class PetTreasureView : UIAtlasSpriteObject
        {
          public static readonly string _hadisi_fazhen ="hadisi_fazhen";
          public static readonly string _hadis_button_gongfeng ="hadis_button_gongfeng";
          public static readonly string _hads_baozang ="hads_baozang";
          public static readonly string _hads_button_guanbi ="hads_button_guanbi";
          public static readonly string _hads_di ="hads_di";
          public static readonly string _hads_di_baoshi ="hads_di_baoshi";
          public static readonly string _hads_faguangdi ="hads_faguangdi";
          public static readonly string _hads_gongfengmoling ="hads_gongfengmoling";
          public static readonly string _hads_hadisidi ="hads_hadisidi";
          public static readonly string _hads_hadisihuo ="hads_hadisihuo";
          public static readonly string _hads_hadisijuese ="hads_hadisijuese";
          public static readonly string _hads_huodongshijiandi ="hads_huodongshijiandi";
          public static readonly string _hads_jiludi ="hads_jiludi";
          public static readonly string _hads_qipaodi ="hads_qipaodi";

        }


        public class PetTurntableView : UIAtlasSpriteObject
        {
          public static readonly string _mljl_button_guanbi ="mljl_button_guanbi";
          public static readonly string _mljl_button_weixuan ="mljl_button_weixuan";
          public static readonly string _mljl_button_yixuan ="mljl_button_yixuan";
          public static readonly string _mljl_di ="mljl_di";
          public static readonly string _mljl_di_gl ="mljl_di_gl";
          public static readonly string _mljl_di_jl ="mljl_di_jl";
          public static readonly string _mljl_di_paihang ="mljl_di_paihang";
          public static readonly string _mljl_jifen ="mljl_jifen";
          public static readonly string _mljl_mingzidi ="mljl_mingzidi";
          public static readonly string _mljl_molingjianglin ="mljl_molingjianglin";
          public static readonly string _mwjl_button_yulan ="mwjl_button_yulan";

        }


        public class PetView : UIAtlasSpriteObject
        {
          public static readonly string _baixian_00000 ="baixian_00000";
          public static readonly string _common_di_jinengzhuangshi ="common_di_jinengzhuangshi";
          public static readonly string _common_di_mingcheng ="common_di_mingcheng";
          public static readonly string _common_di_mingzi ="common_di_mingzi";
          public static readonly string _common_di_tipsbiaoti ="common_di_tipsbiaoti";
          public static readonly string _common_di_zhanli ="common_di_zhanli";
          public static readonly string _common_fuzhuml ="common_fuzhuml";
          public static readonly string _common_icon_dengji ="common_icon_dengji";
          public static readonly string _common_icon_jiban1 ="common_icon_jiban1";
          public static readonly string _common_icon_jiban2 ="common_icon_jiban2";
          public static readonly string _common_icon_jiechu_1 ="common_icon_jiechu_1";
          public static readonly string _common_icon_jiechu_2 ="common_icon_jiechu_2";
          public static readonly string _common_icon_xingchen ="common_icon_xingchen";
          public static readonly string _common_icon_zhiyedi ="common_icon_zhiyedi";
          public static readonly string _common_jiantou_xiajiang ="common_jiantou_xiajiang";
          public static readonly string _common_jiban_jia ="common_jiban_jia";
          public static readonly string _common_jiban_jinengkuang ="common_jiban_jinengkuang";
          public static readonly string _common_jiban_jineng_mask ="common_jiban_jineng_mask";
          public static readonly string _common_meigeml ="common_meigeml";
          public static readonly string _common_mz_zl ="common_mz_zl";
          public static readonly string _common_tankeml ="common_tankeml";
          public static readonly string _common_yuanchengml ="common_yuanchengml";
          public static readonly string _common_zhanshiml ="common_zhanshiml";
          public static readonly string _cwfs_fengexian ="cwfs_fengexian";
          public static readonly string _cwsp_fenge ="cwsp_fenge";
          public static readonly string _cwsp_gz ="cwsp_gz";
          public static readonly string _cwsp_ml ="cwsp_ml";
          public static readonly string _cwsp_tishidi ="cwsp_tishidi";
          public static readonly string _cwsp_tishidig ="cwsp_tishidig";
          public static readonly string _cw_button_juexing ="cw_button_juexing";
          public static readonly string _cw_di_bsjj ="cw_di_bsjj";
          public static readonly string _cw_di_bsxiangqian ="cw_di_bsxiangqian";
          public static readonly string _cw_di_fuwenbeijing ="cw_di_fuwenbeijing";
          public static readonly string _cw_di_fuwenxiangqiankong1 ="cw_di_fuwenxiangqiankong1";
          public static readonly string _cw_di_fuwenxiangqiankong2 ="cw_di_fuwenxiangqiankong2";
          public static readonly string _cw_di_fuwenxiangqiankong3 ="cw_di_fuwenxiangqiankong3";
          public static readonly string _cw_di_fuwenxiangqiankong4 ="cw_di_fuwenxiangqiankong4";
          public static readonly string _cw_di_hui ="cw_di_hui";
          public static readonly string _cw_di_juexing ="cw_di_juexing";
          public static readonly string _cw_di_shuxing ="cw_di_shuxing";
          public static readonly string _cw_di_weizhishuijing ="cw_di_weizhishuijing";
          public static readonly string _cw_fenge ="cw_fenge";
          public static readonly string _cw_gongmdi ="cw_gongmdi";
          public static readonly string _cw_gongmdi2 ="cw_gongmdi2";
          public static readonly string _cw_gongming_liang ="cw_gongming_liang";
          public static readonly string _cw_gongming_liang_an ="cw_gongming_liang_an";
          public static readonly string _cw_gongm_biaotidi ="cw_gongm_biaotidi";
          public static readonly string _cw_icon_baoji ="cw_icon_baoji";
          public static readonly string _cw_icon_baoshang ="cw_icon_baoshang";
          public static readonly string _cw_icon_baoshi1 ="cw_icon_baoshi1";
          public static readonly string _cw_icon_baoshi2 ="cw_icon_baoshi2";
          public static readonly string _cw_icon_fangsheng1 ="cw_icon_fangsheng1";
          public static readonly string _cw_icon_fangsheng2 ="cw_icon_fangsheng2";
          public static readonly string _cw_icon_fangyu ="cw_icon_fangyu";
          public static readonly string _cw_icon_fuwen1 ="cw_icon_fuwen1";
          public static readonly string _cw_icon_fuwen2 ="cw_icon_fuwen2";
          public static readonly string _cw_icon_gongji ="cw_icon_gongji";
          public static readonly string _cw_icon_gongming1 ="cw_icon_gongming1";
          public static readonly string _cw_icon_gongming2 ="cw_icon_gongming2";
          public static readonly string _cw_icon_jiantou ="cw_icon_jiantou";
          public static readonly string _cw_icon_jinjie1 ="cw_icon_jinjie1";
          public static readonly string _cw_icon_jinjie2 ="cw_icon_jinjie2";
          public static readonly string _cw_icon_juexing1 ="cw_icon_juexing1";
          public static readonly string _cw_icon_juexing2 ="cw_icon_juexing2";
          public static readonly string _cw_icon_mingwen1 ="cw_icon_mingwen1";
          public static readonly string _cw_icon_mingwen2 ="cw_icon_mingwen2";
          public static readonly string _cw_icon_mingzhong ="cw_icon_mingzhong";
          public static readonly string _cw_icon_mubiao ="cw_icon_mubiao";
          public static readonly string _cw_icon_shanbi ="cw_icon_shanbi";
          public static readonly string _cw_icon_shengming ="cw_icon_shengming";
          public static readonly string _cw_icon_shengping ="cw_icon_shengping";
          public static readonly string _cw_icon_shudu ="cw_icon_shudu";
          public static readonly string _cw_icon_shuxing1 ="cw_icon_shuxing1";
          public static readonly string _cw_icon_shuxing2 ="cw_icon_shuxing2";
          public static readonly string _cw_icon_suipian1 ="cw_icon_suipian1";
          public static readonly string _cw_icon_suipian2 ="cw_icon_suipian2";
          public static readonly string _cw_icon_sxzl ="cw_icon_sxzl";
          public static readonly string _cw_icon_tujian1 ="cw_icon_tujian1";
          public static readonly string _cw_icon_tujian2 ="cw_icon_tujian2";
          public static readonly string _cw_icon_xiaosuo ="cw_icon_xiaosuo";
          public static readonly string _cw_jinduqiu ="cw_jinduqiu";
          public static readonly string _cw_jinengdengjidi ="cw_jinengdengjidi";
          public static readonly string _cw_juexing_bg ="cw_juexing_bg";
          public static readonly string _cw_juexing_bg1 ="cw_juexing_bg1";
          public static readonly string _cw_juexing_bg2 ="cw_juexing_bg2";
          public static readonly string _cw_juexing_bg2_h ="cw_juexing_bg2_h";
          public static readonly string _cw_juexing_bg2_lv ="cw_juexing_bg2_lv";
          public static readonly string _cw_juexing_bg5 ="cw_juexing_bg5";
          public static readonly string _cw_juexing_bg_glow1 ="cw_juexing_bg_glow1";
          public static readonly string _cw_leixingdi ="cw_leixingdi";
          public static readonly string _cw_mingwen_d2 ="cw_mingwen_d2";
          public static readonly string _cw_mingwen_k ="cw_mingwen_k";
          public static readonly string _cw_mz_bishaji ="cw_mz_bishaji";
          public static readonly string _cw_mz_jinhuaji ="cw_mz_jinhuaji";
          public static readonly string _cw_mz_ruchangji ="cw_mz_ruchangji";
          public static readonly string _cw_pinzhi_chuanshuo1 ="cw_pinzhi_chuanshuo1";
          public static readonly string _cw_pinzhi_chuanshuo2 ="cw_pinzhi_chuanshuo2";
          public static readonly string _cw_pinzhi_jingying1 ="cw_pinzhi_jingying1";
          public static readonly string _cw_pinzhi_jingying2 ="cw_pinzhi_jingying2";
          public static readonly string _cw_pinzhi_lv1 ="cw_pinzhi_lv1";
          public static readonly string _cw_pinzhi_putong1 ="cw_pinzhi_putong1";
          public static readonly string _cw_pinzhi_shishi1 ="cw_pinzhi_shishi1";
          public static readonly string _cw_pinzhi_shishi2 ="cw_pinzhi_shishi2";
          public static readonly string _cw_pinzhi_xiyou1 ="cw_pinzhi_xiyou1";
          public static readonly string _cw_pinzhi_xiyou2 ="cw_pinzhi_xiyou2";
          public static readonly string _cw_xingcdi ="cw_xingcdi";
          public static readonly string _cw_zhiwei_fuzhu ="cw_zhiwei_fuzhu";
          public static readonly string _cw_zhiwei_tanke ="cw_zhiwei_tanke";
          public static readonly string _cw_zhiwei_yuancheng ="cw_zhiwei_yuancheng";
          public static readonly string _cw_zhiwei_zhanshi ="cw_zhiwei_zhanshi";
          public static readonly string _cw_zuduizhong ="cw_zuduizhong";
          public static readonly string _fx_quan_Image ="fx_quan_Image";
          public static readonly string _grxx_ceng ="grxx_ceng";
          public static readonly string _grxx_lan ="grxx_lan";
          public static readonly string _grxx_lv ="grxx_lv";
          public static readonly string _grxx_zi ="grxx_zi";
          public static readonly string _jiban_bg ="jiban_bg";
          public static readonly string _jiban_di_huawen ="jiban_di_huawen";
          public static readonly string _jiban_di_xinxi ="jiban_di_xinxi";
          public static readonly string _jiban_mask ="jiban_mask";
          public static readonly string _jinhua_bg_mask ="jinhua_bg_mask";
          public static readonly string _jinhua_kuang ="jinhua_kuang";
          public static readonly string _jinjie_zhiyedi ="jinjie_zhiyedi";
          public static readonly string _jinjie_zhiyedi_xuanz ="jinjie_zhiyedi_xuanz";
          public static readonly string _juexingchenggong_di ="juexingchenggong_di";
          public static readonly string _juexingchenggong_mz ="juexingchenggong_mz";
          public static readonly string _juexingshibai_mz_juexing ="juexingshibai_mz_juexing";
          public static readonly string _moling_bg_xinxi ="moling_bg_xinxi";
          public static readonly string _moling_icon_jinhua ="moling_icon_jinhua";
          public static readonly string _moling_zuiqiangzhanli ="moling_zuiqiangzhanli";
          public static readonly string _qiu1 ="qiu1";
          public static readonly string _qiu2 ="qiu2";
          public static readonly string _qq ="qq";
          public static readonly string _taozhuangjihuochenggong ="taozhuangjihuochenggong";
          public static readonly string _taozhuangjihuochenggong_glow ="taozhuangjihuochenggong_glow";
          public static readonly string _uieff_jxcg_glow ="uieff_jxcg_glow";
          public static readonly string _wuqi_bg_tishi ="wuqi_bg_tishi";
          public static readonly string _wuqi_hecheng_bg ="wuqi_hecheng_bg";
          public static readonly string _xinjinneg_di1 ="xinjinneg_di1";
          public static readonly string _xinjinneg_di2 ="xinjinneg_di2";
          public static readonly string _xinjinneg_di3 ="xinjinneg_di3";
          public static readonly string _xinjinneg_di4 ="xinjinneg_di4";
          public static readonly string _xinjinneg_zi ="xinjinneg_zi";
          public static readonly string _yidacheng ="yidacheng";

        }


        public class PetView_NA : UIAtlasSpriteObject
        {
          public static readonly string _common_xld_bg_1 ="common_xld_bg_1";

        }


        public class PetWarcryEffectBg : UIAtlasSpriteObject
        {
          public static readonly string _ui_Killshot_4032_tex001 ="ui_Killshot_4032_tex001";
          public static readonly string _ui_Killshot_4032_tex002 ="ui_Killshot_4032_tex002";
          public static readonly string _zhandou_bqds_di ="zhandou_bqds_di";
          public static readonly string _zhandou_cszg_di ="zhandou_cszg_di";
          public static readonly string _zhandou_sjr_di ="zhandou_sjr_di";
          public static readonly string _zhandou_wejl_di ="zhandou_wejl_di";

        }


        public class PetWarcryEffectWord : UIAtlasSpriteObject
        {
          public static readonly string _zhandou_bqds_dh ="zhandou_bqds_dh";
          public static readonly string _zhandou_cszg_dh ="zhandou_cszg_dh";
          public static readonly string _zhandou_sjr_dh ="zhandou_sjr_dh";
          public static readonly string _zhandou_wejl_dh ="zhandou_wejl_dh";

        }


        public class PointInstance : UIAtlasSpriteObject
        {
          public static readonly string _hd_bg_jffb_glow1 ="hd_bg_jffb_glow1";
          public static readonly string _hd_bianwen ="hd_bianwen";
          public static readonly string _hd_huodongfuben_suo ="hd_huodongfuben_suo";
          public static readonly string _hd_icon_integral ="hd_icon_integral";
          public static readonly string _hd_icon_xian2 ="hd_icon_xian2";

        }


        public class PointInstance_NA : UIAtlasSpriteObject
        {
          public static readonly string _hd_bg_jffb ="hd_bg_jffb";

        }


        public class PopupMissionWindow : UIAtlasSpriteObject
        {
          public static readonly string _tongyong_button_guanbi ="tongyong_button_guanbi";
          public static readonly string _tongyong_fanli_button ="tongyong_fanli_button";
          public static readonly string _tongyong_fanli_cai1 ="tongyong_fanli_cai1";
          public static readonly string _tongyong_fanli_cai2 ="tongyong_fanli_cai2";
          public static readonly string _tongyong_fanli_cai3 ="tongyong_fanli_cai3";
          public static readonly string _tongyong_fanli_cai4 ="tongyong_fanli_cai4";
          public static readonly string _tongyong_fanli_chaozhi ="tongyong_fanli_chaozhi";
          public static readonly string _tongyong_fanli_di ="tongyong_fanli_di";
          public static readonly string _tongyong_fanli_jiangli ="tongyong_fanli_jiangli";
          public static readonly string _tongyong_fanli_ren ="tongyong_fanli_ren";
          public static readonly string _tongyong_fanli_shijian ="tongyong_fanli_shijian";

        }


        public class PrepareWar : UIAtlasSpriteObject
        {
          public static readonly string _beizhan_di_jineng ="beizhan_di_jineng";
          public static readonly string _beizhan_di_yizhufang ="beizhan_di_yizhufang";
          public static readonly string _beizhan_jdt ="beizhan_jdt";
          public static readonly string _beizhan_jdt2 ="beizhan_jdt2";
          public static readonly string _beizhan_jineng1 ="beizhan_jineng1";
          public static readonly string _beizhan_jineng2 ="beizhan_jineng2";
          public static readonly string _beizhan_jineng_miaoshu ="beizhan_jineng_miaoshu";
          public static readonly string _beizhan_Team1 ="beizhan_Team1";
          public static readonly string _beizhan_Team2 ="beizhan_Team2";
          public static readonly string _beizhan_Team3 ="beizhan_Team3";
          public static readonly string _common_di_biaoti1 ="common_di_biaoti1";
          public static readonly string _common_di_jineng2_xuanzhong ="common_di_jineng2_xuanzhong";
          public static readonly string _jiban_di_jiantou_hong ="jiban_di_jiantou_hong";
          public static readonly string _jiban_di_jiantou_huang ="jiban_di_jiantou_huang";
          public static readonly string _jiban_di_jiantou_lv ="jiban_di_jiantou_lv";
          public static readonly string _jiban_di_jiantou_zi ="jiban_di_jiantou_zi";
          public static readonly string _jingjichang_beizhan_shufengex ="jingjichang_beizhan_shufengex";
          public static readonly string _jingjichang_beizhan_weixuanzhong ="jingjichang_beizhan_weixuanzhong";
          public static readonly string _jingjichang_beizhan_xuanzhong ="jingjichang_beizhan_xuanzhong";

        }


        public class PrivilegeCard : UIAtlasSpriteObject
        {
          public static readonly string _tequan_dizuo_hong ="tequan_dizuo_hong";
          public static readonly string _tequan_dizuo_huang ="tequan_dizuo_huang";
          public static readonly string _tequan_di_hong ="tequan_di_hong";
          public static readonly string _tequan_di_huang ="tequan_di_huang";
          public static readonly string _tequan_frame_hong ="tequan_frame_hong";
          public static readonly string _tequan_frame_huang ="tequan_frame_huang";
          public static readonly string _tequan_frame_name_hong ="tequan_frame_name_hong";
          public static readonly string _tequan_frame_name_huang ="tequan_frame_name_huang";
          public static readonly string _tequan_icon_lan ="tequan_icon_lan";
          public static readonly string _tequan_icon_lv ="tequan_icon_lv";

        }


        public class QualifyingView : UIAtlasSpriteObject
        {
          public static readonly string _common_huizhang_1 ="common_huizhang_1";
          public static readonly string _common_huizhang_2 ="common_huizhang_2";
          public static readonly string _common_huizhang_3 ="common_huizhang_3";
          public static readonly string _common_huizhang_4 ="common_huizhang_4";
          public static readonly string _common_huizhang_5 ="common_huizhang_5";
          public static readonly string _common_huizhang_6 ="common_huizhang_6";
          public static readonly string _common_huizhang_7 ="common_huizhang_7";
          public static readonly string _pipei_dizuo_jingji ="pipei_dizuo_jingji";
          public static readonly string _pipei_flag ="pipei_flag";
          public static readonly string _pipei_frame_buff ="pipei_frame_buff";
          public static readonly string _pipei_frame_dengdai ="pipei_frame_dengdai";
          public static readonly string _pipei_frame_icon ="pipei_frame_icon";
          public static readonly string _pipei_frame_jiesuan ="pipei_frame_jiesuan";
          public static readonly string _pipei_frame_name ="pipei_frame_name";
          public static readonly string _pipei_frame_room ="pipei_frame_room";
          public static readonly string _pipei_frame_shengli ="pipei_frame_shengli";
          public static readonly string _pipei_frame_title ="pipei_frame_title";
          public static readonly string _pipei_frame_zhandou ="pipei_frame_zhandou";
          public static readonly string _pipei_icon_paiming ="pipei_icon_paiming";
          public static readonly string _pipei_line_fenge ="pipei_line_fenge";
          public static readonly string _pipei_text_tishi ="pipei_text_tishi";
          public static readonly string _pipei_yeqian_01 ="pipei_yeqian_01";
          public static readonly string _pipei_yeqian_02 ="pipei_yeqian_02";
          public static readonly string _ppjjc_duanwei_xz ="ppjjc_duanwei_xz";
          public static readonly string _ppjjc_icon_duanwei ="ppjjc_icon_duanwei";
          public static readonly string _ppjjc_jiangli2 ="ppjjc_jiangli2";
          public static readonly string _ppjjc_jiangli ="ppjjc_jiangli";
          public static readonly string _ppjjc_jiangli_guang ="ppjjc_jiangli_guang";
          public static readonly string _ppjjc_pipeizhong ="ppjjc_pipeizhong";
          public static readonly string _ppjjc_pip_di_1 ="ppjjc_pip_di_1";
          public static readonly string _ppjjc_pip_di_2 ="ppjjc_pip_di_2";
          public static readonly string _ppjjc_qizi ="ppjjc_qizi";
          public static readonly string _ppjjc_qizibt ="ppjjc_qizibt";
          public static readonly string _ppjjc_qizi_fenge ="ppjjc_qizi_fenge";
          public static readonly string _ppjjc_saijixianding ="ppjjc_saijixianding";
          public static readonly string _ppjjc_zhanshenzhidun ="ppjjc_zhanshenzhidun";
          public static readonly string _ppjj_duanwei2 ="ppjj_duanwei2";
          public static readonly string _ppjj_duanwei ="ppjj_duanwei";

        }


        public class QualifyingView_NA : UIAtlasSpriteObject
        {
          public static readonly string _ppjjc_bg ="ppjjc_bg";
          public static readonly string _ppjjc_duanwei_di ="ppjjc_duanwei_di";
          public static readonly string _ppjjc_jiangli_di ="ppjjc_jiangli_di";

        }


        public class RankActivityPage : UIAtlasSpriteObject
        {
          public static readonly string _hd_zlphb ="hd_zlphb";

        }


        public class ReadyFightViewNew : UIAtlasSpriteObject
        {
          public static readonly string _yz_zhanqian_biaotizs ="yz_zhanqian_biaotizs";
          public static readonly string _yz_zhanqian_di ="yz_zhanqian_di";
          public static readonly string _yz_zhanqian_di_hong ="yz_zhanqian_di_hong";
          public static readonly string _yz_zhanqian_di_hong2 ="yz_zhanqian_di_hong2";
          public static readonly string _yz_zhanqian_di_hong3 ="yz_zhanqian_di_hong3";
          public static readonly string _yz_zhanqian_di_lan ="yz_zhanqian_di_lan";
          public static readonly string _yz_zhanqian_di_lan2 ="yz_zhanqian_di_lan2";
          public static readonly string _yz_zhanqian_di_lan3 ="yz_zhanqian_di_lan3";
          public static readonly string _yz_zhanqian_di_shaixuan ="yz_zhanqian_di_shaixuan";
          public static readonly string _yz_zhanqian_lianzi ="yz_zhanqian_lianzi";
          public static readonly string _yz_zhanqian_tilidi ="yz_zhanqian_tilidi";

        }


        public class RechargeRebate : UIAtlasSpriteObject
        {
          public static readonly string _czfl_di ="czfl_di";
          public static readonly string _czfl_di1 ="czfl_di1";
          public static readonly string _czfl_di1_glow ="czfl_di1_glow";
          public static readonly string _czfl_di2 ="czfl_di2";
          public static readonly string _czfl_di3 ="czfl_di3";
          public static readonly string _czfl_mz1 ="czfl_mz1";
          public static readonly string _czfl_mz ="czfl_mz";

        }


        public class RechargeView : UIAtlasSpriteObject
        {
          public static readonly string _chongzhi_button ="chongzhi_button";
          public static readonly string _chongzhi_button1 ="chongzhi_button1";
          public static readonly string _chongzhi_button_free ="chongzhi_button_free";
          public static readonly string _chongzhi_button_gn ="chongzhi_button_gn";
          public static readonly string _chongzhi_di ="chongzhi_di";
          public static readonly string _chongzhi_di_bg1 ="chongzhi_di_bg1";
          public static readonly string _chongzhi_di_bg2 ="chongzhi_di_bg2";
          public static readonly string _chongzhi_di_bg3 ="chongzhi_di_bg3";
          public static readonly string _chongzhi_di_bg4 ="chongzhi_di_bg4";
          public static readonly string _chongzhi_di_tishi ="chongzhi_di_tishi";
          public static readonly string _chongzhi_di_zhezhao ="chongzhi_di_zhezhao";
          public static readonly string _chongzhi_icon_mojing_1 ="chongzhi_icon_mojing_1";
          public static readonly string _chongzhi_icon_mojing_2 ="chongzhi_icon_mojing_2";
          public static readonly string _chongzhi_icon_mojing_3 ="chongzhi_icon_mojing_3";
          public static readonly string _chongzhi_icon_mojing_4 ="chongzhi_icon_mojing_4";
          public static readonly string _chongzhi_icon_mojing_5 ="chongzhi_icon_mojing_5";
          public static readonly string _chongzhi_icon_mojing_6 ="chongzhi_icon_mojing_6";
          public static readonly string _chongzhi_icon_mojing_7 ="chongzhi_icon_mojing_7";
          public static readonly string _chongzhi_icon_mojing_8 ="chongzhi_icon_mojing_8";
          public static readonly string _chongzhi_kuangk1 ="chongzhi_kuangk1";
          public static readonly string _chongzhi_kuangk2 ="chongzhi_kuangk2";
          public static readonly string _chongzhi_libao_di ="chongzhi_libao_di";
          public static readonly string _chongzhi_libao_di_zhezhao ="chongzhi_libao_di_zhezhao";
          public static readonly string _chongzhi_ren ="chongzhi_ren";
          public static readonly string _chongzhi_ren1 ="chongzhi_ren1";
          public static readonly string _chongzhi_ren2 ="chongzhi_ren2";
          public static readonly string _chongzhi_ren3 ="chongzhi_ren3";
          public static readonly string _chongzhi_shouqin ="chongzhi_shouqin";
          public static readonly string _chongzhi_yk_1 ="chongzhi_yk_1";
          public static readonly string _chongzhi_yk_2 ="chongzhi_yk_2";
          public static readonly string _czfl_bg ="czfl_bg";
          public static readonly string _lb_mf ="lb_mf";
          public static readonly string _lb_mlrx ="lb_mlrx";
          public static readonly string _lb_xsfw ="lb_xsfw";
          public static readonly string _lb_xsml ="lb_xsml";
          public static readonly string _lb_xsqy ="lb_xsqy";
          public static readonly string _lb_xszh ="lb_xszh";
          public static readonly string _shangcheng1_zc ="shangcheng1_zc";
          public static readonly string _shangcheng_bg_banner ="shangcheng_bg_banner";
          public static readonly string _shangcheng_bg_daoju ="shangcheng_bg_daoju";
          public static readonly string _shangcheng_bg_dengji ="shangcheng_bg_dengji";
          public static readonly string _shangcheng_bg_fanbei ="shangcheng_bg_fanbei";
          public static readonly string _shangcheng_bg_xinxi ="shangcheng_bg_xinxi";
          public static readonly string _shangcheng_button_huang ="shangcheng_button_huang";
          public static readonly string _shangcheng_cwzgd ="shangcheng_cwzgd";
          public static readonly string _shangcheng_guang ="shangcheng_guang";
          public static readonly string _shangcheng_icon_vip ="shangcheng_icon_vip";
          public static readonly string _shangcheng_scfb ="shangcheng_scfb";
          public static readonly string _shangcheng_tequan ="shangcheng_tequan";
          public static readonly string _shangcheng_tq ="shangcheng_tq";
          public static readonly string _shangcheng_zc ="shangcheng_zc";
          public static readonly string _yk_cz1 ="yk_cz1";
          public static readonly string _yk_cz ="yk_cz";
          public static readonly string _yk_lb1 ="yk_lb1";
          public static readonly string _yk_lb ="yk_lb";
          public static readonly string _yk_tq1 ="yk_tq1";
          public static readonly string _yk_tqk1 ="yk_tqk1";
          public static readonly string _yk_tqk ="yk_tqk";
          public static readonly string _yk_tq ="yk_tq";
          public static readonly string _yk_yk1 ="yk_yk1";
          public static readonly string _yk_yk ="yk_yk";
          public static readonly string _zhifu_weixin ="zhifu_weixin";
          public static readonly string _zhifu_zhifubao ="zhifu_zhifubao";

        }


        public class RechargeView_NA : UIAtlasSpriteObject
        {
          public static readonly string _chongzhi_di_bg ="chongzhi_di_bg";
          public static readonly string _chongzhi_kuangk ="chongzhi_kuangk";

        }


        public class RedPacketView : UIAtlasSpriteObject
        {
          public static readonly string _ryzl_bantoudi ="ryzl_bantoudi";
          public static readonly string _ryzl_dabohongbaoyu ="ryzl_dabohongbaoyu";
          public static readonly string _ryzl_daojishiguang ="ryzl_daojishiguang";
          public static readonly string _ryzl_guangxian ="ryzl_guangxian";
          public static readonly string _ryzl_hongbaoyudi ="ryzl_hongbaoyudi";
          public static readonly string _ryzl_hongbaoyu_button ="ryzl_hongbaoyu_button";

        }


        public class ResourceBattleView : UIAtlasSpriteObject
        {
          public static readonly string _zyfb_fengexian ="zyfb_fengexian";
          public static readonly string _zyfb_fubenfuwen ="zyfb_fubenfuwen";
          public static readonly string _zyfb_fubenjuexing ="zyfb_fubenjuexing";
          public static readonly string _zyfb_fubenmoshi ="zyfb_fubenmoshi";
          public static readonly string _zyfb_fuben_linghun ="zyfb_fuben_linghun";
          public static readonly string _zyfb_fuben_shengming ="zyfb_fuben_shengming";
          public static readonly string _zyfb_zhezhao ="zyfb_zhezhao";

        }


        public class ResourceBattleView_NA : UIAtlasSpriteObject
        {
          public static readonly string _zyfb_bg ="zyfb_bg";

        }


        public class RoleInfo : UIAtlasSpriteObject
        {
          public static readonly string _common_button_bianji ="common_button_bianji";
          public static readonly string _common_di_vip ="common_di_vip";
          public static readonly string _common_di_vip3 ="common_di_vip3";
          public static readonly string _eff_common_di_vip_01 ="eff_common_di_vip_01";
          public static readonly string _fankui2_mz ="fankui2_mz";
          public static readonly string _fankui_mz ="fankui_mz";
          public static readonly string _grxx_diyiming_jiangbei ="grxx_diyiming_jiangbei";
          public static readonly string _grxx_di_cheng ="grxx_di_cheng";
          public static readonly string _grxx_di_dengji ="grxx_di_dengji";
          public static readonly string _grxx_di_hong ="grxx_di_hong";
          public static readonly string _grxx_di_lan ="grxx_di_lan";
          public static readonly string _grxx_di_touxiangk ="grxx_di_touxiangk";
          public static readonly string _grxx_di_touxiangkuang ="grxx_di_touxiangkuang";
          public static readonly string _grxx_di_zi ="grxx_di_zi";
          public static readonly string _grxx_fengexian ="grxx_fengexian";
          public static readonly string _grxx_icon_duihuan ="grxx_icon_duihuan";
          public static readonly string _grxx_icon_gantanhao ="grxx_icon_gantanhao";
          public static readonly string _grxx_icon_jiemian ="grxx_icon_jiemian";
          public static readonly string _grxx_icon_kefu ="grxx_icon_kefu";
          public static readonly string _grxx_icon_renzhengchenggong ="grxx_icon_renzhengchenggong";
          public static readonly string _grxx_icon_tuisong ="grxx_icon_tuisong";
          public static readonly string _grxx_icon_yinxiao ="grxx_icon_yinxiao";
          public static readonly string _grxx_icon_yinyue ="grxx_icon_yinyue";
          public static readonly string _grxx_icon_yuyan ="grxx_icon_yuyan";
          public static readonly string _grxx_mz_chenghao2 ="grxx_mz_chenghao2";
          public static readonly string _grxx_mz_chenghao ="grxx_mz_chenghao";
          public static readonly string _grxx_mz_huobankongjian ="grxx_mz_huobankongjian";
          public static readonly string _grxx_mz_touxiang2 ="grxx_mz_touxiang2";
          public static readonly string _grxx_mz_touxiangkuang2 ="grxx_mz_touxiangkuang2";
          public static readonly string _grxx_mz_touxiangkuang ="grxx_mz_touxiangkuang";
          public static readonly string _grxx_mz_touxiang ="grxx_mz_touxiang";
          public static readonly string _grxx_mz_xitongshezhi ="grxx_mz_xitongshezhi";
          public static readonly string _grxx_mz_zhanghaoshezhi ="grxx_mz_zhanghaoshezhi";
          public static readonly string _grxx_xuankuang ="grxx_xuankuang";
          public static readonly string _grxx_xuankuangdi ="grxx_xuankuangdi";
          public static readonly string _leitai_fengexian ="leitai_fengexian";
          public static readonly string _leitai_frame_changci ="leitai_frame_changci";
          public static readonly string _leitai_frame_dian ="leitai_frame_dian";
          public static readonly string _leitai_frame_info ="leitai_frame_info";
          public static readonly string _leitai_frame_info02 ="leitai_frame_info02";
          public static readonly string _leitai_frame_rongyu ="leitai_frame_rongyu";
          public static readonly string _leitai_text_01 ="leitai_text_01";
          public static readonly string _leitai_text_02 ="leitai_text_02";
          public static readonly string _leitai_xinxi_bg ="leitai_xinxi_bg";
          public static readonly string _shezhi2_mz ="shezhi2_mz";
          public static readonly string _shezhi_mz ="shezhi_mz";
          public static readonly string _xinxi2_mz ="xinxi2_mz";
          public static readonly string _xinxi_mz ="xinxi_mz";

        }


        public class RolelvUP : UIAtlasSpriteObject
        {
          public static readonly string _czgj_jiesuo_ren_3 ="czgj_jiesuo_ren_3";
          public static readonly string _czgj_jueseshengji ="czgj_jueseshengji";

        }


        public class RuneTreasure : UIAtlasSpriteObject
        {
          public static readonly string _fwmz_bg_gx1 ="fwmz_bg_gx1";
          public static readonly string _fwmz_bg_gx2 ="fwmz_bg_gx2";
          public static readonly string _fwmz_bg_gx3 ="fwmz_bg_gx3";
          public static readonly string _fwmz_bg_xx1 ="fwmz_bg_xx1";
          public static readonly string _fwmz_bg_xx2 ="fwmz_bg_xx2";
          public static readonly string _fwmz_bg_xx3 ="fwmz_bg_xx3";
          public static readonly string _fwmz_bg_xx4 ="fwmz_bg_xx4";
          public static readonly string _fwmz_bt ="fwmz_bt";
          public static readonly string _fwmz_di_chengfw ="fwmz_di_chengfw";
          public static readonly string _fwmz_di_cishu1 ="fwmz_di_cishu1";
          public static readonly string _fwmz_di_cishu2 ="fwmz_di_cishu2";
          public static readonly string _fwmz_di_fuwen ="fwmz_di_fuwen";
          public static readonly string _fwmz_di_hongfw ="fwmz_di_hongfw";
          public static readonly string _fwmz_di_lanfw ="fwmz_di_lanfw";
          public static readonly string _fwmz_di_liebiao ="fwmz_di_liebiao";
          public static readonly string _fwmz_di_lvfw ="fwmz_di_lvfw";
          public static readonly string _fwmz_di_zifw ="fwmz_di_zifw";
          public static readonly string _fwmz_guang ="fwmz_guang";
          public static readonly string _fwmz_icon_fl ="fwmz_icon_fl";
          public static readonly string _fwmz_jdt1 ="fwmz_jdt1";
          public static readonly string _fwmz_jdt2 ="fwmz_jdt2";
          public static readonly string _fwmz_mz ="fwmz_mz";

        }


        public class RuneTreasure_NA : UIAtlasSpriteObject
        {
          public static readonly string _fwmz_bg ="fwmz_bg";

        }


        public class ScratchFunPage : UIAtlasSpriteObject
        {
          public static readonly string _ggl_guajiangqu ="ggl_guajiangqu";
          public static readonly string _ggl_guajiangqudi ="ggl_guajiangqudi";
          public static readonly string _hd_bobaodi ="hd_bobaodi";
          public static readonly string _hd_guaguale ="hd_guaguale";

        }


        public class SelectOnePetView : UIAtlasSpriteObject
        {
          public static readonly string _yindao_sanxuanyi_kapai1 ="yindao_sanxuanyi_kapai1";
          public static readonly string _yindao_sanxuanyi_kapai2 ="yindao_sanxuanyi_kapai2";
          public static readonly string _yindao_sanxuanyi_kapai3 ="yindao_sanxuanyi_kapai3";
          public static readonly string _yindao_sanxuanyi_xuanzhong ="yindao_sanxuanyi_xuanzhong";
          public static readonly string _yindao_sanxuanyi_zhiyedi ="yindao_sanxuanyi_zhiyedi";

        }


        public class SevenDaySignIn : UIAtlasSpriteObject
        {
          public static readonly string _qiandao_baoxiang ="qiandao_baoxiang";
          public static readonly string _qiandao_bg_guangxiao ="qiandao_bg_guangxiao";
          public static readonly string _qiandao_biaoti ="qiandao_biaoti";
          public static readonly string _qiandao_di14tian ="qiandao_di14tian";
          public static readonly string _qiandao_di7tian ="qiandao_di7tian";
          public static readonly string _qiandao_kapai ="qiandao_kapai";
          public static readonly string _qiandao_molingbaoxiang ="qiandao_molingbaoxiang";
          public static readonly string _qrqd_button ="qrqd_button";
          public static readonly string _qrqd ="qrqd";
          public static readonly string _qrqd_di2 ="qrqd_di2";
          public static readonly string _qrqd_di3 ="qrqd_di3";
          public static readonly string _qrqd_di_fazhen ="qrqd_di_fazhen";

        }


        public class Shengyuanshuxing_NA : UIAtlasSpriteObject
        {
          public static readonly string _shengyuanshuxing_bg ="shengyuanshuxing_bg";

        }


        public class Shengyuanzhanshi_NA : UIAtlasSpriteObject
        {
          public static readonly string _shengyuanzhanshi_bg ="shengyuanzhanshi_bg";

        }


        public class Shoping : UIAtlasSpriteObject
        {
          public static readonly string _heianshichang2_mz ="heianshichang2_mz";
          public static readonly string _heianshichang_mz ="heianshichang_mz";
          public static readonly string _huodongshangdian1_mz ="huodongshangdian1_mz";
          public static readonly string _huodongshangdian2_mz ="huodongshangdian2_mz";
          public static readonly string _jingjishangdian1_mz ="jingjishangdian1_mz";
          public static readonly string _jingjishangdian2_mz ="jingjishangdian2_mz";
          public static readonly string _jingpinshangdian1_mz ="jingpinshangdian1_mz";
          public static readonly string _jingpinshangdian2_mz ="jingpinshangdian2_mz";
          public static readonly string _leitaishangdian_di_vip ="leitaishangdian_di_vip";
          public static readonly string _lfxw_daojishi ="lfxw_daojishi";
          public static readonly string _lfxw_di_shengyu ="lfxw_di_shengyu";
          public static readonly string _lfxw_di_tejai ="lfxw_di_tejai";
          public static readonly string _lfxw_icon_xiyou ="lfxw_icon_xiyou";
          public static readonly string _liufangxiaowu2_mz ="liufangxiaowu2_mz";
          public static readonly string _liufangxiaowu_mz ="liufangxiaowu_mz";
          public static readonly string _molingshichang2_mz ="molingshichang2_mz";
          public static readonly string _molingshichang_mz ="molingshichang_mz";
          public static readonly string _mwsl_shop_di_liebiao ="mwsl_shop_di_liebiao";
          public static readonly string _xukongshangdian2_mz ="xukongshangdian2_mz";
          public static readonly string _xukongshangdian_mz ="xukongshangdian_mz";
          public static readonly string _yongqishichang2_mz ="yongqishichang2_mz";
          public static readonly string _yongqishichang_mz ="yongqishichang_mz";
          public static readonly string _yuanzhengshangdian2_mz ="yuanzhengshangdian2_mz";
          public static readonly string _yuanzhengshangdian_mz ="yuanzhengshangdian_mz";

        }


        public class Shoping_NA : UIAtlasSpriteObject
        {
          public static readonly string _lfxw_di ="lfxw_di";

        }


        public class ShuraArenaView : UIAtlasSpriteObject
        {
          public static readonly string _common_button_tiaozhan ="common_button_tiaozhan";
          public static readonly string _common_icon_bofang ="common_icon_bofang";
          public static readonly string _common_icon_shengli ="common_icon_shengli";
          public static readonly string _common_icon_sibai ="common_icon_sibai";
          public static readonly string _mfwz_1 ="mfwz_1";
          public static readonly string _mfwz_2 ="mfwz_2";
          public static readonly string _mfwz_pwts ="mfwz_pwts";
          public static readonly string _mfwz_pwxj ="mfwz_pwxj";
          public static readonly string _wangzuoo_adron_dizuo01 ="wangzuoo_adron_dizuo01";
          public static readonly string _wangzuoo_adron_dizuo02 ="wangzuoo_adron_dizuo02";
          public static readonly string _wangzuoo_adron_dizuo03 ="wangzuoo_adron_dizuo03";
          public static readonly string _wangzuoo_adron_dizuo04 ="wangzuoo_adron_dizuo04";
          public static readonly string _wangzuoo_adron_quyu01 ="wangzuoo_adron_quyu01";
          public static readonly string _wangzuoo_adron_quyu02 ="wangzuoo_adron_quyu02";
          public static readonly string _wangzuoo_adron_quyu03 ="wangzuoo_adron_quyu03";
          public static readonly string _wangzuoo_adron_rukou ="wangzuoo_adron_rukou";
          public static readonly string _wangzuoo_adron_xiaoquyu02 ="wangzuoo_adron_xiaoquyu02";
          public static readonly string _wangzuoo_btn_tiaozhan ="wangzuoo_btn_tiaozhan";
          public static readonly string _wangzuoo_flag_xinxi ="wangzuoo_flag_xinxi";
          public static readonly string _wangzuoo_frame_info02 ="wangzuoo_frame_info02";
          public static readonly string _wangzuoo_frame_jiacheng ="wangzuoo_frame_jiacheng";
          public static readonly string _wangzuoo_frame_name ="wangzuoo_frame_name";
          public static readonly string _wangzuoo_frame_paihang ="wangzuoo_frame_paihang";
          public static readonly string _wangzuoo_frame_paihang02 ="wangzuoo_frame_paihang02";
          public static readonly string _wangzuoo_frame_quyu01 ="wangzuoo_frame_quyu01";
          public static readonly string _wangzuoo_frame_quyu02 ="wangzuoo_frame_quyu02";
          public static readonly string _wangzuoo_frame_quyu03 ="wangzuoo_frame_quyu03";
          public static readonly string _wangzuoo_frame_rukou ="wangzuoo_frame_rukou";
          public static readonly string _wangzuoo_frame_talk01 ="wangzuoo_frame_talk01";
          public static readonly string _wangzuoo_frame_talk02 ="wangzuoo_frame_talk02";
          public static readonly string _wangzuoo_frame_zhuli ="wangzuoo_frame_zhuli";
          public static readonly string _wangzuoo_icon_zhuli ="wangzuoo_icon_zhuli";
          public static readonly string _wangzuoo_line_fenge ="wangzuoo_line_fenge";
          public static readonly string _wangzuoo_mengban_xiaoquyu02 ="wangzuoo_mengban_xiaoquyu02";
          public static readonly string _wangzuo_button_tiaozhan ="wangzuo_button_tiaozhan";
          public static readonly string _wangzuo_frame_icon ="wangzuo_frame_icon";
          public static readonly string _wangzuo_frame_title ="wangzuo_frame_title";
          public static readonly string _xiuluojianyu_zhedang_00 ="xiuluojianyu_zhedang_00";
          public static readonly string _xlxlc_guang ="xlxlc_guang";
          public static readonly string _xlxlc_icon_jilu ="xlxlc_icon_jilu";
          public static readonly string _xlxlc_icon_zrzs ="xlxlc_icon_zrzs";
          public static readonly string _xlxlc_TAB ="xlxlc_TAB";
          public static readonly string _xlxlc_TAB_xz ="xlxlc_TAB_xz";
          public static readonly string _xlxlc_touxiang_1 ="xlxlc_touxiang_1";
          public static readonly string _xlxlc_touxiang_bg ="xlxlc_touxiang_bg";
          public static readonly string _xuyuan_jindu_dian ="xuyuan_jindu_dian";

        }


        public class ShuraArenaView_NA : UIAtlasSpriteObject
        {
          public static readonly string _wangzuo_bg ="wangzuo_bg";

        }


        public class SkillIcon : UIAtlasSpriteObject
        {
          public static readonly string _diyu_1 ="diyu_1";
          public static readonly string _diyu_2 ="diyu_2";
          public static readonly string _diyu_3 ="diyu_3";
          public static readonly string _diyu_4 ="diyu_4";
          public static readonly string _diyu_5 ="diyu_5";
          public static readonly string _diyu_6 ="diyu_6";
          public static readonly string _diyu_high_1 ="diyu_high_1";
          public static readonly string _diyu_high_2 ="diyu_high_2";
          public static readonly string _diyu_high_3 ="diyu_high_3";
          public static readonly string _diyu_high_4 ="diyu_high_4";
          public static readonly string _diyu_high_5 ="diyu_high_5";
          public static readonly string _diyu_high_6 ="diyu_high_6";
          public static readonly string _diyu_high_7 ="diyu_high_7";
          public static readonly string _manhuang_1 ="manhuang_1";
          public static readonly string _manhuang_2 ="manhuang_2";
          public static readonly string _manhuang_3 ="manhuang_3";
          public static readonly string _manhuang_high_1 ="manhuang_high_1";
          public static readonly string _manhuang_high_10 ="manhuang_high_10";
          public static readonly string _manhuang_high_2 ="manhuang_high_2";
          public static readonly string _manhuang_high_3 ="manhuang_high_3";
          public static readonly string _manhuang_high_4 ="manhuang_high_4";
          public static readonly string _manhuang_high_5 ="manhuang_high_5";
          public static readonly string _manhuang_high_6 ="manhuang_high_6";
          public static readonly string _manhuang_high_7 ="manhuang_high_7";
          public static readonly string _manhuang_high_8 ="manhuang_high_8";
          public static readonly string _manhuang_high_9 ="manhuang_high_9";
          public static readonly string _shenyuan_1 ="shenyuan_1";
          public static readonly string _shenyuan_2 ="shenyuan_2";
          public static readonly string _shenyuan_3 ="shenyuan_3";
          public static readonly string _shenyuan_4 ="shenyuan_4";
          public static readonly string _shenyuan_5 ="shenyuan_5";
          public static readonly string _shenyuan_high_1 ="shenyuan_high_1";
          public static readonly string _shenyuan_high_2 ="shenyuan_high_2";
          public static readonly string _shenyuan_high_3 ="shenyuan_high_3";
          public static readonly string _shenyuan_high_4 ="shenyuan_high_4";
          public static readonly string _shenyuan_high_5 ="shenyuan_high_5";
          public static readonly string _shenyuan_high_6 ="shenyuan_high_6";
          public static readonly string _shenyuan_high_7 ="shenyuan_high_7";
          public static readonly string _shenyuan_high_8 ="shenyuan_high_8";
          public static readonly string _skill1_1000 ="skill1_1000";
          public static readonly string _skill1_1001 ="skill1_1001";
          public static readonly string _skill1_1002 ="skill1_1002";
          public static readonly string _skill1_1003 ="skill1_1003";
          public static readonly string _skill1_1004 ="skill1_1004";
          public static readonly string _skill1_1005 ="skill1_1005";
          public static readonly string _skill1_1006 ="skill1_1006";
          public static readonly string _skill1_1007 ="skill1_1007";
          public static readonly string _skill1_1008 ="skill1_1008";
          public static readonly string _skill1_1009 ="skill1_1009";
          public static readonly string _skill1_1010 ="skill1_1010";
          public static readonly string _skill1_1011 ="skill1_1011";
          public static readonly string _skill1_1012 ="skill1_1012";
          public static readonly string _skill1_1013 ="skill1_1013";
          public static readonly string _skill1_1014 ="skill1_1014";
          public static readonly string _skill1_1015 ="skill1_1015";
          public static readonly string _skill1_1016 ="skill1_1016";
          public static readonly string _skill1_1017 ="skill1_1017";
          public static readonly string _skill1_2000 ="skill1_2000";
          public static readonly string _skill1_2001 ="skill1_2001";
          public static readonly string _skill1_2002 ="skill1_2002";
          public static readonly string _skill1_2003 ="skill1_2003";
          public static readonly string _skill1_2004 ="skill1_2004";
          public static readonly string _skill1_2005 ="skill1_2005";
          public static readonly string _skill1_2006 ="skill1_2006";
          public static readonly string _skill1_2007 ="skill1_2007";
          public static readonly string _skill1_2008 ="skill1_2008";
          public static readonly string _skill1_2009 ="skill1_2009";
          public static readonly string _skill1_2010 ="skill1_2010";
          public static readonly string _skill1_2011 ="skill1_2011";
          public static readonly string _skill1_2012 ="skill1_2012";
          public static readonly string _skill1_2013 ="skill1_2013";
          public static readonly string _skill1_2014 ="skill1_2014";
          public static readonly string _skill1_2015 ="skill1_2015";
          public static readonly string _skill1_2016 ="skill1_2016";
          public static readonly string _skill1_2017 ="skill1_2017";
          public static readonly string _skill1_2018 ="skill1_2018";
          public static readonly string _skill1_2019 ="skill1_2019";
          public static readonly string _skill1_3000 ="skill1_3000";
          public static readonly string _skill1_3001 ="skill1_3001";
          public static readonly string _skill1_3003 ="skill1_3003";
          public static readonly string _skill1_3004 ="skill1_3004";
          public static readonly string _skill1_3005 ="skill1_3005";
          public static readonly string _skill1_3006 ="skill1_3006";
          public static readonly string _skill1_3007 ="skill1_3007";
          public static readonly string _skill1_3008 ="skill1_3008";
          public static readonly string _skill1_3009 ="skill1_3009";
          public static readonly string _skill1_3010 ="skill1_3010";
          public static readonly string _skill1_3011 ="skill1_3011";
          public static readonly string _skill1_3012 ="skill1_3012";
          public static readonly string _skill1_3013 ="skill1_3013";
          public static readonly string _skill1_3014 ="skill1_3014";
          public static readonly string _skill1_3015 ="skill1_3015";
          public static readonly string _skill1_3016 ="skill1_3016";
          public static readonly string _skill1_3017 ="skill1_3017";
          public static readonly string _skill1_3018 ="skill1_3018";
          public static readonly string _skill1_3019 ="skill1_3019";
          public static readonly string _skill1_3020 ="skill1_3020";
          public static readonly string _skill1_3021 ="skill1_3021";
          public static readonly string _skill1_4000 ="skill1_4000";
          public static readonly string _skill1_4001 ="skill1_4001";
          public static readonly string _skill1_4002 ="skill1_4002";
          public static readonly string _skill1_4003 ="skill1_4003";
          public static readonly string _skill1_4004 ="skill1_4004";
          public static readonly string _skill1_4005 ="skill1_4005";
          public static readonly string _skill1_4006 ="skill1_4006";
          public static readonly string _skill1_4007 ="skill1_4007";
          public static readonly string _skill1_4008 ="skill1_4008";
          public static readonly string _skill1_4009 ="skill1_4009";
          public static readonly string _skill1_4010 ="skill1_4010";
          public static readonly string _skill1_4011 ="skill1_4011";
          public static readonly string _skill1_4012 ="skill1_4012";
          public static readonly string _skill1_4013 ="skill1_4013";
          public static readonly string _skill1_4014 ="skill1_4014";
          public static readonly string _skill1_4015 ="skill1_4015";
          public static readonly string _skill1_4016 ="skill1_4016";
          public static readonly string _skill1_4017 ="skill1_4017";
          public static readonly string _skill1_4018 ="skill1_4018";
          public static readonly string _skill1_4019 ="skill1_4019";
          public static readonly string _skill1_4020 ="skill1_4020";
          public static readonly string _skill1_4021 ="skill1_4021";
          public static readonly string _skill1_4022 ="skill1_4022";
          public static readonly string _skill1_4023 ="skill1_4023";
          public static readonly string _skill1_4024 ="skill1_4024";
          public static readonly string _skill1_4025 ="skill1_4025";
          public static readonly string _skill1_4026 ="skill1_4026";
          public static readonly string _skill1_4027 ="skill1_4027";
          public static readonly string _skill1_4028 ="skill1_4028";
          public static readonly string _skill1_4029 ="skill1_4029";
          public static readonly string _skill1_4030 ="skill1_4030";
          public static readonly string _skill1_4031 ="skill1_4031";
          public static readonly string _skill1_4032 ="skill1_4032";
          public static readonly string _skill1_4033 ="skill1_4033";
          public static readonly string _skill1_4034 ="skill1_4034";
          public static readonly string _skill1_4035 ="skill1_4035";
          public static readonly string _skill1_4036 ="skill1_4036";
          public static readonly string _skill1_4037 ="skill1_4037";
          public static readonly string _skill1_4038 ="skill1_4038";
          public static readonly string _skill1_4039 ="skill1_4039";
          public static readonly string _skill1_4040 ="skill1_4040";
          public static readonly string _skill2_1000 ="skill2_1000";
          public static readonly string _skill2_1001 ="skill2_1001";
          public static readonly string _skill2_1002 ="skill2_1002";
          public static readonly string _skill2_1003 ="skill2_1003";
          public static readonly string _skill2_1004 ="skill2_1004";
          public static readonly string _skill2_1005 ="skill2_1005";
          public static readonly string _skill2_1006 ="skill2_1006";
          public static readonly string _skill2_1007 ="skill2_1007";
          public static readonly string _skill2_1008 ="skill2_1008";
          public static readonly string _skill2_1009 ="skill2_1009";
          public static readonly string _skill2_1010 ="skill2_1010";
          public static readonly string _skill2_1011 ="skill2_1011";
          public static readonly string _skill2_1012 ="skill2_1012";
          public static readonly string _skill2_1013 ="skill2_1013";
          public static readonly string _skill2_1014 ="skill2_1014";
          public static readonly string _skill2_1015 ="skill2_1015";
          public static readonly string _skill2_1016 ="skill2_1016";
          public static readonly string _skill2_1017 ="skill2_1017";
          public static readonly string _skill2_2000 ="skill2_2000";
          public static readonly string _skill2_2001 ="skill2_2001";
          public static readonly string _skill2_2002 ="skill2_2002";
          public static readonly string _skill2_2003 ="skill2_2003";
          public static readonly string _skill2_2004 ="skill2_2004";
          public static readonly string _skill2_2005 ="skill2_2005";
          public static readonly string _skill2_2006 ="skill2_2006";
          public static readonly string _skill2_2007 ="skill2_2007";
          public static readonly string _skill2_2008 ="skill2_2008";
          public static readonly string _skill2_2009 ="skill2_2009";
          public static readonly string _skill2_2010 ="skill2_2010";
          public static readonly string _skill2_2011 ="skill2_2011";
          public static readonly string _skill2_2012 ="skill2_2012";
          public static readonly string _skill2_2013 ="skill2_2013";
          public static readonly string _skill2_2014 ="skill2_2014";
          public static readonly string _skill2_2015 ="skill2_2015";
          public static readonly string _skill2_2016 ="skill2_2016";
          public static readonly string _skill2_2017 ="skill2_2017";
          public static readonly string _skill2_2018 ="skill2_2018";
          public static readonly string _skill2_2019 ="skill2_2019";
          public static readonly string _skill2_3000 ="skill2_3000";
          public static readonly string _skill2_3001 ="skill2_3001";
          public static readonly string _skill2_3002 ="skill2_3002";
          public static readonly string _skill2_3003 ="skill2_3003";
          public static readonly string _skill2_3004 ="skill2_3004";
          public static readonly string _skill2_3005 ="skill2_3005";
          public static readonly string _skill2_3006 ="skill2_3006";
          public static readonly string _skill2_3007 ="skill2_3007";
          public static readonly string _skill2_3008 ="skill2_3008";
          public static readonly string _skill2_3009 ="skill2_3009";
          public static readonly string _skill2_3010 ="skill2_3010";
          public static readonly string _skill2_3011 ="skill2_3011";
          public static readonly string _skill2_3012 ="skill2_3012";
          public static readonly string _skill2_3013 ="skill2_3013";
          public static readonly string _skill2_3014 ="skill2_3014";
          public static readonly string _skill2_3015 ="skill2_3015";
          public static readonly string _skill2_3016 ="skill2_3016";
          public static readonly string _skill2_3017 ="skill2_3017";
          public static readonly string _skill2_3018 ="skill2_3018";
          public static readonly string _skill2_3019 ="skill2_3019";
          public static readonly string _skill2_3020 ="skill2_3020";
          public static readonly string _skill2_3021 ="skill2_3021";
          public static readonly string _skill2_4000 ="skill2_4000";
          public static readonly string _skill2_4001 ="skill2_4001";
          public static readonly string _skill2_4002 ="skill2_4002";
          public static readonly string _skill2_4003 ="skill2_4003";
          public static readonly string _skill2_4004 ="skill2_4004";
          public static readonly string _skill2_4005 ="skill2_4005";
          public static readonly string _skill2_4006 ="skill2_4006";
          public static readonly string _skill2_4007 ="skill2_4007";
          public static readonly string _skill2_4008 ="skill2_4008";
          public static readonly string _skill2_4009 ="skill2_4009";
          public static readonly string _skill2_4010 ="skill2_4010";
          public static readonly string _skill2_4011 ="skill2_4011";
          public static readonly string _skill2_4012 ="skill2_4012";
          public static readonly string _skill2_4013 ="skill2_4013";
          public static readonly string _skill2_4014 ="skill2_4014";
          public static readonly string _skill2_4015 ="skill2_4015";
          public static readonly string _skill2_4016 ="skill2_4016";
          public static readonly string _skill2_4017 ="skill2_4017";
          public static readonly string _skill2_4018 ="skill2_4018";
          public static readonly string _skill2_4019 ="skill2_4019";
          public static readonly string _skill2_4020 ="skill2_4020";
          public static readonly string _skill2_4021 ="skill2_4021";
          public static readonly string _skill2_4022 ="skill2_4022";
          public static readonly string _skill2_4023 ="skill2_4023";
          public static readonly string _skill2_4024 ="skill2_4024";
          public static readonly string _skill2_4025 ="skill2_4025";
          public static readonly string _skill2_4026 ="skill2_4026";
          public static readonly string _skill2_4027 ="skill2_4027";
          public static readonly string _skill2_4028 ="skill2_4028";
          public static readonly string _skill2_4029 ="skill2_4029";
          public static readonly string _skill2_4030 ="skill2_4030";
          public static readonly string _skill2_4031 ="skill2_4031";
          public static readonly string _skill2_4032 ="skill2_4032";
          public static readonly string _skill2_4033 ="skill2_4033";
          public static readonly string _skill2_4034 ="skill2_4034";
          public static readonly string _skill2_4035 ="skill2_4035";
          public static readonly string _skill2_4036 ="skill2_4036";
          public static readonly string _skill2_4037 ="skill2_4037";
          public static readonly string _skill2_4038 ="skill2_4038";
          public static readonly string _skill2_4039 ="skill2_4039";
          public static readonly string _skill2_4040 ="skill2_4040";
          public static readonly string _skill3_2000 ="skill3_2000";
          public static readonly string _skill3_2001 ="skill3_2001";
          public static readonly string _skill3_2003 ="skill3_2003";
          public static readonly string _skill3_2004 ="skill3_2004";
          public static readonly string _skill3_2005 ="skill3_2005";
          public static readonly string _skill3_2006 ="skill3_2006";
          public static readonly string _skill3_2007 ="skill3_2007";
          public static readonly string _skill3_2008 ="skill3_2008";
          public static readonly string _skill3_2009 ="skill3_2009";
          public static readonly string _skill3_2010 ="skill3_2010";
          public static readonly string _skill3_2011 ="skill3_2011";
          public static readonly string _skill3_2012 ="skill3_2012";
          public static readonly string _skill3_2013 ="skill3_2013";
          public static readonly string _skill3_2014 ="skill3_2014";
          public static readonly string _skill3_2015 ="skill3_2015";
          public static readonly string _skill3_2016 ="skill3_2016";
          public static readonly string _skill3_2017 ="skill3_2017";
          public static readonly string _skill3_2018 ="skill3_2018";
          public static readonly string _skill3_2019 ="skill3_2019";
          public static readonly string _skill3_3000 ="skill3_3000";
          public static readonly string _skill3_3001 ="skill3_3001";
          public static readonly string _skill3_3003 ="skill3_3003";
          public static readonly string _skill3_3004 ="skill3_3004";
          public static readonly string _skill3_3005 ="skill3_3005";
          public static readonly string _skill3_3006 ="skill3_3006";
          public static readonly string _skill3_3007 ="skill3_3007";
          public static readonly string _skill3_3008 ="skill3_3008";
          public static readonly string _skill3_3009 ="skill3_3009";
          public static readonly string _skill3_3010 ="skill3_3010";
          public static readonly string _skill3_3011 ="skill3_3011";
          public static readonly string _skill3_3012 ="skill3_3012";
          public static readonly string _skill3_3013 ="skill3_3013";
          public static readonly string _skill3_3014 ="skill3_3014";
          public static readonly string _skill3_3015 ="skill3_3015";
          public static readonly string _skill3_3016 ="skill3_3016";
          public static readonly string _skill3_3017 ="skill3_3017";
          public static readonly string _skill3_3018 ="skill3_3018";
          public static readonly string _skill3_3019 ="skill3_3019";
          public static readonly string _skill3_3020 ="skill3_3020";
          public static readonly string _skill3_3021 ="skill3_3021";
          public static readonly string _skill3_4000 ="skill3_4000";
          public static readonly string _skill3_4001 ="skill3_4001";
          public static readonly string _skill3_4002 ="skill3_4002";
          public static readonly string _skill3_4003 ="skill3_4003";
          public static readonly string _skill3_4004 ="skill3_4004";
          public static readonly string _skill3_4005 ="skill3_4005";
          public static readonly string _skill3_4006 ="skill3_4006";
          public static readonly string _skill3_4007 ="skill3_4007";
          public static readonly string _skill3_4008 ="skill3_4008";
          public static readonly string _skill3_4009 ="skill3_4009";
          public static readonly string _skill3_4010 ="skill3_4010";
          public static readonly string _skill3_4011 ="skill3_4011";
          public static readonly string _skill3_4012 ="skill3_4012";
          public static readonly string _skill3_4013 ="skill3_4013";
          public static readonly string _skill3_4014 ="skill3_4014";
          public static readonly string _skill3_4015 ="skill3_4015";
          public static readonly string _skill3_4016 ="skill3_4016";
          public static readonly string _skill3_4017 ="skill3_4017";
          public static readonly string _skill3_4018 ="skill3_4018";
          public static readonly string _skill3_4019 ="skill3_4019";
          public static readonly string _skill3_4020 ="skill3_4020";
          public static readonly string _skill3_4021 ="skill3_4021";
          public static readonly string _skill3_4022 ="skill3_4022";
          public static readonly string _skill3_4023 ="skill3_4023";
          public static readonly string _skill3_4024 ="skill3_4024";
          public static readonly string _skill3_4025 ="skill3_4025";
          public static readonly string _skill3_4026 ="skill3_4026";
          public static readonly string _skill3_4027 ="skill3_4027";
          public static readonly string _skill3_4028 ="skill3_4028";
          public static readonly string _skill3_4029 ="skill3_4029";
          public static readonly string _skill3_4030 ="skill3_4030";
          public static readonly string _skill3_4031 ="skill3_4031";
          public static readonly string _skill3_4032 ="skill3_4032";
          public static readonly string _skill3_4033 ="skill3_4033";
          public static readonly string _skill3_4034 ="skill3_4034";
          public static readonly string _skill3_4035 ="skill3_4035";
          public static readonly string _skill3_4036 ="skill3_4036";
          public static readonly string _skill3_4037 ="skill3_4037";
          public static readonly string _skill3_4038 ="skill3_4038";
          public static readonly string _skill3_4039 ="skill3_4039";
          public static readonly string _skill3_4040 ="skill3_4040";
          public static readonly string _skill4_3012 ="skill4_3012";
          public static readonly string _skill4_4000 ="skill4_4000";
          public static readonly string _skill4_4001 ="skill4_4001";
          public static readonly string _skill4_4002 ="skill4_4002";
          public static readonly string _skill4_4003 ="skill4_4003";
          public static readonly string _skill4_4004 ="skill4_4004";
          public static readonly string _skill4_4005 ="skill4_4005";
          public static readonly string _skill4_4006 ="skill4_4006";
          public static readonly string _skill4_4007 ="skill4_4007";
          public static readonly string _skill4_4008 ="skill4_4008";
          public static readonly string _skill4_4009 ="skill4_4009";
          public static readonly string _skill4_4010 ="skill4_4010";
          public static readonly string _skill4_4011 ="skill4_4011";
          public static readonly string _skill4_4012 ="skill4_4012";
          public static readonly string _skill4_4013 ="skill4_4013";
          public static readonly string _skill4_4014 ="skill4_4014";
          public static readonly string _skill4_4015 ="skill4_4015";
          public static readonly string _skill4_4016 ="skill4_4016";
          public static readonly string _skill4_4017 ="skill4_4017";
          public static readonly string _skill4_4018 ="skill4_4018";
          public static readonly string _skill4_4019 ="skill4_4019";
          public static readonly string _skill4_4020 ="skill4_4020";
          public static readonly string _skill4_4021 ="skill4_4021";
          public static readonly string _skill4_4022 ="skill4_4022";
          public static readonly string _skill4_4023 ="skill4_4023";
          public static readonly string _skill4_4024 ="skill4_4024";
          public static readonly string _skill4_4025 ="skill4_4025";
          public static readonly string _skill4_4026 ="skill4_4026";
          public static readonly string _skill4_4027 ="skill4_4027";
          public static readonly string _skill4_4028 ="skill4_4028";
          public static readonly string _skill4_4029 ="skill4_4029";
          public static readonly string _skill4_4030 ="skill4_4030";
          public static readonly string _skill4_4031 ="skill4_4031";
          public static readonly string _skill4_4032 ="skill4_4032";
          public static readonly string _skill4_4033 ="skill4_4033";
          public static readonly string _skill4_4034 ="skill4_4034";
          public static readonly string _skill4_4035 ="skill4_4035";
          public static readonly string _skill4_4036 ="skill4_4036";
          public static readonly string _skill4_4037 ="skill4_4037";
          public static readonly string _skill4_4038 ="skill4_4038";
          public static readonly string _skill4_4039 ="skill4_4039";
          public static readonly string _skill4_4040 ="skill4_4040";
          public static readonly string _skill5_3012 ="skill5_3012";
          public static readonly string _skill5_3018 ="skill5_3018";
          public static readonly string _skill5_4001 ="skill5_4001";
          public static readonly string _skill5_4005 ="skill5_4005";
          public static readonly string _skill5_4006 ="skill5_4006";
          public static readonly string _skill5_4009 ="skill5_4009";
          public static readonly string _skill5_4017 ="skill5_4017";
          public static readonly string _skill5_4022 ="skill5_4022";
          public static readonly string _skill5_4024 ="skill5_4024";
          public static readonly string _skill5_4025 ="skill5_4025";
          public static readonly string _skill5_4026 ="skill5_4026";
          public static readonly string _skill5_4027 ="skill5_4027";
          public static readonly string _skill5_4028 ="skill5_4028";
          public static readonly string _skill5_4030 ="skill5_4030";
          public static readonly string _skill5_4031 ="skill5_4031";
          public static readonly string _skill5_4032 ="skill5_4032";
          public static readonly string _skill5_4033 ="skill5_4033";
          public static readonly string _skill5_4034 ="skill5_4034";
          public static readonly string _skill5_4035 ="skill5_4035";
          public static readonly string _skill5_4036 ="skill5_4036";
          public static readonly string _skill5_4037 ="skill5_4037";
          public static readonly string _skill5_4038 ="skill5_4038";
          public static readonly string _skill5_4039 ="skill5_4039";
          public static readonly string _skill5_4040 ="skill5_4040";
          public static readonly string _skill6_3018 ="skill6_3018";
          public static readonly string _ziran_1 ="ziran_1";
          public static readonly string _ziran_2 ="ziran_2";
          public static readonly string _ziran_3 ="ziran_3";
          public static readonly string _ziran_4 ="ziran_4";
          public static readonly string _ziran_high_1 ="ziran_high_1";
          public static readonly string _ziran_high_2 ="ziran_high_2";
          public static readonly string _ziran_high_3 ="ziran_high_3";
          public static readonly string _ziran_high_4 ="ziran_high_4";
          public static readonly string _ziran_high_5 ="ziran_high_5";
          public static readonly string _ziran_high_6 ="ziran_high_6";
          public static readonly string _ziran_high_7 ="ziran_high_7";
          public static readonly string _ziran_high_8 ="ziran_high_8";
          public static readonly string _ziran_high_9 ="ziran_high_9";

        }


        public class StarrySkyTreasureView : UIAtlasSpriteObject
        {
          public static readonly string _xkbz_1 ="xkbz_1";
          public static readonly string _xkbz_2 ="xkbz_2";
          public static readonly string _xkbz_3 ="xkbz_3";
          public static readonly string _xkbz_cheng ="xkbz_cheng";
          public static readonly string _xkbz_chengdi ="xkbz_chengdi";
          public static readonly string _xkbz_cheng_wkq ="xkbz_cheng_wkq";
          public static readonly string _xkbz_hong ="xkbz_hong";
          public static readonly string _xkbz_hongdi ="xkbz_hongdi";
          public static readonly string _xkbz_hong_wkq ="xkbz_hong_wkq";
          public static readonly string _xkbz_lan ="xkbz_lan";
          public static readonly string _xkbz_landi ="xkbz_landi";
          public static readonly string _xkbz_lan_wkq ="xkbz_lan_wkq";
          public static readonly string _xkbz_xian ="xkbz_xian";
          public static readonly string _xkbz_zi ="xkbz_zi";
          public static readonly string _xkbz_zidi ="xkbz_zidi";
          public static readonly string _xkbz_zi_wkq ="xkbz_zi_wkq";

        }


        public class StoneRift : UIAtlasSpriteObject
        {
          public static readonly string _common_jindu_xiao ="common_jindu_xiao";
          public static readonly string _kuangchang_frame_fasong ="kuangchang_frame_fasong";
          public static readonly string _kuangchang_frame_liuyan ="kuangchang_frame_liuyan";
          public static readonly string _kuangchang_kuangdi ="kuangchang_kuangdi";
          public static readonly string _kuangqu_blood_jindu ="kuangqu_blood_jindu";
          public static readonly string _kuangqu_blood_jindu02 ="kuangqu_blood_jindu02";
          public static readonly string _kuangqu_btn_chakan ="kuangqu_btn_chakan";
          public static readonly string _kuangqu_btn_tanchu ="kuangqu_btn_tanchu";
          public static readonly string _kuangqu_di_icondi ="kuangqu_di_icondi";
          public static readonly string _kuangqu_frame_huode ="kuangqu_frame_huode";
          public static readonly string _kuangqu_frame_tanchu ="kuangqu_frame_tanchu";
          public static readonly string _kuangqu_frame_xinxilan ="kuangqu_frame_xinxilan";
          public static readonly string _kuangqu_frame_zhuangtai_cheng ="kuangqu_frame_zhuangtai_cheng";
          public static readonly string _kuangqu_frame_zhuangtai_hong ="kuangqu_frame_zhuangtai_hong";
          public static readonly string _kuangqu_frame_zhuangtai_huang ="kuangqu_frame_zhuangtai_huang";
          public static readonly string _kuangqu_frame_zhuangtai_lv ="kuangqu_frame_zhuangtai_lv";
          public static readonly string _kuangqu_gaoguang_cheng ="kuangqu_gaoguang_cheng";
          public static readonly string _kuangqu_gaoguang_huang ="kuangqu_gaoguang_huang";
          public static readonly string _kuangqu_gaoguang_lv ="kuangqu_gaoguang_lv";
          public static readonly string _kuangqu_huode_caiji ="kuangqu_huode_caiji";
          public static readonly string _kuangqu_icon_chengjiu ="kuangqu_icon_chengjiu";
          public static readonly string _kuangqu_icon_jiazai ="kuangqu_icon_jiazai";
          public static readonly string _kuangqu_icon_kejishu ="kuangqu_icon_kejishu";
          public static readonly string _kuangqu_icon_shangdian ="kuangqu_icon_shangdian";
          public static readonly string _kuangqu_icon_shijie ="kuangqu_icon_shijie";
          public static readonly string _kuangqu_icon_shouqu ="kuangqu_icon_shouqu";
          public static readonly string _kuangqu_icon_shuaxin ="kuangqu_icon_shuaxin";
          public static readonly string _kuangqu_icon_suiji ="kuangqu_icon_suiji";
          public static readonly string _kuangqu_jindu_cheng ="kuangqu_jindu_cheng";
          public static readonly string _kuangqu_jindu_huang ="kuangqu_jindu_huang";
          public static readonly string _kuangqu_jindu_lv ="kuangqu_jindu_lv";
          public static readonly string _kuangqu_xuanzhe_tanchu ="kuangqu_xuanzhe_tanchu";
          public static readonly string _mjkq_lyb_tb ="mjkq_lyb_tb";

        }


        public class StoneRiftSkillTree : UIAtlasSpriteObject
        {
          public static readonly string _kejishu_1 ="kejishu_1";
          public static readonly string _kejishu_10 ="kejishu_10";
          public static readonly string _kejishu_11 ="kejishu_11";
          public static readonly string _kejishu_12 ="kejishu_12";
          public static readonly string _kejishu_13 ="kejishu_13";
          public static readonly string _kejishu_14 ="kejishu_14";
          public static readonly string _kejishu_15 ="kejishu_15";
          public static readonly string _kejishu_16 ="kejishu_16";
          public static readonly string _kejishu_17 ="kejishu_17";
          public static readonly string _kejishu_18 ="kejishu_18";
          public static readonly string _kejishu_19 ="kejishu_19";
          public static readonly string _kejishu_2 ="kejishu_2";
          public static readonly string _kejishu_20 ="kejishu_20";
          public static readonly string _kejishu_21 ="kejishu_21";
          public static readonly string _kejishu_22 ="kejishu_22";
          public static readonly string _kejishu_23 ="kejishu_23";
          public static readonly string _kejishu_24 ="kejishu_24";
          public static readonly string _kejishu_25 ="kejishu_25";
          public static readonly string _kejishu_26 ="kejishu_26";
          public static readonly string _kejishu_27 ="kejishu_27";
          public static readonly string _kejishu_3 ="kejishu_3";
          public static readonly string _kejishu_4 ="kejishu_4";
          public static readonly string _kejishu_5 ="kejishu_5";
          public static readonly string _kejishu_6 ="kejishu_6";
          public static readonly string _kejishu_7 ="kejishu_7";
          public static readonly string _kejishu_8 ="kejishu_8";
          public static readonly string _kejishu_9 ="kejishu_9";
          public static readonly string _kejishu_frame_dianshu ="kejishu_frame_dianshu";
          public static readonly string _kejishu_frame_info ="kejishu_frame_info";
          public static readonly string _kejishu_frame_miaoshu ="kejishu_frame_miaoshu";
          public static readonly string _kejishu_frame_name ="kejishu_frame_name";
          public static readonly string _kejishu_jindu_di ="kejishu_jindu_di";
          public static readonly string _kejishu_jindu_fenge_2 ="kejishu_jindu_fenge_2";
          public static readonly string _kejishu_jindu_fenge_3 ="kejishu_jindu_fenge_3";
          public static readonly string _kejishu_jindu_fenge_4 ="kejishu_jindu_fenge_4";
          public static readonly string _kejishu_jindu_fenge_5 ="kejishu_jindu_fenge_5";
          public static readonly string _kejishu_jindu_yuan01 ="kejishu_jindu_yuan01";
          public static readonly string _kejishu_kuang_di01 ="kejishu_kuang_di01";
          public static readonly string _kejishu_kuang_di02 ="kejishu_kuang_di02";
          public static readonly string _kejishu_kuang_xuanzhong ="kejishu_kuang_xuanzhong";
          public static readonly string _kejishu_line_fenge ="kejishu_line_fenge";
          public static readonly string _kejishu_line_lianjie ="kejishu_line_lianjie";
          public static readonly string _kejishu_line_lianjie02 ="kejishu_line_lianjie02";
          public static readonly string _kejishu_line_lianjie03 ="kejishu_line_lianjie03";
          public static readonly string _kejishu_line_lianjie04 ="kejishu_line_lianjie04";

        }


        public class StoneRiftSkillTree_NA : UIAtlasSpriteObject
        {
          public static readonly string _kuangqu_kejishu_bg ="kuangqu_kejishu_bg";

        }


        public class StoneRift_NA : UIAtlasSpriteObject
        {
          public static readonly string _kuangchang_pic_shijian01 ="kuangchang_pic_shijian01";
          public static readonly string _kuangchang_pic_shijian02 ="kuangchang_pic_shijian02";
          public static readonly string _kuangchang_pic_shijian04 ="kuangchang_pic_shijian04";
          public static readonly string _kuangchang_pic_shijian05 ="kuangchang_pic_shijian05";
          public static readonly string _kuangchang_pic_shijian06 ="kuangchang_pic_shijian06";

        }


        public class ThePatrol : UIAtlasSpriteObject
        {
          public static readonly string _dagezi ="dagezi";
          public static readonly string _jin ="jin";
          public static readonly string _mjts_baox ="mjts_baox";
          public static readonly string _mjts_bg_di ="mjts_bg_di";
          public static readonly string _mjts_di_tansuodu ="mjts_di_tansuodu";
          public static readonly string _mjts_icon_bossdizuo ="mjts_icon_bossdizuo";
          public static readonly string _mjts_icon_molingmishi ="mjts_icon_molingmishi";
          public static readonly string _mjts_icon_tongguo ="mjts_icon_tongguo";
          public static readonly string _mjts_mz_aguangdexinyang ="mjts_mz_aguangdexinyang";
          public static readonly string _mjts_mz_wangmudezhufu ="mjts_mz_wangmudezhufu";
          public static readonly string _mjts_mz_yechadezuzhou ="mjts_mz_yechadezuzhou";
          public static readonly string _mjts_renwudi_glow ="mjts_renwudi_glow";
          public static readonly string _mjts_shangdiand ="mjts_shangdiand";
          public static readonly string _mjts_shijian_xinyang ="mjts_shijian_xinyang";
          public static readonly string _mjts_shijian_zhufu ="mjts_shijian_zhufu";
          public static readonly string _mjts_shijian_zuzhou ="mjts_shijian_zuzhou";
          public static readonly string _mjts_tanlandi ="mjts_tanlandi";
          public static readonly string _mjts_xian ="mjts_xian";
          public static readonly string _mjts_yichushou ="mjts_yichushou";
          public static readonly string _mjts_zhekoudi ="mjts_zhekoudi";
          public static readonly string _mjts_zhuangtaitiao ="mjts_zhuangtaitiao";
          public static readonly string _mlms_icon_shousuo ="mlms_icon_shousuo";
          public static readonly string _xiaogezi ="xiaogezi";
          public static readonly string _xkmj_bg ="xkmj_bg";
          public static readonly string _xkmj_bg_xinxi ="xkmj_bg_xinxi";
          public static readonly string _xkmj_bg_xinxi2 ="xkmj_bg_xinxi2";
          public static readonly string _xkmj_bg_xinxi3 ="xkmj_bg_xinxi3";
          public static readonly string _xkmj_biaoti ="xkmj_biaoti";
          public static readonly string _xkmj_fengexian ="xkmj_fengexian";
          public static readonly string _xkmj_icon_wenhao ="xkmj_icon_wenhao";
          public static readonly string _xkmj_jiantou ="xkmj_jiantou";
          public static readonly string _xkmj_meng ="xkmj_meng";
          public static readonly string _xkmj_shuoming ="xkmj_shuoming";
          public static readonly string _xkmj_tubiao ="xkmj_tubiao";
          public static readonly string _xld_icon_dangqian ="xld_icon_dangqian";
          public static readonly string _xld_shijian_tansuo ="xld_shijian_tansuo";
          public static readonly string _xld_shijian_zhandou ="xld_shijian_zhandou";
          public static readonly string _xunluodui_shop ="xunluodui_shop";
          public static readonly string _yaoshi1 ="yaoshi1";
          public static readonly string _yqsl_di_gaoji ="yqsl_di_gaoji";
          public static readonly string _yqsl_di_lianyu ="yqsl_di_lianyu";
          public static readonly string _yqsl_di_putong ="yqsl_di_putong";
          public static readonly string _yqsl_di_zhongji ="yqsl_di_zhongji";
          public static readonly string _yuan ="yuan";
          public static readonly string _zhong ="zhong";

        }


        public class ThePatrol_NA : UIAtlasSpriteObject
        {
          public static readonly string _ditu ="ditu";

        }


        public class TheWarEntryView : UIAtlasSpriteObject
        {
          public static readonly string _yz_jiangpindi ="yz_jiangpindi";
          public static readonly string _yz_rukou_bg_pvp ="yz_rukou_bg_pvp";
          public static readonly string _yz_yuanzheng_pvp ="yz_yuanzheng_pvp";

        }


        public class TheWarPlayerConsole : UIAtlasSpriteObject
        {
          public static readonly string _common_yz_icon_moling2 ="common_yz_icon_moling2";
          public static readonly string _common_zhiwei_fuzhu ="common_zhiwei_fuzhu";
          public static readonly string _common_zhiwei_tanke ="common_zhiwei_tanke";
          public static readonly string _common_zhiwei_yuancheng ="common_zhiwei_yuancheng";
          public static readonly string _common_zhiwei_zhanshi ="common_zhiwei_zhanshi";
          public static readonly string _yz_button_tab1 ="yz_button_tab1";
          public static readonly string _yz_button_tab2 ="yz_button_tab2";
          public static readonly string _yz_button_tihuan ="yz_button_tihuan";
          public static readonly string _yz_di_yibiandui ="yz_di_yibiandui";
          public static readonly string _yz_di_yizhufang ="yz_di_yizhufang";
          public static readonly string _yz_yichuzhan ="yz_yichuzhan";
          public static readonly string _yz_zhiwei_di ="yz_zhiwei_di";
          public static readonly string _yz_zhiwei_liebiao1 ="yz_zhiwei_liebiao1";
          public static readonly string _yz_zhiwei_liebiao2 ="yz_zhiwei_liebiao2";
          public static readonly string _yz_zhiwei_tab_di ="yz_zhiwei_tab_di";
          public static readonly string _yz_zhiwei_tab_xuanzhong ="yz_zhiwei_tab_xuanzhong";
          public static readonly string _yz_zhiwei_xzs ="yz_zhiwei_xzs";
          public static readonly string _yz_zhiwei_zhuangshi ="yz_zhiwei_zhuangshi";
          public static readonly string _yz_zhiwei_zhuangshidi ="yz_zhiwei_zhuangshidi";
          public static readonly string _yz_zhiwei_zuigaod ="yz_zhiwei_zuigaod";
          public static readonly string _yz_zhuangbei_fengexian ="yz_zhuangbei_fengexian";
          public static readonly string _yz_zhuangbei_fuzhu ="yz_zhuangbei_fuzhu";
          public static readonly string _yz_zhuangbei_jnd ="yz_zhuangbei_jnd";
          public static readonly string _yz_zhuangbei_tanke ="yz_zhuangbei_tanke";
          public static readonly string _yz_zhuangbei_toukui ="yz_zhuangbei_toukui";
          public static readonly string _yz_zhuangbei_wuqi ="yz_zhuangbei_wuqi";
          public static readonly string _yz_zhuangbei_xiezi ="yz_zhuangbei_xiezi";
          public static readonly string _yz_zhuangbei_yifu ="yz_zhuangbei_yifu";
          public static readonly string _yz_zhuangbei_yuancheng ="yz_zhuangbei_yuancheng";
          public static readonly string _yz_zhuangbei_yuanpan ="yz_zhuangbei_yuanpan";
          public static readonly string _yz_zhuangbei_zhanshi ="yz_zhuangbei_zhanshi";

        }


        public class TheWarPlayerConsole_NA : UIAtlasSpriteObject
        {
          public static readonly string _yz_zhiwei_bg ="yz_zhiwei_bg";
          public static readonly string _yz_zhuangbei_bg ="yz_zhuangbei_bg";

        }


        public class TheWarView : UIAtlasSpriteObject
        {
          public static readonly string _archer_body_1 ="archer_body_1";
          public static readonly string _archer_body_2 ="archer_body_2";
          public static readonly string _archer_body_3 ="archer_body_3";
          public static readonly string _archer_body_4 ="archer_body_4";
          public static readonly string _archer_body_5 ="archer_body_5";
          public static readonly string _archer_boots_1 ="archer_boots_1";
          public static readonly string _archer_boots_2 ="archer_boots_2";
          public static readonly string _archer_boots_3 ="archer_boots_3";
          public static readonly string _archer_boots_4 ="archer_boots_4";
          public static readonly string _archer_boots_5 ="archer_boots_5";
          public static readonly string _archer_head_1 ="archer_head_1";
          public static readonly string _archer_head_2 ="archer_head_2";
          public static readonly string _archer_head_3 ="archer_head_3";
          public static readonly string _archer_head_4 ="archer_head_4";
          public static readonly string _archer_head_5 ="archer_head_5";
          public static readonly string _archer_weapon_1 ="archer_weapon_1";
          public static readonly string _archer_weapon_2 ="archer_weapon_2";
          public static readonly string _archer_weapon_3 ="archer_weapon_3";
          public static readonly string _archer_weapon_4 ="archer_weapon_4";
          public static readonly string _archer_weapon_5 ="archer_weapon_5";
          public static readonly string _common_icon_ditu ="common_icon_ditu";
          public static readonly string _common_icon_jiag ="common_icon_jiag";
          public static readonly string _common_icon_shengshui ="common_icon_shengshui";
          public static readonly string _common_yz_icon_zhiwei1 ="common_yz_icon_zhiwei1";
          public static readonly string _common_yz_icon_zhiwei2 ="common_yz_icon_zhiwei2";
          public static readonly string _common_yz_icon_zhuangbei1 ="common_yz_icon_zhuangbei1";
          public static readonly string _common_yz_icon_zhuangbei2 ="common_yz_icon_zhuangbei2";
          public static readonly string _soldierr_body_1 ="soldierr_body_1";
          public static readonly string _soldierr_body_2 ="soldierr_body_2";
          public static readonly string _soldierr_body_3 ="soldierr_body_3";
          public static readonly string _soldierr_body_4 ="soldierr_body_4";
          public static readonly string _soldierr_body_5 ="soldierr_body_5";
          public static readonly string _soldierr_boots_1 ="soldierr_boots_1";
          public static readonly string _soldierr_boots_2 ="soldierr_boots_2";
          public static readonly string _soldierr_boots_3 ="soldierr_boots_3";
          public static readonly string _soldierr_boots_4 ="soldierr_boots_4";
          public static readonly string _soldierr_boots_5 ="soldierr_boots_5";
          public static readonly string _soldierr_head_1 ="soldierr_head_1";
          public static readonly string _soldierr_head_2 ="soldierr_head_2";
          public static readonly string _soldierr_head_3 ="soldierr_head_3";
          public static readonly string _soldierr_head_4 ="soldierr_head_4";
          public static readonly string _soldierr_head_5 ="soldierr_head_5";
          public static readonly string _soldierr_weapon_1 ="soldierr_weapon_1";
          public static readonly string _soldierr_weapon_2 ="soldierr_weapon_2";
          public static readonly string _soldierr_weapon_3 ="soldierr_weapon_3";
          public static readonly string _soldierr_weapon_4 ="soldierr_weapon_4";
          public static readonly string _soldierr_weapon_5 ="soldierr_weapon_5";
          public static readonly string _support_body_1 ="support_body_1";
          public static readonly string _support_body_2 ="support_body_2";
          public static readonly string _support_body_3 ="support_body_3";
          public static readonly string _support_body_4 ="support_body_4";
          public static readonly string _support_body_5 ="support_body_5";
          public static readonly string _support_boots_1 ="support_boots_1";
          public static readonly string _support_boots_2 ="support_boots_2";
          public static readonly string _support_boots_3 ="support_boots_3";
          public static readonly string _support_boots_4 ="support_boots_4";
          public static readonly string _support_boots_5 ="support_boots_5";
          public static readonly string _support_head_1 ="support_head_1";
          public static readonly string _support_head_2 ="support_head_2";
          public static readonly string _support_head_3 ="support_head_3";
          public static readonly string _support_head_4 ="support_head_4";
          public static readonly string _support_head_5 ="support_head_5";
          public static readonly string _support_weapon_1 ="support_weapon_1";
          public static readonly string _support_weapon_2 ="support_weapon_2";
          public static readonly string _support_weapon_3 ="support_weapon_3";
          public static readonly string _support_weapon_4 ="support_weapon_4";
          public static readonly string _support_weapon_5 ="support_weapon_5";
          public static readonly string _tank_body_1 ="tank_body_1";
          public static readonly string _tank_body_2 ="tank_body_2";
          public static readonly string _tank_body_3 ="tank_body_3";
          public static readonly string _tank_body_4 ="tank_body_4";
          public static readonly string _tank_body_5 ="tank_body_5";
          public static readonly string _tank_boots_1 ="tank_boots_1";
          public static readonly string _tank_boots_2 ="tank_boots_2";
          public static readonly string _tank_boots_3 ="tank_boots_3";
          public static readonly string _tank_boots_4 ="tank_boots_4";
          public static readonly string _tank_boots_5 ="tank_boots_5";
          public static readonly string _tank_head_1 ="tank_head_1";
          public static readonly string _tank_head_2 ="tank_head_2";
          public static readonly string _tank_head_3 ="tank_head_3";
          public static readonly string _tank_head_4 ="tank_head_4";
          public static readonly string _tank_head_5 ="tank_head_5";
          public static readonly string _tank_weapon_1 ="tank_weapon_1";
          public static readonly string _tank_weapon_2 ="tank_weapon_2";
          public static readonly string _tank_weapon_3 ="tank_weapon_3";
          public static readonly string _tank_weapon_4 ="tank_weapon_4";
          public static readonly string _tank_weapon_5 ="tank_weapon_5";
          public static readonly string _yz_bosstx ="yz_bosstx";
          public static readonly string _yz_bosstx_baqidashe ="yz_bosstx_baqidashe";
          public static readonly string _yz_bosstx_datiangou ="yz_bosstx_datiangou";
          public static readonly string _yz_bosstx_emolingzhu ="yz_bosstx_emolingzhu";
          public static readonly string _yz_bosstx_luocha ="yz_bosstx_luocha";
          public static readonly string _yz_bosstx_mojiehua ="yz_bosstx_mojiehua";
          public static readonly string _yz_bosstx_yecha ="yz_bosstx_yecha";
          public static readonly string _yz_btzs ="yz_btzs";
          public static readonly string _yz_button_chakan ="yz_button_chakan";
          public static readonly string _yz_button_fenxiang ="yz_button_fenxiang";
          public static readonly string _yz_button_renwushensuodi ="yz_button_renwushensuodi";
          public static readonly string _yz_button_shanchu ="yz_button_shanchu";
          public static readonly string _yz_button_wxz ="yz_button_wxz";
          public static readonly string _yz_button_yichu ="yz_button_yichu";
          public static readonly string _yz_daojishicha ="yz_daojishicha";
          public static readonly string _yz_daojishidi ="yz_daojishidi";
          public static readonly string _yz_ditu_button_biaoji ="yz_ditu_button_biaoji";
          public static readonly string _yz_ditu_button_chuansong ="yz_ditu_button_chuansong";
          public static readonly string _yz_ditu_button_hong ="yz_ditu_button_hong";
          public static readonly string _yz_ditu_button_huang ="yz_ditu_button_huang";
          public static readonly string _yz_ditu_button_juanxian ="yz_ditu_button_juanxian";
          public static readonly string _yz_ditu_button_ruzhu ="yz_ditu_button_ruzhu";
          public static readonly string _yz_ditu_button_shanchu ="yz_ditu_button_shanchu";
          public static readonly string _yz_ditu_button_sousuo ="yz_ditu_button_sousuo";
          public static readonly string _yz_ditu_button_zhandou ="yz_ditu_button_zhandou";
          public static readonly string _yz_ditu_daojishi ="yz_ditu_daojishi";
          public static readonly string _yz_ditu_di ="yz_ditu_di";
          public static readonly string _yz_ditu_gongnengdi ="yz_ditu_gongnengdi";
          public static readonly string _yz_ditu_renwudi ="yz_ditu_renwudi";
          public static readonly string _yz_ditu_xiaoxidi ="yz_ditu_xiaoxidi";
          public static readonly string _yz_ditu_xuanzhong ="yz_ditu_xuanzhong";
          public static readonly string _yz_ditu_ziyuan ="yz_ditu_ziyuan";
          public static readonly string _yz_di_lingdi ="yz_di_lingdi";
          public static readonly string _yz_icon_fang ="yz_icon_fang";
          public static readonly string _yz_icon_gezishu ="yz_icon_gezishu";
          public static readonly string _yz_icon_huobi ="yz_icon_huobi";
          public static readonly string _yz_icon_jifen ="yz_icon_jifen";
          public static readonly string _yz_icon_shuijing ="yz_icon_shuijing";
          public static readonly string _yz_icon_wanjia ="yz_icon_wanjia";
          public static readonly string _yz_icon_weizhi ="yz_icon_weizhi";
          public static readonly string _yz_icon_zhenrong ="yz_icon_zhenrong";
          public static readonly string _yz_jianbianzhezhao ="yz_jianbianzhezhao";
          public static readonly string _yz_kuang_hong ="yz_kuang_hong";
          public static readonly string _yz_kuang_hong_1 ="yz_kuang_hong_1";
          public static readonly string _yz_kuang_hong_2 ="yz_kuang_hong_2";
          public static readonly string _yz_kuang_hong_3 ="yz_kuang_hong_3";
          public static readonly string _yz_kuang_lan ="yz_kuang_lan";
          public static readonly string _yz_kuang_lan_1 ="yz_kuang_lan_1";
          public static readonly string _yz_kuang_lan_2 ="yz_kuang_lan_2";
          public static readonly string _yz_kuang_lan_3 ="yz_kuang_lan_3";
          public static readonly string _yz_kuang_lv ="yz_kuang_lv";
          public static readonly string _yz_kuang_lv_1 ="yz_kuang_lv_1";
          public static readonly string _yz_kuang_lv_2 ="yz_kuang_lv_2";
          public static readonly string _yz_kuang_lv_3 ="yz_kuang_lv_3";
          public static readonly string _yz_kuang_xz_1 ="yz_kuang_xz_1";
          public static readonly string _yz_kuang_xz_2 ="yz_kuang_xz_2";
          public static readonly string _yz_kuang_xz_3 ="yz_kuang_xz_3";
          public static readonly string _yz_liaotiao_zhiweidi_1 ="yz_liaotiao_zhiweidi_1";
          public static readonly string _yz_liaotiao_zhiweidi_2 ="yz_liaotiao_zhiweidi_2";
          public static readonly string _yz_liaotiao_zhiweidi_3 ="yz_liaotiao_zhiweidi_3";
          public static readonly string _yz_liaotiao_zhiweidi_4 ="yz_liaotiao_zhiweidi_4";
          public static readonly string _yz_liaotiao_zhiweidi_5 ="yz_liaotiao_zhiweidi_5";
          public static readonly string _yz_shuijingta_di ="yz_shuijingta_di";
          public static readonly string _yz_shuijingta_di2 ="yz_shuijingta_di2";
          public static readonly string _yz_tips_jiantou ="yz_tips_jiantou";
          public static readonly string _yz_xditu_tab1 ="yz_xditu_tab1";
          public static readonly string _yz_xditu_tab2 ="yz_xditu_tab2";
          public static readonly string _yz_xditu_yeka1 ="yz_xditu_yeka1";
          public static readonly string _yz_xditu_yeka2 ="yz_xditu_yeka2";
          public static readonly string _yz_xditu_zhezhao ="yz_xditu_zhezhao";
          public static readonly string _yz_xditu_zhuangshi ="yz_xditu_zhuangshi";
          public static readonly string _yz_xditu_zhuzha ="yz_xditu_zhuzha";
          public static readonly string _yz_xiuzhandi ="yz_xiuzhandi";
          public static readonly string _yz_yijiejinhe ="yz_yijiejinhe";
          public static readonly string _yz_zhenying_mingzi ="yz_zhenying_mingzi";
          public static readonly string _yz_zhenying_mo ="yz_zhenying_mo";
          public static readonly string _yz_zhenying_ren ="yz_zhenying_ren";
          public static readonly string _yz_zhenying_shen ="yz_zhenying_shen";

        }


        public class TimeLimitGift : UIAtlasSpriteObject
        {
          public static readonly string _xslb_button_big ="xslb_button_big";
          public static readonly string _xslb_di ="xslb_di";
          public static readonly string _xslb_di_ren ="xslb_di_ren";
          public static readonly string _xslb_guang ="xslb_guang";
          public static readonly string _xslb_libao ="xslb_libao";
          public static readonly string _xslb_shijian ="xslb_shijian";
          public static readonly string _xslb_tab_di ="xslb_tab_di";
          public static readonly string _xslb_tab_fengexian ="xslb_tab_fengexian";
          public static readonly string _xslb_tab_xuanzhong ="xslb_tab_xuanzhong";
          public static readonly string _xslb_wupink ="xslb_wupink";
          public static readonly string _xslb_xianshilibao ="xslb_xianshilibao";
          public static readonly string _xslb_xiaobiaoti ="xslb_xiaobiaoti";
          public static readonly string _xslb_zhuangshi ="xslb_zhuangshi";
          public static readonly string _xslb_zhuangshi2 ="xslb_zhuangshi2";

        }


        public class TimeLimitInstance : UIAtlasSpriteObject
        {
          public static readonly string _hd_banner_jffb ="hd_banner_jffb";
          public static readonly string _hd_banner_wdrq ="hd_banner_wdrq";

        }


        public class TimeLimitPurchaseView : UIAtlasSpriteObject
        {
          public static readonly string _common_biaoqian ="common_biaoqian";
          public static readonly string _hd_xslb_biaotou ="hd_xslb_biaotou";
          public static readonly string _hd_xslb_button ="hd_xslb_button";
          public static readonly string _hd_xslb_czed ="hd_xslb_czed";
          public static readonly string _hd_xslb_di1 ="hd_xslb_di1";
          public static readonly string _hd_xslb_di2 ="hd_xslb_di2";
          public static readonly string _hd_xslb_di3 ="hd_xslb_di3";
          public static readonly string _hd_xslb_guanbi ="hd_xslb_guanbi";
          public static readonly string _hd_xslb_guang ="hd_xslb_guang";
          public static readonly string _hd_xslb_tishi ="hd_xslb_tishi";
          public static readonly string _hd_xslb_yeka1 ="hd_xslb_yeka1";
          public static readonly string _hd_xslb_yeka2 ="hd_xslb_yeka2";
          public static readonly string _hd_xslb_yeka2_glow ="hd_xslb_yeka2_glow";

        }


        public class TomorrowLogin : UIAtlasSpriteObject
        {
          public static readonly string _czgj_denglu ="czgj_denglu";
          public static readonly string _czgj_guangkk ="czgj_guangkk";
          public static readonly string _czgj_jiesuo_ren_4 ="czgj_jiesuo_ren_4";
          public static readonly string _czgj_liwudi ="czgj_liwudi";
          public static readonly string _czgj_mingridenglu ="czgj_mingridenglu";

        }


        public class TrainingHeadFrame : UIAtlasSpriteObject
        {
          public static readonly string _xunlianyin_touxiangkuang_diyu ="xunlianyin_touxiangkuang_diyu";
          public static readonly string _xunlianyin_touxiangkuang_diyu2 ="xunlianyin_touxiangkuang_diyu2";
          public static readonly string _xunlianyin_touxiangkuang_manhuang ="xunlianyin_touxiangkuang_manhuang";
          public static readonly string _xunlianyin_touxiangkuang_manhuang2 ="xunlianyin_touxiangkuang_manhuang2";
          public static readonly string _xunlianyin_touxiangkuang_shengyuan ="xunlianyin_touxiangkuang_shengyuan";
          public static readonly string _xunlianyin_touxiangkuang_shengyuan2 ="xunlianyin_touxiangkuang_shengyuan2";
          public static readonly string _xunlianyin_touxiangkuang_ziran ="xunlianyin_touxiangkuang_ziran";
          public static readonly string _xunlianyin_touxiangkuang_ziran2 ="xunlianyin_touxiangkuang_ziran2";

        }


        public class TrainingReportOpen : UIAtlasSpriteObject
        {
          public static readonly string _cjs_xf ="cjs_xf";
          public static readonly string _cjs_xz ="cjs_xz";

        }


        public class TrainingView : UIAtlasSpriteObject
        {
          public static readonly string _bujizhan_bg_xianshi ="bujizhan_bg_xianshi";
          public static readonly string _common_buff_kuang ="common_buff_kuang";
          public static readonly string _common_buff_mask ="common_buff_mask";
          public static readonly string _common_di_xlytc ="common_di_xlytc";
          public static readonly string _common_di_xlytcl ="common_di_xlytcl";
          public static readonly string _common_icon_buji ="common_icon_buji";
          public static readonly string _common_icon_changjing1 ="common_icon_changjing1";
          public static readonly string _common_icon_changjing2 ="common_icon_changjing2";
          public static readonly string _common_icon_changjing3 ="common_icon_changjing3";
          public static readonly string _common_icon_zfkbx ="common_icon_zfkbx";
          public static readonly string _common_icon_zhufu ="common_icon_zhufu";
          public static readonly string _common_icon_zhufuka ="common_icon_zhufuka";
          public static readonly string _common_icon_zhufuka2 ="common_icon_zhufuka2";
          public static readonly string _common_icon_zhuzhan ="common_icon_zhuzhan";
          public static readonly string _common_jindu_di ="common_jindu_di";
          public static readonly string _common_mengban_head ="common_mengban_head";
          public static readonly string _fmsl_bg_jiangli ="fmsl_bg_jiangli";
          public static readonly string _fmsl_icon_10 ="fmsl_icon_10";
          public static readonly string _fmsl_icon_11 ="fmsl_icon_11";
          public static readonly string _fmsl_icon_12 ="fmsl_icon_12";
          public static readonly string _fmsl_icon_13 ="fmsl_icon_13";
          public static readonly string _fmsl_icon_14 ="fmsl_icon_14";
          public static readonly string _fmsl_icon_15 ="fmsl_icon_15";
          public static readonly string _fmsl_icon_16 ="fmsl_icon_16";
          public static readonly string _fmsl_icon_9 ="fmsl_icon_9";
          public static readonly string _fmsl_icon_report ="fmsl_icon_report";
          public static readonly string _fmsl_icon_reward ="fmsl_icon_reward";
          public static readonly string _fmsl_icon_shouling ="fmsl_icon_shouling";
          public static readonly string _fmsl_icon_touying ="fmsl_icon_touying";
          public static readonly string _fmsl_icon_zhuzhan ="fmsl_icon_zhuzhan";
          public static readonly string _icon_cj_taizi ="icon_cj_taizi";
          public static readonly string _icon_cj_taizi2 ="icon_cj_taizi2";
          public static readonly string _icon_cj_taizi2_suo ="icon_cj_taizi2_suo";
          public static readonly string _icon_cj_taizi_suo ="icon_cj_taizi_suo";
          public static readonly string _mjts_icon_daoju ="mjts_icon_daoju";
          public static readonly string _mwsl_jlyl_di ="mwsl_jlyl_di";
          public static readonly string _xlc_zhufuka_fangyu_1 ="xlc_zhufuka_fangyu_1";
          public static readonly string _xlc_zhufuka_fangyu_2 ="xlc_zhufuka_fangyu_2";
          public static readonly string _xlc_zhufuka_fangyu_3 ="xlc_zhufuka_fangyu_3";
          public static readonly string _xlc_zhufuka_gongji_1 ="xlc_zhufuka_gongji_1";
          public static readonly string _xlc_zhufuka_gongji_2 ="xlc_zhufuka_gongji_2";
          public static readonly string _xlc_zhufuka_gongji_3 ="xlc_zhufuka_gongji_3";
          public static readonly string _xlc_zhufuka_qixiao_1 ="xlc_zhufuka_qixiao_1";
          public static readonly string _xlc_zhufuka_qixiao_2 ="xlc_zhufuka_qixiao_2";
          public static readonly string _xlc_zhufuka_qixiao_3 ="xlc_zhufuka_qixiao_3";
          public static readonly string _xlycjd_dhz ="xlycjd_dhz";
          public static readonly string _xlycjd_dt ="xlycjd_dt";
          public static readonly string _xlycjd_hz ="xlycjd_hz";
          public static readonly string _xlycjd_jt ="xlycjd_jt";
          public static readonly string _xlycjd_jzbhz ="xlycjd_jzbhz";
          public static readonly string _xlycjd_xymz_dt ="xlycjd_xymz_dt";
          public static readonly string _xlycjd_xytb_dt ="xlycjd_xytb_dt";
          public static readonly string _xlycjd_zlz_dt ="xlycjd_zlz_dt";
          public static readonly string _xlycjd_zlz_huang ="xlycjd_zlz_huang";
          public static readonly string _xlycjd_zlz_lan ="xlycjd_zlz_lan";
          public static readonly string _xlycjd_zstp ="xlycjd_zstp";
          public static readonly string _xlycjd_zs_xhx ="xlycjd_zs_xhx";
          public static readonly string _xly_bg_fulika ="xly_bg_fulika";
          public static readonly string _xly_bg_jifenjindu ="xly_bg_jifenjindu";
          public static readonly string _xly_bg_shouling ="xly_bg_shouling";
          public static readonly string _xly_bg_tips ="xly_bg_tips";
          public static readonly string _xly_bg_zhufuka_xinxi ="xly_bg_zhufuka_xinxi";
          public static readonly string _xly_button_xyc ="xly_button_xyc";
          public static readonly string _xly_chengjidan ="xly_chengjidan";
          public static readonly string _xly_cjd_a ="xly_cjd_a";
          public static readonly string _xly_cjd_b ="xly_cjd_b";
          public static readonly string _xly_cjd_bg ="xly_cjd_bg";
          public static readonly string _xly_cjd_bg_biaoti ="xly_cjd_bg_biaoti";
          public static readonly string _xly_cjd_c ="xly_cjd_c";
          public static readonly string _xly_cjd_fengexian ="xly_cjd_fengexian";
          public static readonly string _xly_cjd_s ="xly_cjd_s";
          public static readonly string _xly_fmsl ="xly_fmsl";
          public static readonly string _xly_icon_kapai_jin ="xly_icon_kapai_jin";
          public static readonly string _xly_icon_kapai_lan ="xly_icon_kapai_lan";
          public static readonly string _xly_icon_kapai_zi ="xly_icon_kapai_zi";
          public static readonly string _xly_icon_paihang ="xly_icon_paihang";
          public static readonly string _xly_jiesuan_moling ="xly_jiesuan_moling";
          public static readonly string _xly_jiesuan_zhufuka ="xly_jiesuan_zhufuka";
          public static readonly string _xly_jifen_A ="xly_jifen_A";
          public static readonly string _xly_jifen_B ="xly_jifen_B";
          public static readonly string _xly_jifen_C ="xly_jifen_C";
          public static readonly string _xly_jifen_S ="xly_jifen_S";
          public static readonly string _xly_npc_a ="xly_npc_a";
          public static readonly string _xly_pass ="xly_pass";
          public static readonly string _xly_weikaiqi ="xly_weikaiqi";
          public static readonly string _xly_weitongguan ="xly_weitongguan";
          public static readonly string _xunlianying_xuanzeluxian ="xunlianying_xuanzeluxian";
          public static readonly string _xunlianyin_duoluoleisi ="xunlianyin_duoluoleisi";
          public static readonly string _yz_xlytc_di_ ="yz_xlytc_di_";
          public static readonly string _zhufuka_bg_xinxi ="zhufuka_bg_xinxi";
          public static readonly string _zhufuka_bg_xinxi_lan ="zhufuka_bg_xinxi_lan";
          public static readonly string _zhufuka_bg_xinxi_zi ="zhufuka_bg_xinxi_zi";
          public static readonly string _zhufuka_jin ="zhufuka_jin";
          public static readonly string _zhufuka_jin2 ="zhufuka_jin2";
          public static readonly string _zhufuka_lan ="zhufuka_lan";
          public static readonly string _zhufuka_lan2 ="zhufuka_lan2";
          public static readonly string _zhufuka_zi ="zhufuka_zi";
          public static readonly string _zhufuka_zi2 ="zhufuka_zi2";

        }


        public class TrainingViewBG1 : UIAtlasSpriteObject
        {
          public static readonly string _fmsl_bg_beijing1 ="fmsl_bg_beijing1";
          public static readonly string _fmsl_bg_beijing2 ="fmsl_bg_beijing2";

        }


        public class TrainingViewBG2 : UIAtlasSpriteObject
        {
          public static readonly string _fmsl_bg_zhongjing1 ="fmsl_bg_zhongjing1";
          public static readonly string _fmsl_bg_zhongjing2 ="fmsl_bg_zhongjing2";

        }


        public class TrainingViewBG3 : UIAtlasSpriteObject
        {
          public static readonly string _fmsl_bg_qianjing1 ="fmsl_bg_qianjing1";
          public static readonly string _fmsl_bg_qianjing2 ="fmsl_bg_qianjing2";

        }


        public class TrainingWishCard : UIAtlasSpriteObject
        {
          public static readonly string _xlc_zhanshaka_zs_001 ="xlc_zhanshaka_zs_001";
          public static readonly string _xlc_zhanshaka_zs_002 ="xlc_zhanshaka_zs_002";
          public static readonly string _xlc_zhufuka_bg03 ="xlc_zhufuka_bg03";
          public static readonly string _xlc_zhufuka_bg04 ="xlc_zhufuka_bg04";
          public static readonly string _xlc_zhufuka_mask1 ="xlc_zhufuka_mask1";
          public static readonly string _xlc_zhufuka_sd ="xlc_zhufuka_sd";
          public static readonly string _xlc_zhufuka_sd_g1 ="xlc_zhufuka_sd_g1";
          public static readonly string _xlc_zhufuka_sd_g2 ="xlc_zhufuka_sd_g2";
          public static readonly string _xlc_zhufuka_sd_g3 ="xlc_zhufuka_sd_g3";
          public static readonly string _xlc_zhufuka_sd_g4 ="xlc_zhufuka_sd_g4";
          public static readonly string _xlc_zhufuka_sd_g5 ="xlc_zhufuka_sd_g5";
          public static readonly string _xlc_zhufuka_sd_q0 ="xlc_zhufuka_sd_q0";
          public static readonly string _xlc_zhufuka_sd_q1 ="xlc_zhufuka_sd_q1";
          public static readonly string _xlc_zhufuka_sd_q2 ="xlc_zhufuka_sd_q2";
          public static readonly string _xlc_zhufuka_sd_q3 ="xlc_zhufuka_sd_q3";
          public static readonly string _xlc_zhufuka_sd_q4 ="xlc_zhufuka_sd_q4";
          public static readonly string _xlc_zhufuka_sf_001 ="xlc_zhufuka_sf_001";
          public static readonly string _xlc_zhufuka_sf_002 ="xlc_zhufuka_sf_002";
          public static readonly string _xlc_zhufuka_sf_003 ="xlc_zhufuka_sf_003";
          public static readonly string _xlc_zhufuka_sf_004 ="xlc_zhufuka_sf_004";
          public static readonly string _xlc_zhufuka_ts ="xlc_zhufuka_ts";
          public static readonly string _xlc_zhufuka_zf_001 ="xlc_zhufuka_zf_001";
          public static readonly string _xlc_zhufuka_zf_002 ="xlc_zhufuka_zf_002";

        }


        public class TreasureTowerView : UIAtlasSpriteObject
        {
          public static readonly string _mrcz_baozangta ="mrcz_baozangta";
          public static readonly string _mrcz_baozangta_di ="mrcz_baozangta_di";
          public static readonly string _mrcz_baozangta_pangwa ="mrcz_baozangta_pangwa";
          public static readonly string _mrcz_button_tanbao ="mrcz_button_tanbao";

        }


        public class UIBase : UIAtlasSpriteObject
        {
          public static readonly string _beibao_xuanzhongkuang ="beibao_xuanzhongkuang";
          public static readonly string _Button_jia ="Button_jia";
          public static readonly string _Button_jian ="Button_jian";
          public static readonly string _button_xkmj_jiesutansuo ="button_xkmj_jiesutansuo";
          public static readonly string _chenghao_di ="chenghao_di";
          public static readonly string _ch_biaoqian ="ch_biaoqian";
          public static readonly string _common_bosstouxiang ="common_bosstouxiang";
          public static readonly string _common_botton_tiaozhan ="common_botton_tiaozhan";
          public static readonly string _common_button_fanhui ="common_button_fanhui";
          public static readonly string _common_button_gantanhao ="common_button_gantanhao";
          public static readonly string _common_button_gantanhao1 ="common_button_gantanhao1";
          public static readonly string _common_button_hong ="common_button_hong";
          public static readonly string _common_button_hong_xiao ="common_button_hong_xiao";
          public static readonly string _common_button_huang ="common_button_huang";
          public static readonly string _common_button_huang_xiao ="common_button_huang_xiao";
          public static readonly string _common_button_jia ="common_button_jia";
          public static readonly string _common_button_jieshou ="common_button_jieshou";
          public static readonly string _common_button_jujue ="common_button_jujue";
          public static readonly string _common_button_jujuecha ="common_button_jujuecha";
          public static readonly string _common_button_lan ="common_button_lan";
          public static readonly string _common_button_lan_xiao ="common_button_lan_xiao";
          public static readonly string _common_button_lv ="common_button_lv";
          public static readonly string _common_button_lv_xiao ="common_button_lv_xiao";
          public static readonly string _common_button_tab_weixuanzhong ="common_button_tab_weixuanzhong";
          public static readonly string _common_button_tab_xuanzhong ="common_button_tab_xuanzhong";
          public static readonly string _common_button_teshu ="common_button_teshu";
          public static readonly string _common_button_weixuanzhong ="common_button_weixuanzhong";
          public static readonly string _common_button_wenhao ="common_button_wenhao";
          public static readonly string _common_button_xuanzhong ="common_button_xuanzhong";
          public static readonly string _common_button_zhandou ="common_button_zhandou";
          public static readonly string _common_button_zuoqie ="common_button_zuoqie";
          public static readonly string _common_dangqianzhuangtai ="common_dangqianzhuangtai";
          public static readonly string _common_di_biaoti ="common_di_biaoti";
          public static readonly string _common_di_dabiaoti ="common_di_dabiaoti";
          public static readonly string _common_di_dabiaoti_fenge ="common_di_dabiaoti_fenge";
          public static readonly string _common_di_dabiaoti_guang ="common_di_dabiaoti_guang";
          public static readonly string _common_di_dangeshuxing ="common_di_dangeshuxing";
          public static readonly string _common_di_dangeshuxing2 ="common_di_dangeshuxing2";
          public static readonly string _common_di_dangeshuxing3 ="common_di_dangeshuxing3";
          public static readonly string _common_di_dangeshuxing3_glow2 ="common_di_dangeshuxing3_glow2";
          public static readonly string _common_di_erjikuang2 ="common_di_erjikuang2";
          public static readonly string _common_di_erjikuang4 ="common_di_erjikuang4";
          public static readonly string _common_di_gongnengdi ="common_di_gongnengdi";
          public static readonly string _common_di_gou ="common_di_gou";
          public static readonly string _common_di_guang_you ="common_di_guang_you";
          public static readonly string _common_di_haoyou2 ="common_di_haoyou2";
          public static readonly string _common_di_huobi ="common_di_huobi";
          public static readonly string _common_di_huobixiaohao ="common_di_huobixiaohao";
          public static readonly string _common_di_jianjianbantoudi ="common_di_jianjianbantoudi";
          public static readonly string _common_di_jiaobiao ="common_di_jiaobiao";
          public static readonly string _common_di_jineng2_zhezhao ="common_di_jineng2_zhezhao";
          public static readonly string _common_di_jinengzhuang ="common_di_jinengzhuang";
          public static readonly string _common_di_kapaichao ="common_di_kapaichao";
          public static readonly string _common_di_kongbaiye ="common_di_kongbaiye";
          public static readonly string _common_di_liebiao ="common_di_liebiao";
          public static readonly string _common_di_liebiaofenge ="common_di_liebiaofenge";
          public static readonly string _common_di_liebiaoguang ="common_di_liebiaoguang";
          public static readonly string _common_di_liebiaoguang2 ="common_di_liebiaoguang2";
          public static readonly string _common_di_mask ="common_di_mask";
          public static readonly string _common_di_shensekuang ="common_di_shensekuang";
          public static readonly string _common_di_shuliang ="common_di_shuliang";
          public static readonly string _common_di_shuxing ="common_di_shuxing";
          public static readonly string _common_di_tips ="common_di_tips";
          public static readonly string _common_di_Title ="common_di_Title";
          public static readonly string _common_di_top ="common_di_top";
          public static readonly string _common_di_touxiangxxdi ="common_di_touxiangxxdi";
          public static readonly string _common_di_vip2 ="common_di_vip2";
          public static readonly string _common_di_xiaobiaoti3 ="common_di_xiaobiaoti3";
          public static readonly string _common_di_xibiankuang ="common_di_xibiankuang";
          public static readonly string _common_di_xinxi ="common_di_xinxi";
          public static readonly string _common_di_xinxitishi ="common_di_xinxitishi";
          public static readonly string _common_di_yeka ="common_di_yeka";
          public static readonly string _common_di_yekaxiushi ="common_di_yekaxiushi";
          public static readonly string _common_di_zhandouli ="common_di_zhandouli";
          public static readonly string _common_di_zuixiaokuang ="common_di_zuixiaokuang";
          public static readonly string _common_di_zuixiaokuangbt ="common_di_zuixiaokuangbt";
          public static readonly string _common_duiwu_weixuanzhong ="common_duiwu_weixuanzhong";
          public static readonly string _common_fengexian2 ="common_fengexian2";
          public static readonly string _common_gaojie ="common_gaojie";
          public static readonly string _common_gou_bg ="common_gou_bg";
          public static readonly string _common_hongdian ="common_hongdian";
          public static readonly string _common_hongdian2 ="common_hongdian2";
          public static readonly string _common_hongdian_new ="common_hongdian_new";
          public static readonly string _common_huobi_tanlanzhi ="common_huobi_tanlanzhi";
          public static readonly string _common_icon_buff ="common_icon_buff";
          public static readonly string _common_icon_fengexian ="common_icon_fengexian";
          public static readonly string _common_icon_fengexian_guang ="common_icon_fengexian_guang";
          public static readonly string _common_icon_jifen2 ="common_icon_jifen2";
          public static readonly string _common_icon_jinengsuo ="common_icon_jinengsuo";
          public static readonly string _common_icon_liaotian ="common_icon_liaotian";
          public static readonly string _common_icon_paihangbang ="common_icon_paihangbang";
          public static readonly string _common_icon_shangla ="common_icon_shangla";
          public static readonly string _common_icon_weikaiqi ="common_icon_weikaiqi";
          public static readonly string _common_icon_xiala ="common_icon_xiala";
          public static readonly string _common_icon_zhandouli ="common_icon_zhandouli";
          public static readonly string _common_jianglibaoxiang ="common_jianglibaoxiang";
          public static readonly string _common_jianglibaoxiang2 ="common_jianglibaoxiang2";
          public static readonly string _common_jianglibaoxiang3 ="common_jianglibaoxiang3";
          public static readonly string _common_jianglibaoxiang3_l ="common_jianglibaoxiang3_l";
          public static readonly string _common_jiban_di_mingzi ="common_jiban_di_mingzi";
          public static readonly string _common_jindudi ="common_jindudi";
          public static readonly string _common_jindudi2 ="common_jindudi2";
          public static readonly string _common_jindu_hong ="common_jindu_hong";
          public static readonly string _common_jindu_hong_gaoguang ="common_jindu_hong_gaoguang";
          public static readonly string _common_jindu_lan ="common_jindu_lan";
          public static readonly string _common_jindu_lan_gaoguang ="common_jindu_lan_gaoguang";
          public static readonly string _common_jindu_lv ="common_jindu_lv";
          public static readonly string _common_jindu_lv_gaoguang ="common_jindu_lv_gaoguang";
          public static readonly string _common_jinhuajiantou ="common_jinhuajiantou";
          public static readonly string _common_liebiaodi_fengexian ="common_liebiaodi_fengexian";
          public static readonly string _common_mlyl_bg_touxiang ="common_mlyl_bg_touxiang";
          public static readonly string _common_moling_bg_hx_cheng ="common_moling_bg_hx_cheng";
          public static readonly string _common_moling_bg_hx_hong ="common_moling_bg_hx_hong";
          public static readonly string _common_moling_bg_hx_lan ="common_moling_bg_hx_lan";
          public static readonly string _common_moling_bg_hx_lv ="common_moling_bg_hx_lv";
          public static readonly string _common_moling_bg_hx_zi ="common_moling_bg_hx_zi";
          public static readonly string _common_moling_bg_pt_cheng ="common_moling_bg_pt_cheng";
          public static readonly string _common_moling_bg_pt_hong ="common_moling_bg_pt_hong";
          public static readonly string _common_moling_bg_pt_lan ="common_moling_bg_pt_lan";
          public static readonly string _common_moling_bg_pt_lv ="common_moling_bg_pt_lv";
          public static readonly string _common_moling_bg_pt_zi ="common_moling_bg_pt_zi";
          public static readonly string _common_moling_fengexian_xin ="common_moling_fengexian_xin";
          public static readonly string _common_mz_lv ="common_mz_lv";
          public static readonly string _common_mz_lv_bai ="common_mz_lv_bai";
          public static readonly string _common_paihangbangBG ="common_paihangbangBG";
          public static readonly string _common_pinzhidi ="common_pinzhidi";
          public static readonly string _common_riqifengexian ="common_riqifengexian";
          public static readonly string _common_shaixuan_botton ="common_shaixuan_botton";
          public static readonly string _common_shaixuan_di ="common_shaixuan_di";
          public static readonly string _common_shouqin ="common_shouqin";
          public static readonly string _common_tipsfengexian ="common_tipsfengexian";
          public static readonly string _common_tipsfengexiandian ="common_tipsfengexiandian";
          public static readonly string _common_wenzijianbiandi ="common_wenzijianbiandi";
          public static readonly string _common_yilingqu ="common_yilingqu";
          public static readonly string _common_yindaojiantou ="common_yindaojiantou";
          public static readonly string _common_zhanqian_bosskuang ="common_zhanqian_bosskuang";
          public static readonly string _common_zhezhao ="common_zhezhao";
          public static readonly string _cwjh_dengjidi ="cwjh_dengjidi";
          public static readonly string _cwsp_di_jindudi ="cwsp_di_jindudi";
          public static readonly string _cw_button_chakan ="cw_button_chakan";
          public static readonly string _cw_button_suokai ="cw_button_suokai";
          public static readonly string _cw_di_fengexian ="cw_di_fengexian";
          public static readonly string _cw_di_xinxi ="cw_di_xinxi";
          public static readonly string _cw_icon_bs ="cw_icon_bs";
          public static readonly string _cw_icon_pinglun ="cw_icon_pinglun";
          public static readonly string _cw_juexing_bg3 ="cw_juexing_bg3";
          public static readonly string _cw_pailie_button ="cw_pailie_button";
          public static readonly string _cw_pailie_di ="cw_pailie_di";
          public static readonly string _cw_zhiyeweixuanzhong ="cw_zhiyeweixuanzhong";
          public static readonly string _cw_zhiyexuanzhong ="cw_zhiyexuanzhong";
          public static readonly string _czgj_di_fangtou ="czgj_di_fangtou";
          public static readonly string _czgj_di_tishi ="czgj_di_tishi";
          public static readonly string _czgj_di_tishij ="czgj_di_tishij";
          public static readonly string _czgj_di_yuantou ="czgj_di_yuantou";
          public static readonly string _czgj_jiangli ="czgj_jiangli";
          public static readonly string _czgj_songmoling ="czgj_songmoling";
          public static readonly string _czgj_youliwu ="czgj_youliwu";
          public static readonly string _fwqh_di_dengjiqianghua ="fwqh_di_dengjiqianghua";
          public static readonly string _glow_0192 ="glow_0192";
          public static readonly string _glow_0196 ="glow_0196";
          public static readonly string _hd_button_shang1 ="hd_button_shang1";
          public static readonly string _hd_button_zuo1 ="hd_button_zuo1";
          public static readonly string _hd_button_zuo2 ="hd_button_zuo2";
          public static readonly string _hd_icon_xiala ="hd_icon_xiala";
          public static readonly string _hd_icon_xiala1 ="hd_icon_xiala1";
          public static readonly string _hd_icon_xiaowu ="hd_icon_xiaowu";
          public static readonly string _hylb_button_zhantie ="hylb_button_zhantie";
          public static readonly string _hylb_dengjidi ="hylb_dengjidi";
          public static readonly string _hylb_dengjidi2 ="hylb_dengjidi2";
          public static readonly string _hylb_di_biaoqingdi1 ="hylb_di_biaoqingdi1";
          public static readonly string _hylb_di_biaoqingdi2 ="hylb_di_biaoqingdi2";
          public static readonly string _hylb_di_duihuakuang ="hylb_di_duihuakuang";
          public static readonly string _hylb_di_shurukuang ="hylb_di_shurukuang";
          public static readonly string _icon_bossyaoshi ="icon_bossyaoshi";
          public static readonly string _jiban_tubiaodi ="jiban_tubiaodi";
          public static readonly string _jineng_manjidi ="jineng_manjidi";
          public static readonly string _jingjichang_chacha ="jingjichang_chacha";
          public static readonly string _juqin_bg_duihua ="juqin_bg_duihua";
          public static readonly string _juqin_bg_mask ="juqin_bg_mask";
          public static readonly string _juqin_bg_mingzi ="juqin_bg_mingzi";
          public static readonly string _juqin_jixu ="juqin_jixu";
          public static readonly string _juqin_tiaoguo ="juqin_tiaoguo";
          public static readonly string _kqzd_di_difangzhenrong ="kqzd_di_difangzhenrong";
          public static readonly string _kqzd_di_xiaobiaoti ="kqzd_di_xiaobiaoti";
          public static readonly string _kqzd_icon_lueduojilu ="kqzd_icon_lueduojilu";
          public static readonly string _kqzd_ziyuanquan ="kqzd_ziyuanquan";
          public static readonly string _kuangqu_di_info01 ="kuangqu_di_info01";
          public static readonly string _lts_rytq_fengexian ="lts_rytq_fengexian";
          public static readonly string _lt_button_shensuo ="lt_button_shensuo";
          public static readonly string _lt_di_bantoudadi ="lt_di_bantoudadi";
          public static readonly string _mjts_di_tongguo ="mjts_di_tongguo";
          public static readonly string _mjts_icon_biandui ="mjts_icon_biandui";
          public static readonly string _mjts_icon_dangqianjiangli ="mjts_icon_dangqianjiangli";
          public static readonly string _mjts_icon_shangsheng ="mjts_icon_shangsheng";
          public static readonly string _mjts_icon_xiajiang ="mjts_icon_xiajiang";
          public static readonly string _mjtx_zhuzhen ="mjtx_zhuzhen";
          public static readonly string _moling_bg_TAB ="moling_bg_TAB";
          public static readonly string _moling_bg_zhanli ="moling_bg_zhanli";
          public static readonly string _moling_TAB_xuanzhong ="moling_TAB_xuanzhong";
          public static readonly string _mrcz_baozangta1 ="mrcz_baozangta1";
          public static readonly string _mwsl_paihangfenge ="mwsl_paihangfenge";
          public static readonly string _pata_button_tiaoz ="pata_button_tiaoz";
          public static readonly string _renwu_jianglidi ="renwu_jianglidi";
          public static readonly string _ryzl_button_bofang ="ryzl_button_bofang";
          public static readonly string _ryzl_rongyaobang_hongbao ="ryzl_rongyaobang_hongbao";
          public static readonly string _sc_botton_guanbi ="sc_botton_guanbi";
          public static readonly string _sc_button_chongzhi ="sc_button_chongzhi";
          public static readonly string _shangdiantubiao  ="shangdiantubiao ";
          public static readonly string _shenqi_biaotidi2 ="shenqi_biaotidi2";
          public static readonly string _shenqi_dengjidi ="shenqi_dengjidi";
          public static readonly string _shenqi_di ="shenqi_di";
          public static readonly string _shenqi_xiaobiaoti2 ="shenqi_xiaobiaoti2";
          public static readonly string _texiaoguang ="texiaoguang";
          public static readonly string _tsdxc_icon_pm1 ="tsdxc_icon_pm1";
          public static readonly string _tsdxc_icon_pm2 ="tsdxc_icon_pm2";
          public static readonly string _tsdxc_icon_pm3 ="tsdxc_icon_pm3";
          public static readonly string _wdrq_dibian ="wdrq_dibian";
          public static readonly string _wdrq_di_duihuakuang ="wdrq_di_duihuakuang";
          public static readonly string _wenhao ="wenhao";
          public static readonly string _wuqi_tab_xx1 ="wuqi_tab_xx1";
          public static readonly string _wuqi_tab_xx2 ="wuqi_tab_xx2";
          public static readonly string _xld_di_xuanxiangxian ="xld_di_xuanxiangxian";
          public static readonly string _xld_icon_bianji ="xld_icon_bianji";
          public static readonly string _xld_icon_jia1 ="xld_icon_jia1";
          public static readonly string _xld_shijian_baoxiang ="xld_shijian_baoxiang";
          public static readonly string _xly_bg_tips_guanbi ="xly_bg_tips_guanbi";
          public static readonly string _xly_button_cheng ="xly_button_cheng";
          public static readonly string _xly_button_hui ="xly_button_hui";
          public static readonly string _xly_button_lv ="xly_button_lv";
          public static readonly string _xly_fmsl_fengexian ="xly_fmsl_fengexian";
          public static readonly string _xsjf_tab_weikaiqi ="xsjf_tab_weikaiqi";
          public static readonly string _xuanshang_yeqian_xuanzhong ="xuanshang_yeqian_xuanzhong";
          public static readonly string _xuyuan_xinxibg ="xuyuan_xinxibg";
          public static readonly string _xyc_yilingqu ="xyc_yilingqu";
          public static readonly string _youjian_icon_xian ="youjian_icon_xian";
          public static readonly string _yqsl_di_xuetiao ="yqsl_di_xuetiao";
          public static readonly string _yqsl_gongxitongguan_mz ="yqsl_gongxitongguan_mz";
          public static readonly string _yqsl_icon_suo ="yqsl_icon_suo";
          public static readonly string _yqsl_jiangpd ="yqsl_jiangpd";
          public static readonly string _zdyml_icon ="zdyml_icon";
          public static readonly string _zhandou_di_xuetiao2 ="zhandou_di_xuetiao2";
          public static readonly string _zhanli_bg ="zhanli_bg";
          public static readonly string _zhanli_icon ="zhanli_icon";
          public static readonly string _zhanli_icon2 ="zhanli_icon2";
          public static readonly string _zhuxian_baoxiang_01 ="zhuxian_baoxiang_01";
          public static readonly string _zhuxian_baoxiang_02 ="zhuxian_baoxiang_02";
          public static readonly string _zhuxian_baoxiang_03 ="zhuxian_baoxiang_03";
          public static readonly string _zjm_button_gongnengshensuo ="zjm_button_gongnengshensuo";
          public static readonly string _zjm_chongwu ="zjm_chongwu";
          public static readonly string _zjm_dengjilibao ="zjm_dengjilibao";
          public static readonly string _zjm_di_vip ="zjm_di_vip";
          public static readonly string _zjm_fuwen ="zjm_fuwen";
          public static readonly string _zjm_gantanhao_huang ="zjm_gantanhao_huang";
          public static readonly string _zjm_gantanhao_hui ="zjm_gantanhao_hui";
          public static readonly string _zjm_gantanhao_lv ="zjm_gantanhao_lv";
          public static readonly string _zjm_gongnengdi_3 ="zjm_gongnengdi_3";
          public static readonly string _zjm_gongnengdi_glow ="zjm_gongnengdi_glow";
          public static readonly string _zjm_renwu ="zjm_renwu";
          public static readonly string _zjm_vip ="zjm_vip";
          public static readonly string _zjm_xitongtongzhi ="zjm_xitongtongzhi";
          public static readonly string _zxbaoxiang_di ="zxbaoxiang_di";
          public static readonly string _zxcg_botton_jixu ="zxcg_botton_jixu";
          public static readonly string _zxcg_botton_jixujiantou ="zxcg_botton_jixujiantou";
          public static readonly string _zxcg_icon_kuaisuguaji ="zxcg_icon_kuaisuguaji";
          public static readonly string _zxcg_icon_shuoming ="zxcg_icon_shuoming";
          public static readonly string _zxcg_xiayiguan ="zxcg_xiayiguan";
          public static readonly string _zxjq_gbjq_tb ="zxjq_gbjq_tb";

        }


        public class UIBase2 : UIAtlasSpriteObject
        {
          public static readonly string _beibao_louceng ="beibao_louceng";
          public static readonly string _beizhan_jineng_yizhuangbei_mz ="beizhan_jineng_yizhuangbei_mz";
          public static readonly string _chongzhi_di_yeka ="chongzhi_di_yeka";
          public static readonly string _cjh_051 ="cjh_051";
          public static readonly string _cjiu_bg_baoxiang ="cjiu_bg_baoxiang";
          public static readonly string _common_botton_fenxiang ="common_botton_fenxiang";
          public static readonly string _common_btn_zxrw1 ="common_btn_zxrw1";
          public static readonly string _common_btn_zxrw2 ="common_btn_zxrw2";
          public static readonly string _common_btn_zxrw3 ="common_btn_zxrw3";
          public static readonly string _common_di_bg ="common_di_bg";
          public static readonly string _common_di_haoyou ="common_di_haoyou";
          public static readonly string _common_di_haoyou_tabdi ="common_di_haoyou_tabdi";
          public static readonly string _common_di_kongbaiyeNPC ="common_di_kongbaiyeNPC";
          public static readonly string _common_di_liebiaofenge1 ="common_di_liebiaofenge1";
          public static readonly string _common_di_xiaobiaoti ="common_di_xiaobiaoti";
          public static readonly string _common_di_xiaobiaoti2 ="common_di_xiaobiaoti2";
          public static readonly string _common_duiwu_xuanzhong ="common_duiwu_xuanzhong";
          public static readonly string _common_icon_biaoqian_baofa ="common_icon_biaoqian_baofa";
          public static readonly string _common_icon_biaoqian_fangyu ="common_icon_biaoqian_fangyu";
          public static readonly string _common_icon_biaoqian_jianyi ="common_icon_biaoqian_jianyi";
          public static readonly string _common_icon_biaoqian_kongzhi ="common_icon_biaoqian_kongzhi";
          public static readonly string _common_icon_biaoqian_qunshang ="common_icon_biaoqian_qunshang";
          public static readonly string _common_icon_biaoqian_zengyi ="common_icon_biaoqian_zengyi";
          public static readonly string _common_icon_biaoqian_zhiliao ="common_icon_biaoqian_zhiliao";
          public static readonly string _common_icon_jia1 ="common_icon_jia1";
          public static readonly string _common_icon_jia2 ="common_icon_jia2";
          public static readonly string _common_icon_jihua ="common_icon_jihua";
          public static readonly string _common_icon_shanian ="common_icon_shanian";
          public static readonly string _common_icon_shijian ="common_icon_shijian";
          public static readonly string _common_icon_xingxinghong ="common_icon_xingxinghong";
          public static readonly string _common_icon_xingxinghuang ="common_icon_xingxinghuang";
          public static readonly string _common_icon_xingxinghui ="common_icon_xingxinghui";
          public static readonly string _common_icon_zhiye_all ="common_icon_zhiye_all";
          public static readonly string _common_icon_zhiye_diyu ="common_icon_zhiye_diyu";
          public static readonly string _common_icon_zhiye_diyu2 ="common_icon_zhiye_diyu2";
          public static readonly string _common_icon_zhiye_manhuang ="common_icon_zhiye_manhuang";
          public static readonly string _common_icon_zhiye_manhuang2 ="common_icon_zhiye_manhuang2";
          public static readonly string _common_icon_zhiye_shenyuan ="common_icon_zhiye_shenyuan";
          public static readonly string _common_icon_zhiye_shenyuan2 ="common_icon_zhiye_shenyuan2";
          public static readonly string _common_icon_zhiye_ziran ="common_icon_zhiye_ziran";
          public static readonly string _common_icon_zhiye_ziran2 ="common_icon_zhiye_ziran2";
          public static readonly string _common_icon_zhufukabao ="common_icon_zhufukabao";
          public static readonly string _common_jiantou_tisheng ="common_jiantou_tisheng";
          public static readonly string _common_jindutiao_dian1 ="common_jindutiao_dian1";
          public static readonly string _common_jindutiao_dian2 ="common_jindutiao_dian2";
          public static readonly string _common_mjkq_frame_wenzi ="common_mjkq_frame_wenzi";
          public static readonly string _common_moling_hexing_cheng ="common_moling_hexing_cheng";
          public static readonly string _common_moling_hexing_hong ="common_moling_hexing_hong";
          public static readonly string _common_moling_hexing_lan ="common_moling_hexing_lan";
          public static readonly string _common_moling_hexing_lv ="common_moling_hexing_lv";
          public static readonly string _common_moling_hexing_zi ="common_moling_hexing_zi";
          public static readonly string _common_xly_ch_jin ="common_xly_ch_jin";
          public static readonly string _common_xly_ch_lan ="common_xly_ch_lan";
          public static readonly string _common_xly_ch_zi ="common_xly_ch_zi";
          public static readonly string _common_xly_jiantou1 ="common_xly_jiantou1";
          public static readonly string _common_xly_jiantou2 ="common_xly_jiantou2";
          public static readonly string _common_yz_icon_moling1 ="common_yz_icon_moling1";
          public static readonly string _common_zhanqian_zuijintongguan ="common_zhanqian_zuijintongguan";
          public static readonly string _cwwt_icon_pinzhi_hong ="cwwt_icon_pinzhi_hong";
          public static readonly string _cwwt_icon_pinzhi_huang ="cwwt_icon_pinzhi_huang";
          public static readonly string _cwwt_icon_pinzhi_hui ="cwwt_icon_pinzhi_hui";
          public static readonly string _cwwt_icon_pinzhi_lan ="cwwt_icon_pinzhi_lan";
          public static readonly string _cwwt_icon_pinzhi_lv ="cwwt_icon_pinzhi_lv";
          public static readonly string _cwwt_icon_pinzhi_zi ="cwwt_icon_pinzhi_zi";
          public static readonly string _cwwt_shengji2 ="cwwt_shengji2";
          public static readonly string _cw_button_suoguan ="cw_button_suoguan";
          public static readonly string _cw_icon_zhonglan1 ="cw_icon_zhonglan1";
          public static readonly string _cw_icon_zhonglan2 ="cw_icon_zhonglan2";
          public static readonly string _cw_jiahao ="cw_jiahao";
          public static readonly string _cw_mz_xhd ="cw_mz_xhd";
          public static readonly string _cw_mz_zhuanhuanzhong ="cw_mz_zhuanhuanzhong";
          public static readonly string _cw_suodingzhong_mz ="cw_suodingzhong_mz";
          public static readonly string _cw_zuduizhong_mz ="cw_zuduizhong_mz";
          public static readonly string _czgj_xiaodi ="czgj_xiaodi";
          public static readonly string _dafuwong_di_tiaomu ="dafuwong_di_tiaomu";
          public static readonly string _di_hqtj ="di_hqtj";
          public static readonly string _di_zuigao ="di_zuigao";
          public static readonly string _fwbb_1 ="fwbb_1";
          public static readonly string _fwbb_jiantouda ="fwbb_jiantouda";
          public static readonly string _fwmz_icon_sc ="fwmz_icon_sc";
          public static readonly string _fwmz_mz_xianding ="fwmz_mz_xianding";
          public static readonly string _gongxun_tubiao ="gongxun_tubiao";
          public static readonly string _jiban_cheng ="jiban_cheng";
          public static readonly string _jiban_di_1 ="jiban_di_1";
          public static readonly string _jiban_di_2 ="jiban_di_2";
          public static readonly string _jiban_di_4 ="jiban_di_4";
          public static readonly string _jiban_di_6 ="jiban_di_6";
          public static readonly string _jiban_di_8 ="jiban_di_8";
          public static readonly string _jiban_di_miaosu ="jiban_di_miaosu";
          public static readonly string _jiban_di_zi ="jiban_di_zi";
          public static readonly string _jiban_hong ="jiban_hong";
          public static readonly string _jiban_lv ="jiban_lv";
          public static readonly string _kqzd_icon_bai ="kqzd_icon_bai";
          public static readonly string _kqzd_icon_sheng ="kqzd_icon_sheng";
          public static readonly string _leitai_bg_mask ="leitai_bg_mask";
          public static readonly string _leitai_tq_mwsl ="leitai_tq_mwsl";
          public static readonly string _leitai_tq_qytz ="leitai_tq_qytz";
          public static readonly string _leitai_tq_qyzsl ="leitai_tq_qyzsl";
          public static readonly string _leitai_tq_rysd ="leitai_tq_rysd";
          public static readonly string _leitai_tq_ttzl ="leitai_tq_ttzl";
          public static readonly string _leitai_tq_zbx ="leitai_tq_zbx";
          public static readonly string _leitai_tq_zd ="leitai_tq_zd";
          public static readonly string _mjts_icon_baoji ="mjts_icon_baoji";
          public static readonly string _mjts_icon_fangyu ="mjts_icon_fangyu";
          public static readonly string _mjts_icon_gongfangxue ="mjts_icon_gongfangxue";
          public static readonly string _mjts_icon_gongji ="mjts_icon_gongji";
          public static readonly string _mjts_icon_shengming ="mjts_icon_shengming";
          public static readonly string _mlyl_yijiesuo ="mlyl_yijiesuo";
          public static readonly string _mwsl_bg_tanchuang ="mwsl_bg_tanchuang";
          public static readonly string _mwsl_di_tuijianzhanli ="mwsl_di_tuijianzhanli";
          public static readonly string _mwsl_fengexian ="mwsl_fengexian";
          public static readonly string _mwsl_swts_bg_di ="mwsl_swts_bg_di";
          public static readonly string _mwsl_xuanzhongkuang ="mwsl_xuanzhongkuang";
          public static readonly string _pipei_icon_renwu ="pipei_icon_renwu";
          public static readonly string _playskill_01 ="playskill_01";
          public static readonly string _playskill_02 ="playskill_02";
          public static readonly string _playskill_03 ="playskill_03";
          public static readonly string _playskill_04 ="playskill_04";
          public static readonly string _playskill_05 ="playskill_05";
          public static readonly string _playskill_06 ="playskill_06";
          public static readonly string _qysl_mz_yizhenwang ="qysl_mz_yizhenwang";
          public static readonly string _ryzl_button_xiangqing ="ryzl_button_xiangqing";
          public static readonly string _ryzl_danmudi ="ryzl_danmudi";
          public static readonly string _ryzl_danmuguan ="ryzl_danmuguan";
          public static readonly string _ryzl_danmu_kai ="ryzl_danmu_kai";
          public static readonly string _ryzl_danmu_kaiguandi ="ryzl_danmu_kaiguandi";
          public static readonly string _shangcheng_icon_bg ="shangcheng_icon_bg";
          public static readonly string _shangcheng_xuanzhong ="shangcheng_xuanzhong";
          public static readonly string _shenqi_button_lingqu ="shenqi_button_lingqu";
          public static readonly string _shenqi_jindu_1 ="shenqi_jindu_1";
          public static readonly string _shenqi_jindu_2 ="shenqi_jindu_2";
          public static readonly string _shenqi_jindu_di ="shenqi_jindu_di";
          public static readonly string _shenqi_jindu_di2 ="shenqi_jindu_di2";
          public static readonly string _shouchong_guanbi ="shouchong_guanbi";
          public static readonly string _tqxl_biaotou ="tqxl_biaotou";
          public static readonly string _ui_textures_07 ="ui_textures_07";
          public static readonly string _ui_xinshouyindao_eff02 ="ui_xinshouyindao_eff02";
          public static readonly string _vip_di_lingxing ="vip_di_lingxing";
          public static readonly string _wjjt_bg_tips ="wjjt_bg_tips";
          public static readonly string _xuyuan_di_ms ="xuyuan_di_ms";
          public static readonly string _ygzh_jiantou ="ygzh_jiantou";
          public static readonly string _ygzh_tishidi ="ygzh_tishidi";
          public static readonly string _ygzh_zhaohuan_gaoji ="ygzh_zhaohuan_gaoji";
          public static readonly string _ygzh_zhaohuan_putong ="ygzh_zhaohuan_putong";
          public static readonly string _yz_ditu_button_chakan ="yz_ditu_button_chakan";
          public static readonly string _yz_ditu_yuandi ="yz_ditu_yuandi";
          public static readonly string _yz_icon_tili ="yz_icon_tili";
          public static readonly string _yz_icon_tilidi ="yz_icon_tilidi";
          public static readonly string _zdyml_weixuanzhong ="zdyml_weixuanzhong";
          public static readonly string _zdyml_xuanzhong ="zdyml_xuanzhong";

        }


        public class UIEffect : UIAtlasSpriteObject
        {
          public static readonly string _uieffect_glow_001 ="uieffect_glow_001";
          public static readonly string _uieffect_glow_002 ="uieffect_glow_002";
          public static readonly string _uieffect_glow_003 ="uieffect_glow_003";
          public static readonly string _uieffect_glow_005 ="uieffect_glow_005";
          public static readonly string _uieffect_glow_008 ="uieffect_glow_008";
          public static readonly string _uieffect_zhen_01 ="uieffect_zhen_01";
          public static readonly string _uieffect_zhen_02 ="uieffect_zhen_02";
          public static readonly string _uieffect_zhen_03 ="uieffect_zhen_03";
          public static readonly string _uieffect_zhen_04 ="uieffect_zhen_04";
          public static readonly string _uieffect_zhen_05 ="uieffect_zhen_05";
          public static readonly string _uieffect_zhen_06 ="uieffect_zhen_06";
          public static readonly string _uieffect_zhen_07 ="uieffect_zhen_07";
          public static readonly string _ui_effect_5003 ="ui_effect_5003";
          public static readonly string _ui_eff_guang_01 ="ui_eff_guang_01";
          public static readonly string _ui_jzjs_glow_001 ="ui_jzjs_glow_001";
          public static readonly string _ui_jzjs_glow_002 ="ui_jzjs_glow_002";
          public static readonly string _ui_textures_04 ="ui_textures_04";
          public static readonly string _ui_textures_06 ="ui_textures_06";

        }


        public class UniversalRankView : UIAtlasSpriteObject
        {
          public static readonly string _ryq_paihangdi_1 ="ryq_paihangdi_1";
          public static readonly string _ryq_paihangdi_2 ="ryq_paihangdi_2";
          public static readonly string _ryq_paihangdi_3 ="ryq_paihangdi_3";
          public static readonly string _ryq_paihangdi_4 ="ryq_paihangdi_4";
          public static readonly string _ryq_paihangdi_4_zs ="ryq_paihangdi_4_zs";
          public static readonly string _ryq_paihang_bg ="ryq_paihang_bg";
          public static readonly string _ryq_paihang_leimu ="ryq_paihang_leimu";
          public static readonly string _ryq_paihang_zhanli ="ryq_paihang_zhanli";
          public static readonly string _ryq_xuweiyidai ="ryq_xuweiyidai";

        }


        public class VipView : UIAtlasSpriteObject
        {
          public static readonly string _common_icon_zhuangsi ="common_icon_zhuangsi";
          public static readonly string _di_hqtj_icon_czhq ="di_hqtj_icon_czhq";
          public static readonly string _di_hqtj_icon_jbmw ="di_hqtj_icon_jbmw";
          public static readonly string _di_hqtj_icon_mwbx ="di_hqtj_icon_mwbx";
          public static readonly string _vip_di_tequan ="vip_di_tequan";
          public static readonly string _vip_di_tequandi ="vip_di_tequandi";
          public static readonly string _vip_mz_libao ="vip_mz_libao";
          public static readonly string _vip_mz_tequan ="vip_mz_tequan";

        }


        public class WheelView : UIAtlasSpriteObject
        {
          public static readonly string _mrlw_button ="mrlw_button";
          public static readonly string _mrlw_guanggao ="mrlw_guanggao";
          public static readonly string _mrlw_meiriliwu ="mrlw_meiriliwu";
          public static readonly string _mrlw_xuanzhong ="mrlw_xuanzhong";
          public static readonly string _mrlw_zhizhen ="mrlw_zhizhen";
          public static readonly string _mrlw_zhuanpan ="mrlw_zhuanpan";
          public static readonly string _mrlw_zhuanpandi ="mrlw_zhuanpandi";
          public static readonly string _mrlw_zhuanpankuang ="mrlw_zhuanpankuang";
          public static readonly string _mrlw_zhuanpanmohu ="mrlw_zhuanpanmohu";

        }


        public class Wiki : UIAtlasSpriteObject
        {
          public static readonly string _bk_baoshi ="bk_baoshi";
          public static readonly string _bk_di ="bk_di";
          public static readonly string _bk_fuwen ="bk_fuwen";
          public static readonly string _bk_gongming ="bk_gongming";
          public static readonly string _bk_jinjie ="bk_jinjie";
          public static readonly string _bk_juexing ="bk_juexing";
          public static readonly string _bk_shengji ="bk_shengji";
          public static readonly string _bk_shenqi ="bk_shenqi";
          public static readonly string _bk_tupo ="bk_tupo";

        }


        public class WishWellBanner : UIAtlasSpriteObject
        {
          public static readonly string _xuyuan_biaotibg ="xuyuan_biaotibg";
          public static readonly string _xuyuan_biaoti ="xuyuan_biaoti";
          public static readonly string _xuyuan_btn ="xuyuan_btn";
          public static readonly string _xuyuan_di ="xuyuan_di";
          public static readonly string _xuyuan_infobg ="xuyuan_infobg";
          public static readonly string _xuyuan_infobg02 ="xuyuan_infobg02";
          public static readonly string _xuyuan_infobg02_glow ="xuyuan_infobg02_glow";
          public static readonly string _xuyuan_juese ="xuyuan_juese";
          public static readonly string _xuyuan_Text ="xuyuan_Text";
          public static readonly string _xuyuan_Text_tanke ="xuyuan_Text_tanke";
          public static readonly string _xuyuan_Text_yuancheng ="xuyuan_Text_yuancheng";
          public static readonly string _xuyuan_Text_zhanshi ="xuyuan_Text_zhanshi";
          public static readonly string _xuyuan_Text_ ="xuyuan_Text_";

        }


        public class WishWellView : UIAtlasSpriteObject
        {
          public static readonly string _xuyuan_Button ="xuyuan_Button";
          public static readonly string _xuyuan_chibang ="xuyuan_chibang";
          public static readonly string _xuyuan_dizuo ="xuyuan_dizuo";
          public static readonly string _xuyuan_di_daoju ="xuyuan_di_daoju";
          public static readonly string _xuyuan_di_daoju_dq ="xuyuan_di_daoju_dq";
          public static readonly string _xuyuan_icon_bx ="xuyuan_icon_bx";
          public static readonly string _xuyuan_jindutiao01 ="xuyuan_jindutiao01";
          public static readonly string _xuyuan_jindutiao02 ="xuyuan_jindutiao02";
          public static readonly string _xuyuan_jindutiao03 ="xuyuan_jindutiao03";
          public static readonly string _xuyuan_jindutiao05 ="xuyuan_jindutiao05";
          public static readonly string _xuyuan_jindutiaobg ="xuyuan_jindutiaobg";
          public static readonly string _xuyuan_name02bg ="xuyuan_name02bg";
          public static readonly string _xuyuan_namebg ="xuyuan_namebg";
          public static readonly string _xuyuan_shuiqiu ="xuyuan_shuiqiu";
          public static readonly string _xuyuan_timebg ="xuyuan_timebg";
          public static readonly string _xuyuan_Tips ="xuyuan_Tips";
          public static readonly string _xuyuan_tishibg ="xuyuan_tishibg";
          public static readonly string _xuyuan_wenhao ="xuyuan_wenhao";
          public static readonly string _xuyuan_xuanzhong ="xuyuan_xuanzhong";
          public static readonly string _xuyuan_zhuangshi ="xuyuan_zhuangshi";
          public static readonly string _xuyuan_zhuangshi_guang ="xuyuan_zhuangshi_guang";
          public static readonly string _xuyuan_zhuangshi_guang2 ="xuyuan_zhuangshi_guang2";

        }


        public class WordMap : UIAtlasSpriteObject
        {
          public static readonly string _Center ="Center";
          public static readonly string _FiveUnLcok ="FiveUnLcok";
          public static readonly string _FourUnLcok ="FourUnLcok";
          public static readonly string _OneUnLock ="OneUnLock";
          public static readonly string _SevenUnLock ="SevenUnLock";
          public static readonly string _SixUnLock ="SixUnLock";
          public static readonly string _sjdt_da_1 ="sjdt_da_1";
          public static readonly string _sjdt_da_2 ="sjdt_da_2";
          public static readonly string _sjdt_da_3 ="sjdt_da_3";
          public static readonly string _sjdt_da_4 ="sjdt_da_4";
          public static readonly string _sjdt_da_5 ="sjdt_da_5";
          public static readonly string _sjdt_da_6 ="sjdt_da_6";
          public static readonly string _sjdt_da_7 ="sjdt_da_7";
          public static readonly string _sjdt_da_8 ="sjdt_da_8";
          public static readonly string _sjdt_nandu10_1 ="sjdt_nandu10_1";
          public static readonly string _sjdt_nandu10_2 ="sjdt_nandu10_2";
          public static readonly string _sjdt_nandu1_1 ="sjdt_nandu1_1";
          public static readonly string _sjdt_nandu1_2 ="sjdt_nandu1_2";
          public static readonly string _sjdt_nandu2_ ="sjdt_nandu2_";
          public static readonly string _sjdt_nandu2_1 ="sjdt_nandu2_1";
          public static readonly string _sjdt_nandu3_1 ="sjdt_nandu3_1";
          public static readonly string _sjdt_nandu3_2 ="sjdt_nandu3_2";
          public static readonly string _sjdt_nandu4_1 ="sjdt_nandu4_1";
          public static readonly string _sjdt_nandu4_2 ="sjdt_nandu4_2";
          public static readonly string _sjdt_nandu5_1 ="sjdt_nandu5_1";
          public static readonly string _sjdt_nandu5_2 ="sjdt_nandu5_2";
          public static readonly string _sjdt_nandu6_1 ="sjdt_nandu6_1";
          public static readonly string _sjdt_nandu6_2 ="sjdt_nandu6_2";
          public static readonly string _sjdt_nandu7_1 ="sjdt_nandu7_1";
          public static readonly string _sjdt_nandu7_2 ="sjdt_nandu7_2";
          public static readonly string _sjdt_nandu8_1 ="sjdt_nandu8_1";
          public static readonly string _sjdt_nandu8_2 ="sjdt_nandu8_2";
          public static readonly string _sjdt_nandu9_1 ="sjdt_nandu9_1";
          public static readonly string _sjdt_nandu9_2 ="sjdt_nandu9_2";
          public static readonly string _sjdt_nandu_di ="sjdt_nandu_di";
          public static readonly string _sjdt_nandu_jiantou ="sjdt_nandu_jiantou";
          public static readonly string _sjdt_nandu_tiao ="sjdt_nandu_tiao";
          public static readonly string _sjdt_xiao_10 ="sjdt_xiao_10";
          public static readonly string _sjdt_xiao_11 ="sjdt_xiao_11";
          public static readonly string _sjdt_xiao_12 ="sjdt_xiao_12";
          public static readonly string _sjdt_xiao_13 ="sjdt_xiao_13";
          public static readonly string _sjdt_xiao_14 ="sjdt_xiao_14";
          public static readonly string _sjdt_xiao_15 ="sjdt_xiao_15";
          public static readonly string _sjdt_xiao_16 ="sjdt_xiao_16";
          public static readonly string _sjdt_xiao_17 ="sjdt_xiao_17";
          public static readonly string _sjdt_xiao_18 ="sjdt_xiao_18";
          public static readonly string _sjdt_xiao_19 ="sjdt_xiao_19";
          public static readonly string _sjdt_xiao_20 ="sjdt_xiao_20";
          public static readonly string _sjdt_xiao_21 ="sjdt_xiao_21";
          public static readonly string _sjdt_xiao_22 ="sjdt_xiao_22";
          public static readonly string _sjdt_xiao_23 ="sjdt_xiao_23";
          public static readonly string _sjdt_xiao_9 ="sjdt_xiao_9";
          public static readonly string _ThreeUnLock ="ThreeUnLock";
          public static readonly string _Top ="Top";
          public static readonly string _Top_1 ="Top_1";
          public static readonly string _TwoUnLock ="TwoUnLock";
          public static readonly string _WordMapdi1 ="WordMapdi1";
          public static readonly string _WordMapdi2 ="WordMapdi2";
          public static readonly string _WordMapdi3 ="WordMapdi3";
          public static readonly string _WordMapdi4 ="WordMapdi4";
          public static readonly string _WorldMapchuansongmen ="WorldMapchuansongmen";
          public static readonly string _WorldMapdiaoxiang ="WorldMapdiaoxiang";
          public static readonly string _WorldMaphua1 ="WorldMaphua1";
          public static readonly string _WorldMaps1 ="WorldMaps1";
          public static readonly string _WorldMaps2 ="WorldMaps2";
          public static readonly string _WorldMaps3 ="WorldMaps3";
          public static readonly string _WorldMaps4 ="WorldMaps4";
          public static readonly string _WorldMaps56 ="WorldMaps56";
          public static readonly string _WorldMaps7 ="WorldMaps7";
          public static readonly string _WorldMapzuobiao ="WorldMapzuobiao";
          public static readonly string _zxcg_tongguandi ="zxcg_tongguandi";

        }


        public class WordMap_NA : UIAtlasSpriteObject
        {
          public static readonly string _Bottom ="Bottom";

        }


        public class ZeroBuy : UIAtlasSpriteObject
        {
          public static readonly string _lyg_di ="lyg_di";
          public static readonly string _lyg_di_bglow ="lyg_di_bglow";
          public static readonly string _lyg_di_fazhen ="lyg_di_fazhen";
          public static readonly string _lyg_mz ="lyg_mz";
          public static readonly string _lyg_quanquandi ="lyg_quanquandi";

        }


        public class Ziranshuxing : UIAtlasSpriteObject
        {
          public static readonly string _ziranshuxing_caodi ="ziranshuxing_caodi";
          public static readonly string _ziranshuxing_dashu ="ziranshuxing_dashu";

        }


        public class Ziranshuxing_NA : UIAtlasSpriteObject
        {
          public static readonly string _ziranshuxing_bg1 ="ziranshuxing_bg1";

        }


        public class Ziranzhanshi : UIAtlasSpriteObject
        {
          public static readonly string _ziranzhanshi_dashu ="ziranzhanshi_dashu";
          public static readonly string _ziranzhanshi_zhiran_1 ="ziranzhanshi_zhiran_1";

        }


        public class Ziranzhanshi_NA : UIAtlasSpriteObject
        {
          public static readonly string _ziranzhanshi_bg ="ziranzhanshi_bg";

        }


    }
}
