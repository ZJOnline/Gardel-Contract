using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

using ILRuntime.CLR.TypeSystem;
using ILRuntime.CLR.Method;
using ILRuntime.Runtime.Enviorment;
using ILRuntime.Runtime.Intepreter;
using ILRuntime.Runtime.Stack;
using ILRuntime.Reflection;
using ILRuntime.CLR.Utils;

namespace ILRuntime.Runtime.Generated
{
    unsafe class Excel_GameConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.GameConfig);

            field = type.GetField("resettime", flag);
            app.RegisterCLRFieldGetter(field, get_resettime_0);
            app.RegisterCLRFieldSetter(field, set_resettime_0);
            field = type.GetField("fightplaybackversion", flag);
            app.RegisterCLRFieldGetter(field, get_fightplaybackversion_1);
            app.RegisterCLRFieldSetter(field, set_fightplaybackversion_1);
            field = type.GetField("magicbosstime", flag);
            app.RegisterCLRFieldGetter(field, get_magicbosstime_2);
            app.RegisterCLRFieldSetter(field, set_magicbosstime_2);
            field = type.GetField("magictime", flag);
            app.RegisterCLRFieldGetter(field, get_magictime_3);
            app.RegisterCLRFieldSetter(field, set_magictime_3);
            field = type.GetField("magicrankawardzone", flag);
            app.RegisterCLRFieldGetter(field, get_magicrankawardzone_4);
            app.RegisterCLRFieldSetter(field, set_magicrankawardzone_4);
            field = type.GetField("wishwellneedlv", flag);
            app.RegisterCLRFieldGetter(field, get_wishwellneedlv_5);
            app.RegisterCLRFieldSetter(field, set_wishwellneedlv_5);
            field = type.GetField("wishwellbannerpoplevel", flag);
            app.RegisterCLRFieldGetter(field, get_wishwellbannerpoplevel_6);
            app.RegisterCLRFieldSetter(field, set_wishwellbannerpoplevel_6);
            field = type.GetField("petasawakereslvlgettip", flag);
            app.RegisterCLRFieldGetter(field, get_petasawakereslvlgettip_7);
            app.RegisterCLRFieldSetter(field, set_petasawakereslvlgettip_7);
            field = type.GetField("islockvip", flag);
            app.RegisterCLRFieldGetter(field, get_islockvip_8);
            app.RegisterCLRFieldSetter(field, set_islockvip_8);
            field = type.GetField("ancientguaranteed", flag);
            app.RegisterCLRFieldGetter(field, get_ancientguaranteed_9);
            app.RegisterCLRFieldSetter(field, set_ancientguaranteed_9);
            field = type.GetField("blindboxreardweight", flag);
            app.RegisterCLRFieldGetter(field, get_blindboxreardweight_10);
            app.RegisterCLRFieldSetter(field, set_blindboxreardweight_10);
            field = type.GetField("broadcastduration", flag);
            app.RegisterCLRFieldGetter(field, get_broadcastduration_11);
            app.RegisterCLRFieldSetter(field, set_broadcastduration_11);
            field = type.GetField("broadcastmin", flag);
            app.RegisterCLRFieldGetter(field, get_broadcastmin_12);
            app.RegisterCLRFieldSetter(field, set_broadcastmin_12);
            field = type.GetField("broadcastmax", flag);
            app.RegisterCLRFieldGetter(field, get_broadcastmax_13);
            app.RegisterCLRFieldSetter(field, set_broadcastmax_13);
            field = type.GetField("vipexpdailybuylimit", flag);
            app.RegisterCLRFieldGetter(field, get_vipexpdailybuylimit_14);
            app.RegisterCLRFieldSetter(field, set_vipexpdailybuylimit_14);
            field = type.GetField("buyvipexpgetitem", flag);
            app.RegisterCLRFieldGetter(field, get_buyvipexpgetitem_15);
            app.RegisterCLRFieldSetter(field, set_buyvipexpgetitem_15);
            field = type.GetField("buyvipexpcost", flag);
            app.RegisterCLRFieldGetter(field, get_buyvipexpcost_16);
            app.RegisterCLRFieldSetter(field, set_buyvipexpcost_16);
            field = type.GetField("contestarenaeventshowreward", flag);
            app.RegisterCLRFieldGetter(field, get_contestarenaeventshowreward_17);
            app.RegisterCLRFieldSetter(field, set_contestarenaeventshowreward_17);
            field = type.GetField("coupteamminlv", flag);
            app.RegisterCLRFieldGetter(field, get_coupteamminlv_18);
            app.RegisterCLRFieldSetter(field, set_coupteamminlv_18);
            field = type.GetField("coupteampetlvdif", flag);
            app.RegisterCLRFieldGetter(field, get_coupteampetlvdif_19);
            app.RegisterCLRFieldSetter(field, set_coupteampetlvdif_19);
            field = type.GetField("price_dianquan", flag);
            app.RegisterCLRFieldGetter(field, get_price_dianquan_20);
            app.RegisterCLRFieldSetter(field, set_price_dianquan_20);
            field = type.GetField("price_diamond", flag);
            app.RegisterCLRFieldGetter(field, get_price_diamond_21);
            app.RegisterCLRFieldSetter(field, set_price_diamond_21);
            field = type.GetField("patrolfailrewardrate", flag);
            app.RegisterCLRFieldGetter(field, get_patrolfailrewardrate_22);
            app.RegisterCLRFieldSetter(field, set_patrolfailrewardrate_22);
            field = type.GetField("islockpayment", flag);
            app.RegisterCLRFieldGetter(field, get_islockpayment_23);
            app.RegisterCLRFieldSetter(field, set_islockpayment_23);
            field = type.GetField("richmanrandomdicecost", flag);
            app.RegisterCLRFieldGetter(field, get_richmanrandomdicecost_24);
            app.RegisterCLRFieldSetter(field, set_richmanrandomdicecost_24);
            field = type.GetField("richmanoptionaldicecost", flag);
            app.RegisterCLRFieldGetter(field, get_richmanoptionaldicecost_25);
            app.RegisterCLRFieldSetter(field, set_richmanoptionaldicecost_25);
            field = type.GetField("maxmailboxcapacity", flag);
            app.RegisterCLRFieldGetter(field, get_maxmailboxcapacity_26);
            app.RegisterCLRFieldSetter(field, set_maxmailboxcapacity_26);
            field = type.GetField("mainlineonhookrefreash", flag);
            app.RegisterCLRFieldGetter(field, get_mainlineonhookrefreash_27);
            app.RegisterCLRFieldSetter(field, set_mainlineonhookrefreash_27);
            field = type.GetField("mailtipnum", flag);
            app.RegisterCLRFieldGetter(field, get_mailtipnum_28);
            app.RegisterCLRFieldSetter(field, set_mailtipnum_28);
            field = type.GetField("waitminebattletime", flag);
            app.RegisterCLRFieldGetter(field, get_waitminebattletime_29);
            app.RegisterCLRFieldSetter(field, set_waitminebattletime_29);
            field = type.GetField("chooseminerewardtime", flag);
            app.RegisterCLRFieldGetter(field, get_chooseminerewardtime_30);
            app.RegisterCLRFieldSetter(field, set_chooseminerewardtime_30);
            field = type.GetField("mistunlockpvplevel", flag);
            app.RegisterCLRFieldGetter(field, get_mistunlockpvplevel_31);
            app.RegisterCLRFieldSetter(field, set_mistunlockpvplevel_31);
            field = type.GetField("mistentryticketprice", flag);
            app.RegisterCLRFieldGetter(field, get_mistentryticketprice_32);
            app.RegisterCLRFieldSetter(field, set_mistentryticketprice_32);
            field = type.GetField("mistorb", flag);
            app.RegisterCLRFieldGetter(field, get_mistorb_33);
            app.RegisterCLRFieldSetter(field, set_mistorb_33);
            field = type.GetField("renameexpend", flag);
            app.RegisterCLRFieldGetter(field, get_renameexpend_34);
            app.RegisterCLRFieldSetter(field, set_renameexpend_34);
            field = type.GetField("trainhelpcount", flag);
            app.RegisterCLRFieldGetter(field, get_trainhelpcount_35);
            app.RegisterCLRFieldSetter(field, set_trainhelpcount_35);
            field = type.GetField("petadvanceproperies", flag);
            app.RegisterCLRFieldGetter(field, get_petadvanceproperies_36);
            app.RegisterCLRFieldSetter(field, set_petadvanceproperies_36);
            field = type.GetField("petmissionshowcurrecybar", flag);
            app.RegisterCLRFieldGetter(field, get_petmissionshowcurrecybar_37);
            app.RegisterCLRFieldSetter(field, set_petmissionshowcurrecybar_37);
            field = type.GetField("petmissionmaxnumber", flag);
            app.RegisterCLRFieldGetter(field, get_petmissionmaxnumber_38);
            app.RegisterCLRFieldSetter(field, set_petmissionmaxnumber_38);
            field = type.GetField("petmissionaddconsume", flag);
            app.RegisterCLRFieldGetter(field, get_petmissionaddconsume_39);
            app.RegisterCLRFieldSetter(field, set_petmissionaddconsume_39);
            field = type.GetField("petbreakresid", flag);
            app.RegisterCLRFieldGetter(field, get_petbreakresid_40);
            app.RegisterCLRFieldSetter(field, set_petbreakresid_40);
            field = type.GetField("battlecooldown", flag);
            app.RegisterCLRFieldGetter(field, get_battlecooldown_41);
            app.RegisterCLRFieldSetter(field, set_battlecooldown_41);
            field = type.GetField("petgemonekeymaxnum", flag);
            app.RegisterCLRFieldGetter(field, get_petgemonekeymaxnum_42);
            app.RegisterCLRFieldSetter(field, set_petgemonekeymaxnum_42);
            field = type.GetField("voidstoneunlocklvl", flag);
            app.RegisterCLRFieldGetter(field, get_voidstoneunlocklvl_43);
            app.RegisterCLRFieldSetter(field, set_voidstoneunlocklvl_43);
            field = type.GetField("inscriptionopenlv", flag);
            app.RegisterCLRFieldGetter(field, get_inscriptionopenlv_44);
            app.RegisterCLRFieldSetter(field, set_inscriptionopenlv_44);
            field = type.GetField("maxpetadvancenum", flag);
            app.RegisterCLRFieldGetter(field, get_maxpetadvancenum_45);
            app.RegisterCLRFieldSetter(field, set_maxpetadvancenum_45);
            field = type.GetField("petevolutionproperies", flag);
            app.RegisterCLRFieldGetter(field, get_petevolutionproperies_46);
            app.RegisterCLRFieldSetter(field, set_petevolutionproperies_46);
            field = type.GetField("maxonekeycomposepetcount", flag);
            app.RegisterCLRFieldGetter(field, get_maxonekeycomposepetcount_47);
            app.RegisterCLRFieldSetter(field, set_maxonekeycomposepetcount_47);
            field = type.GetField("showoderpropertys", flag);
            app.RegisterCLRFieldGetter(field, get_showoderpropertys_48);
            app.RegisterCLRFieldSetter(field, set_showoderpropertys_48);
            field = type.GetField("petrunebaginit", flag);
            app.RegisterCLRFieldGetter(field, get_petrunebaginit_49);
            app.RegisterCLRFieldSetter(field, set_petrunebaginit_49);
            field = type.GetField("buyteamcost", flag);
            app.RegisterCLRFieldGetter(field, get_buyteamcost_50);
            app.RegisterCLRFieldSetter(field, set_buyteamcost_50);
            field = type.GetField("runeallproperies", flag);
            app.RegisterCLRFieldGetter(field, get_runeallproperies_51);
            app.RegisterCLRFieldSetter(field, set_runeallproperies_51);
            field = type.GetField("newbeechoicepetcolor", flag);
            app.RegisterCLRFieldGetter(field, get_newbeechoicepetcolor_52);
            app.RegisterCLRFieldSetter(field, set_newbeechoicepetcolor_52);
            field = type.GetField("newbeechoicepet", flag);
            app.RegisterCLRFieldGetter(field, get_newbeechoicepet_53);
            app.RegisterCLRFieldSetter(field, set_newbeechoicepet_53);
            field = type.GetField("magicbuff", flag);
            app.RegisterCLRFieldGetter(field, get_magicbuff_54);
            app.RegisterCLRFieldSetter(field, set_magicbuff_54);
            field = type.GetField("bravechallengereset", flag);
            app.RegisterCLRFieldGetter(field, get_bravechallengereset_55);
            app.RegisterCLRFieldSetter(field, set_bravechallengereset_55);
            field = type.GetField("patrolsweepconsume", flag);
            app.RegisterCLRFieldGetter(field, get_patrolsweepconsume_56);
            app.RegisterCLRFieldSetter(field, set_patrolsweepconsume_56);
            field = type.GetField("featidlist", flag);
            app.RegisterCLRFieldGetter(field, get_featidlist_57);
            app.RegisterCLRFieldSetter(field, set_featidlist_57);
            field = type.GetField("patrol_sweep", flag);
            app.RegisterCLRFieldGetter(field, get_patrol_sweep_58);
            app.RegisterCLRFieldSetter(field, set_patrol_sweep_58);
            field = type.GetField("trainfree", flag);
            app.RegisterCLRFieldGetter(field, get_trainfree_59);
            app.RegisterCLRFieldSetter(field, set_trainfree_59);
            field = type.GetField("bondlevel", flag);
            app.RegisterCLRFieldGetter(field, get_bondlevel_60);
            app.RegisterCLRFieldSetter(field, set_bondlevel_60);
            field = type.GetField("fightbarrage", flag);
            app.RegisterCLRFieldGetter(field, get_fightbarrage_61);
            app.RegisterCLRFieldSetter(field, set_fightbarrage_61);
            field = type.GetField("mainshowhooktime", flag);
            app.RegisterCLRFieldGetter(field, get_mainshowhooktime_62);
            app.RegisterCLRFieldSetter(field, set_mainshowhooktime_62);
            field = type.GetField("mainlineshowhooktime", flag);
            app.RegisterCLRFieldGetter(field, get_mainlineshowhooktime_63);
            app.RegisterCLRFieldSetter(field, set_mainlineshowhooktime_63);
            field = type.GetField("mainlineshoweffects", flag);
            app.RegisterCLRFieldGetter(field, get_mainlineshoweffects_64);
            app.RegisterCLRFieldSetter(field, set_mainlineshoweffects_64);
            field = type.GetField("fightdragthreshold", flag);
            app.RegisterCLRFieldGetter(field, get_fightdragthreshold_65);
            app.RegisterCLRFieldSetter(field, set_fightdragthreshold_65);
            field = type.GetField("fightskilldragthreshold", flag);
            app.RegisterCLRFieldGetter(field, get_fightskilldragthreshold_66);
            app.RegisterCLRFieldSetter(field, set_fightskilldragthreshold_66);
            field = type.GetField("arenaskipviplv", flag);
            app.RegisterCLRFieldGetter(field, get_arenaskipviplv_67);
            app.RegisterCLRFieldSetter(field, set_arenaskipviplv_67);
            field = type.GetField("arenaskiptime", flag);
            app.RegisterCLRFieldGetter(field, get_arenaskiptime_68);
            app.RegisterCLRFieldSetter(field, set_arenaskiptime_68);
            field = type.GetField("fightspeeduprate", flag);
            app.RegisterCLRFieldGetter(field, get_fightspeeduprate_69);
            app.RegisterCLRFieldSetter(field, set_fightspeeduprate_69);
            field = type.GetField("petgembaginit", flag);
            app.RegisterCLRFieldGetter(field, get_petgembaginit_70);
            app.RegisterCLRFieldSetter(field, set_petgembaginit_70);
            field = type.GetField("rebornpet", flag);
            app.RegisterCLRFieldGetter(field, get_rebornpet_71);
            app.RegisterCLRFieldSetter(field, set_rebornpet_71);
            field = type.GetField("afterrarityresetrarity", flag);
            app.RegisterCLRFieldGetter(field, get_afterrarityresetrarity_72);
            app.RegisterCLRFieldSetter(field, set_afterrarityresetrarity_72);
            field = type.GetField("rarityresetminrarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarityresetminrarity_73);
            app.RegisterCLRFieldSetter(field, set_rarityresetminrarity_73);
            field = type.GetField("rebornpetlv", flag);
            app.RegisterCLRFieldGetter(field, get_rebornpetlv_74);
            app.RegisterCLRFieldSetter(field, set_rebornpetlv_74);
            field = type.GetField("uiinstancecachelimitfight", flag);
            app.RegisterCLRFieldGetter(field, get_uiinstancecachelimitfight_75);
            app.RegisterCLRFieldSetter(field, set_uiinstancecachelimitfight_75);
            field = type.GetField("uiinstancecachelimitdefault", flag);
            app.RegisterCLRFieldGetter(field, get_uiinstancecachelimitdefault_76);
            app.RegisterCLRFieldSetter(field, set_uiinstancecachelimitdefault_76);
            field = type.GetField("cumupaymaxstep", flag);
            app.RegisterCLRFieldGetter(field, get_cumupaymaxstep_77);
            app.RegisterCLRFieldSetter(field, set_cumupaymaxstep_77);
            field = type.GetField("fightwaittimeout", flag);
            app.RegisterCLRFieldGetter(field, get_fightwaittimeout_78);
            app.RegisterCLRFieldSetter(field, set_fightwaittimeout_78);
            field = type.GetField("showfirstpaywhenmainlinestageclear", flag);
            app.RegisterCLRFieldGetter(field, get_showfirstpaywhenmainlinestageclear_79);
            app.RegisterCLRFieldSetter(field, set_showfirstpaywhenmainlinestageclear_79);
            field = type.GetField("mistghosticon", flag);
            app.RegisterCLRFieldGetter(field, get_mistghosticon_80);
            app.RegisterCLRFieldSetter(field, set_mistghosticon_80);
            field = type.GetField("mistpkchangeinterval", flag);
            app.RegisterCLRFieldGetter(field, get_mistpkchangeinterval_81);
            app.RegisterCLRFieldSetter(field, set_mistpkchangeinterval_81);
            field = type.GetField("offerreward_daylimit", flag);
            app.RegisterCLRFieldGetter(field, get_offerreward_daylimit_82);
            app.RegisterCLRFieldSetter(field, set_offerreward_daylimit_82);
            field = type.GetField("petmissionfinishconsume", flag);
            app.RegisterCLRFieldGetter(field, get_petmissionfinishconsume_83);
            app.RegisterCLRFieldSetter(field, set_petmissionfinishconsume_83);
            field = type.GetField("petadvancerarity", flag);
            app.RegisterCLRFieldGetter(field, get_petadvancerarity_84);
            app.RegisterCLRFieldSetter(field, set_petadvancerarity_84);
            field = type.GetField("showbriefpropertys", flag);
            app.RegisterCLRFieldGetter(field, get_showbriefpropertys_85);
            app.RegisterCLRFieldSetter(field, set_showbriefpropertys_85);
            field = type.GetField("petminlvlshowonekeylvlup", flag);
            app.RegisterCLRFieldGetter(field, get_petminlvlshowonekeylvlup_86);
            app.RegisterCLRFieldSetter(field, set_petminlvlshowonekeylvlup_86);
            field = type.GetField("lockmultilingual", flag);
            app.RegisterCLRFieldGetter(field, get_lockmultilingual_87);
            app.RegisterCLRFieldSetter(field, set_lockmultilingual_87);
            field = type.GetField("resopeningtreasure", flag);
            app.RegisterCLRFieldGetter(field, get_resopeningtreasure_88);
            app.RegisterCLRFieldSetter(field, set_resopeningtreasure_88);
            field = type.GetField("fightshowparameter", flag);
            app.RegisterCLRFieldGetter(field, get_fightshowparameter_89);
            app.RegisterCLRFieldSetter(field, set_fightshowparameter_89);
            field = type.GetField("onekeyadvancemaxrarity", flag);
            app.RegisterCLRFieldGetter(field, get_onekeyadvancemaxrarity_90);
            app.RegisterCLRFieldSetter(field, set_onekeyadvancemaxrarity_90);
            field = type.GetField("showinsufficientplayerlvl", flag);
            app.RegisterCLRFieldGetter(field, get_showinsufficientplayerlvl_91);
            app.RegisterCLRFieldSetter(field, set_showinsufficientplayerlvl_91);
            field = type.GetField("bestpetcoretype", flag);
            app.RegisterCLRFieldGetter(field, get_bestpetcoretype_92);
            app.RegisterCLRFieldSetter(field, set_bestpetcoretype_92);
            field = type.GetField("activityshoweffectminquality", flag);
            app.RegisterCLRFieldGetter(field, get_activityshoweffectminquality_93);
            app.RegisterCLRFieldSetter(field, set_activityshoweffectminquality_93);
            field = type.GetField("pettransferconsume", flag);
            app.RegisterCLRFieldGetter(field, get_pettransferconsume_94);
            app.RegisterCLRFieldSetter(field, set_pettransferconsume_94);
            field = type.GetField("usechatsdk", flag);
            app.RegisterCLRFieldGetter(field, get_usechatsdk_95);
            app.RegisterCLRFieldSetter(field, set_usechatsdk_95);
            field = type.GetField("bravechallengerebornprice", flag);
            app.RegisterCLRFieldGetter(field, get_bravechallengerebornprice_96);
            app.RegisterCLRFieldSetter(field, set_bravechallengerebornprice_96);
            field = type.GetField("featspricerechargeproductid", flag);
            app.RegisterCLRFieldGetter(field, get_featspricerechargeproductid_97);
            app.RegisterCLRFieldSetter(field, set_featspricerechargeproductid_97);
            field = type.GetField("unlockautofight", flag);
            app.RegisterCLRFieldGetter(field, get_unlockautofight_98);
            app.RegisterCLRFieldSetter(field, set_unlockautofight_98);
            field = type.GetField("newbeefightmakeid", flag);
            app.RegisterCLRFieldGetter(field, get_newbeefightmakeid_99);
            app.RegisterCLRFieldSetter(field, set_newbeefightmakeid_99);
            field = type.GetField("fightbasespeed", flag);
            app.RegisterCLRFieldGetter(field, get_fightbasespeed_100);
            app.RegisterCLRFieldSetter(field, set_fightbasespeed_100);
            field = type.GetField("battlespeedupunlocknode", flag);
            app.RegisterCLRFieldGetter(field, get_battlespeedupunlocknode_101);
            app.RegisterCLRFieldSetter(field, set_battlespeedupunlocknode_101);
            field = type.GetField("virtualfightnewbeeid", flag);
            app.RegisterCLRFieldGetter(field, get_virtualfightnewbeeid_102);
            app.RegisterCLRFieldSetter(field, set_virtualfightnewbeeid_102);
            field = type.GetField("loginpoplevellimit", flag);
            app.RegisterCLRFieldGetter(field, get_loginpoplevellimit_103);
            app.RegisterCLRFieldSetter(field, set_loginpoplevellimit_103);
            field = type.GetField("openmainlinenextbattle", flag);
            app.RegisterCLRFieldGetter(field, get_openmainlinenextbattle_104);
            app.RegisterCLRFieldSetter(field, set_openmainlinenextbattle_104);
            field = type.GetField("mistlightrange", flag);
            app.RegisterCLRFieldGetter(field, get_mistlightrange_105);
            app.RegisterCLRFieldSetter(field, set_mistlightrange_105);
            field = type.GetField("offerreward_eachpage", flag);
            app.RegisterCLRFieldGetter(field, get_offerreward_eachpage_106);
            app.RegisterCLRFieldSetter(field, set_offerreward_eachpage_106);
            field = type.GetField("patrol_join", flag);
            app.RegisterCLRFieldGetter(field, get_patrol_join_107);
            app.RegisterCLRFieldSetter(field, set_patrol_join_107);
            field = type.GetField("treasuregreedconfig", flag);
            app.RegisterCLRFieldGetter(field, get_treasuregreedconfig_108);
            app.RegisterCLRFieldSetter(field, set_treasuregreedconfig_108);
            field = type.GetField("evolveneedrarity", flag);
            app.RegisterCLRFieldGetter(field, get_evolveneedrarity_109);
            app.RegisterCLRFieldSetter(field, set_evolveneedrarity_109);
            field = type.GetField("runeexpaddproportion", flag);
            app.RegisterCLRFieldGetter(field, get_runeexpaddproportion_110);
            app.RegisterCLRFieldSetter(field, set_runeexpaddproportion_110);
            field = type.GetField("runeexpexchangerate", flag);
            app.RegisterCLRFieldGetter(field, get_runeexpexchangerate_111);
            app.RegisterCLRFieldSetter(field, set_runeexpexchangerate_111);
            field = type.GetField("stone_levelname", flag);
            app.RegisterCLRFieldGetter(field, get_stone_levelname_112);
            app.RegisterCLRFieldSetter(field, set_stone_levelname_112);
            field = type.GetField("buymiststaminaconsume", flag);
            app.RegisterCLRFieldGetter(field, get_buymiststaminaconsume_113);
            app.RegisterCLRFieldSetter(field, set_buymiststaminaconsume_113);
            field = type.GetField("buymiststaminanum", flag);
            app.RegisterCLRFieldGetter(field, get_buymiststaminanum_114);
            app.RegisterCLRFieldSetter(field, set_buymiststaminanum_114);
            field = type.GetField("growthfundprice", flag);
            app.RegisterCLRFieldGetter(field, get_growthfundprice_115);
            app.RegisterCLRFieldSetter(field, set_growthfundprice_115);
            field = type.GetField("buymiststaminamaxtimes", flag);
            app.RegisterCLRFieldGetter(field, get_buymiststaminamaxtimes_116);
            app.RegisterCLRFieldSetter(field, set_buymiststaminamaxtimes_116);
            field = type.GetField("miststaminamaxnum", flag);
            app.RegisterCLRFieldGetter(field, get_miststaminamaxnum_117);
            app.RegisterCLRFieldSetter(field, set_miststaminamaxnum_117);
            field = type.GetField("mistclosedareacarryid", flag);
            app.RegisterCLRFieldGetter(field, get_mistclosedareacarryid_118);
            app.RegisterCLRFieldSetter(field, set_mistclosedareacarryid_118);
            field = type.GetField("mistmazeseasonmission", flag);
            app.RegisterCLRFieldGetter(field, get_mistmazeseasonmission_119);
            app.RegisterCLRFieldSetter(field, set_mistmazeseasonmission_119);


        }



        static object get_resettime_0(ref object o)
        {
            return ((Excel.GameConfig)o).resettime;
        }
        static void set_resettime_0(ref object o, object v)
        {
            ((Excel.GameConfig)o).resettime = (System.Int32)v;
        }
        static object get_fightplaybackversion_1(ref object o)
        {
            return ((Excel.GameConfig)o).fightplaybackversion;
        }
        static void set_fightplaybackversion_1(ref object o, object v)
        {
            ((Excel.GameConfig)o).fightplaybackversion = (System.String)v;
        }
        static object get_magicbosstime_2(ref object o)
        {
            return ((Excel.GameConfig)o).magicbosstime;
        }
        static void set_magicbosstime_2(ref object o, object v)
        {
            ((Excel.GameConfig)o).magicbosstime = (System.Int32)v;
        }
        static object get_magictime_3(ref object o)
        {
            return ((Excel.GameConfig)o).magictime;
        }
        static void set_magictime_3(ref object o, object v)
        {
            ((Excel.GameConfig)o).magictime = (System.Int32)v;
        }
        static object get_magicrankawardzone_4(ref object o)
        {
            return ((Excel.GameConfig)o).magicrankawardzone;
        }
        static void set_magicrankawardzone_4(ref object o, object v)
        {
            ((Excel.GameConfig)o).magicrankawardzone = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_wishwellneedlv_5(ref object o)
        {
            return ((Excel.GameConfig)o).wishwellneedlv;
        }
        static void set_wishwellneedlv_5(ref object o, object v)
        {
            ((Excel.GameConfig)o).wishwellneedlv = (System.Int32)v;
        }
        static object get_wishwellbannerpoplevel_6(ref object o)
        {
            return ((Excel.GameConfig)o).wishwellbannerpoplevel;
        }
        static void set_wishwellbannerpoplevel_6(ref object o, object v)
        {
            ((Excel.GameConfig)o).wishwellbannerpoplevel = (System.Int32)v;
        }
        static object get_petasawakereslvlgettip_7(ref object o)
        {
            return ((Excel.GameConfig)o).petasawakereslvlgettip;
        }
        static void set_petasawakereslvlgettip_7(ref object o, object v)
        {
            ((Excel.GameConfig)o).petasawakereslvlgettip = (System.Int32)v;
        }
        static object get_islockvip_8(ref object o)
        {
            return ((Excel.GameConfig)o).islockvip;
        }
        static void set_islockvip_8(ref object o, object v)
        {
            ((Excel.GameConfig)o).islockvip = (System.Boolean)v;
        }
        static object get_ancientguaranteed_9(ref object o)
        {
            return ((Excel.GameConfig)o).ancientguaranteed;
        }
        static void set_ancientguaranteed_9(ref object o, object v)
        {
            ((Excel.GameConfig)o).ancientguaranteed = (System.Boolean)v;
        }
        static object get_blindboxreardweight_10(ref object o)
        {
            return ((Excel.GameConfig)o).blindboxreardweight;
        }
        static void set_blindboxreardweight_10(ref object o, object v)
        {
            ((Excel.GameConfig)o).blindboxreardweight = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_broadcastduration_11(ref object o)
        {
            return ((Excel.GameConfig)o).broadcastduration;
        }
        static void set_broadcastduration_11(ref object o, object v)
        {
            ((Excel.GameConfig)o).broadcastduration = (System.Single)v;
        }
        static object get_broadcastmin_12(ref object o)
        {
            return ((Excel.GameConfig)o).broadcastmin;
        }
        static void set_broadcastmin_12(ref object o, object v)
        {
            ((Excel.GameConfig)o).broadcastmin = (System.Int32)v;
        }
        static object get_broadcastmax_13(ref object o)
        {
            return ((Excel.GameConfig)o).broadcastmax;
        }
        static void set_broadcastmax_13(ref object o, object v)
        {
            ((Excel.GameConfig)o).broadcastmax = (System.Int32)v;
        }
        static object get_vipexpdailybuylimit_14(ref object o)
        {
            return ((Excel.GameConfig)o).vipexpdailybuylimit;
        }
        static void set_vipexpdailybuylimit_14(ref object o, object v)
        {
            ((Excel.GameConfig)o).vipexpdailybuylimit = (System.Int32)v;
        }
        static object get_buyvipexpgetitem_15(ref object o)
        {
            return ((Excel.GameConfig)o).buyvipexpgetitem;
        }
        static void set_buyvipexpgetitem_15(ref object o, object v)
        {
            ((Excel.GameConfig)o).buyvipexpgetitem = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_buyvipexpcost_16(ref object o)
        {
            return ((Excel.GameConfig)o).buyvipexpcost;
        }
        static void set_buyvipexpcost_16(ref object o, object v)
        {
            ((Excel.GameConfig)o).buyvipexpcost = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_contestarenaeventshowreward_17(ref object o)
        {
            return ((Excel.GameConfig)o).contestarenaeventshowreward;
        }
        static void set_contestarenaeventshowreward_17(ref object o, object v)
        {
            ((Excel.GameConfig)o).contestarenaeventshowreward = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_coupteamminlv_18(ref object o)
        {
            return ((Excel.GameConfig)o).coupteamminlv;
        }
        static void set_coupteamminlv_18(ref object o, object v)
        {
            ((Excel.GameConfig)o).coupteamminlv = (System.Int32)v;
        }
        static object get_coupteampetlvdif_19(ref object o)
        {
            return ((Excel.GameConfig)o).coupteampetlvdif;
        }
        static void set_coupteampetlvdif_19(ref object o, object v)
        {
            ((Excel.GameConfig)o).coupteampetlvdif = (System.Int32)v;
        }
        static object get_price_dianquan_20(ref object o)
        {
            return ((Excel.GameConfig)o).price_dianquan;
        }
        static void set_price_dianquan_20(ref object o, object v)
        {
            ((Excel.GameConfig)o).price_dianquan = (System.Int32)v;
        }
        static object get_price_diamond_21(ref object o)
        {
            return ((Excel.GameConfig)o).price_diamond;
        }
        static void set_price_diamond_21(ref object o, object v)
        {
            ((Excel.GameConfig)o).price_diamond = (System.Int32)v;
        }
        static object get_patrolfailrewardrate_22(ref object o)
        {
            return ((Excel.GameConfig)o).patrolfailrewardrate;
        }
        static void set_patrolfailrewardrate_22(ref object o, object v)
        {
            ((Excel.GameConfig)o).patrolfailrewardrate = (System.Int32)v;
        }
        static object get_islockpayment_23(ref object o)
        {
            return ((Excel.GameConfig)o).islockpayment;
        }
        static void set_islockpayment_23(ref object o, object v)
        {
            ((Excel.GameConfig)o).islockpayment = (System.Boolean)v;
        }
        static object get_richmanrandomdicecost_24(ref object o)
        {
            return ((Excel.GameConfig)o).richmanrandomdicecost;
        }
        static void set_richmanrandomdicecost_24(ref object o, object v)
        {
            ((Excel.GameConfig)o).richmanrandomdicecost = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_richmanoptionaldicecost_25(ref object o)
        {
            return ((Excel.GameConfig)o).richmanoptionaldicecost;
        }
        static void set_richmanoptionaldicecost_25(ref object o, object v)
        {
            ((Excel.GameConfig)o).richmanoptionaldicecost = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_maxmailboxcapacity_26(ref object o)
        {
            return ((Excel.GameConfig)o).maxmailboxcapacity;
        }
        static void set_maxmailboxcapacity_26(ref object o, object v)
        {
            ((Excel.GameConfig)o).maxmailboxcapacity = (System.Int32)v;
        }
        static object get_mainlineonhookrefreash_27(ref object o)
        {
            return ((Excel.GameConfig)o).mainlineonhookrefreash;
        }
        static void set_mainlineonhookrefreash_27(ref object o, object v)
        {
            ((Excel.GameConfig)o).mainlineonhookrefreash = (System.Int32)v;
        }
        static object get_mailtipnum_28(ref object o)
        {
            return ((Excel.GameConfig)o).mailtipnum;
        }
        static void set_mailtipnum_28(ref object o, object v)
        {
            ((Excel.GameConfig)o).mailtipnum = (System.Int32)v;
        }
        static object get_waitminebattletime_29(ref object o)
        {
            return ((Excel.GameConfig)o).waitminebattletime;
        }
        static void set_waitminebattletime_29(ref object o, object v)
        {
            ((Excel.GameConfig)o).waitminebattletime = (System.Int32)v;
        }
        static object get_chooseminerewardtime_30(ref object o)
        {
            return ((Excel.GameConfig)o).chooseminerewardtime;
        }
        static void set_chooseminerewardtime_30(ref object o, object v)
        {
            ((Excel.GameConfig)o).chooseminerewardtime = (System.Int32)v;
        }
        static object get_mistunlockpvplevel_31(ref object o)
        {
            return ((Excel.GameConfig)o).mistunlockpvplevel;
        }
        static void set_mistunlockpvplevel_31(ref object o, object v)
        {
            ((Excel.GameConfig)o).mistunlockpvplevel = (System.Int32)v;
        }
        static object get_mistentryticketprice_32(ref object o)
        {
            return ((Excel.GameConfig)o).mistentryticketprice;
        }
        static void set_mistentryticketprice_32(ref object o, object v)
        {
            ((Excel.GameConfig)o).mistentryticketprice = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_mistorb_33(ref object o)
        {
            return ((Excel.GameConfig)o).mistorb;
        }
        static void set_mistorb_33(ref object o, object v)
        {
            ((Excel.GameConfig)o).mistorb = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_renameexpend_34(ref object o)
        {
            return ((Excel.GameConfig)o).renameexpend;
        }
        static void set_renameexpend_34(ref object o, object v)
        {
            ((Excel.GameConfig)o).renameexpend = (System.Int32)v;
        }
        static object get_trainhelpcount_35(ref object o)
        {
            return ((Excel.GameConfig)o).trainhelpcount;
        }
        static void set_trainhelpcount_35(ref object o, object v)
        {
            ((Excel.GameConfig)o).trainhelpcount = (System.Int32)v;
        }
        static object get_petadvanceproperies_36(ref object o)
        {
            return ((Excel.GameConfig)o).petadvanceproperies;
        }
        static void set_petadvanceproperies_36(ref object o, object v)
        {
            ((Excel.GameConfig)o).petadvanceproperies = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_petmissionshowcurrecybar_37(ref object o)
        {
            return ((Excel.GameConfig)o).petmissionshowcurrecybar;
        }
        static void set_petmissionshowcurrecybar_37(ref object o, object v)
        {
            ((Excel.GameConfig)o).petmissionshowcurrecybar = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_petmissionmaxnumber_38(ref object o)
        {
            return ((Excel.GameConfig)o).petmissionmaxnumber;
        }
        static void set_petmissionmaxnumber_38(ref object o, object v)
        {
            ((Excel.GameConfig)o).petmissionmaxnumber = (System.Int32)v;
        }
        static object get_petmissionaddconsume_39(ref object o)
        {
            return ((Excel.GameConfig)o).petmissionaddconsume;
        }
        static void set_petmissionaddconsume_39(ref object o, object v)
        {
            ((Excel.GameConfig)o).petmissionaddconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_petbreakresid_40(ref object o)
        {
            return ((Excel.GameConfig)o).petbreakresid;
        }
        static void set_petbreakresid_40(ref object o, object v)
        {
            ((Excel.GameConfig)o).petbreakresid = (System.Int32)v;
        }
        static object get_battlecooldown_41(ref object o)
        {
            return ((Excel.GameConfig)o).battlecooldown;
        }
        static void set_battlecooldown_41(ref object o, object v)
        {
            ((Excel.GameConfig)o).battlecooldown = (System.Int32)v;
        }
        static object get_petgemonekeymaxnum_42(ref object o)
        {
            return ((Excel.GameConfig)o).petgemonekeymaxnum;
        }
        static void set_petgemonekeymaxnum_42(ref object o, object v)
        {
            ((Excel.GameConfig)o).petgemonekeymaxnum = (System.Int32)v;
        }
        static object get_voidstoneunlocklvl_43(ref object o)
        {
            return ((Excel.GameConfig)o).voidstoneunlocklvl;
        }
        static void set_voidstoneunlocklvl_43(ref object o, object v)
        {
            ((Excel.GameConfig)o).voidstoneunlocklvl = (System.Int32)v;
        }
        static object get_inscriptionopenlv_44(ref object o)
        {
            return ((Excel.GameConfig)o).inscriptionopenlv;
        }
        static void set_inscriptionopenlv_44(ref object o, object v)
        {
            ((Excel.GameConfig)o).inscriptionopenlv = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_maxpetadvancenum_45(ref object o)
        {
            return ((Excel.GameConfig)o).maxpetadvancenum;
        }
        static void set_maxpetadvancenum_45(ref object o, object v)
        {
            ((Excel.GameConfig)o).maxpetadvancenum = (System.Int32)v;
        }
        static object get_petevolutionproperies_46(ref object o)
        {
            return ((Excel.GameConfig)o).petevolutionproperies;
        }
        static void set_petevolutionproperies_46(ref object o, object v)
        {
            ((Excel.GameConfig)o).petevolutionproperies = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_maxonekeycomposepetcount_47(ref object o)
        {
            return ((Excel.GameConfig)o).maxonekeycomposepetcount;
        }
        static void set_maxonekeycomposepetcount_47(ref object o, object v)
        {
            ((Excel.GameConfig)o).maxonekeycomposepetcount = (System.Int32)v;
        }
        static object get_showoderpropertys_48(ref object o)
        {
            return ((Excel.GameConfig)o).showoderpropertys;
        }
        static void set_showoderpropertys_48(ref object o, object v)
        {
            ((Excel.GameConfig)o).showoderpropertys = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_petrunebaginit_49(ref object o)
        {
            return ((Excel.GameConfig)o).petrunebaginit;
        }
        static void set_petrunebaginit_49(ref object o, object v)
        {
            ((Excel.GameConfig)o).petrunebaginit = (System.Int32)v;
        }
        static object get_buyteamcost_50(ref object o)
        {
            return ((Excel.GameConfig)o).buyteamcost;
        }
        static void set_buyteamcost_50(ref object o, object v)
        {
            ((Excel.GameConfig)o).buyteamcost = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_runeallproperies_51(ref object o)
        {
            return ((Excel.GameConfig)o).runeallproperies;
        }
        static void set_runeallproperies_51(ref object o, object v)
        {
            ((Excel.GameConfig)o).runeallproperies = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_newbeechoicepetcolor_52(ref object o)
        {
            return ((Excel.GameConfig)o).newbeechoicepetcolor;
        }
        static void set_newbeechoicepetcolor_52(ref object o, object v)
        {
            ((Excel.GameConfig)o).newbeechoicepetcolor = (System.String)v;
        }
        static object get_newbeechoicepet_53(ref object o)
        {
            return ((Excel.GameConfig)o).newbeechoicepet;
        }
        static void set_newbeechoicepet_53(ref object o, object v)
        {
            ((Excel.GameConfig)o).newbeechoicepet = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_magicbuff_54(ref object o)
        {
            return ((Excel.GameConfig)o).magicbuff;
        }
        static void set_magicbuff_54(ref object o, object v)
        {
            ((Excel.GameConfig)o).magicbuff = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_bravechallengereset_55(ref object o)
        {
            return ((Excel.GameConfig)o).bravechallengereset;
        }
        static void set_bravechallengereset_55(ref object o, object v)
        {
            ((Excel.GameConfig)o).bravechallengereset = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_patrolsweepconsume_56(ref object o)
        {
            return ((Excel.GameConfig)o).patrolsweepconsume;
        }
        static void set_patrolsweepconsume_56(ref object o, object v)
        {
            ((Excel.GameConfig)o).patrolsweepconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_featidlist_57(ref object o)
        {
            return ((Excel.GameConfig)o).featidlist;
        }
        static void set_featidlist_57(ref object o, object v)
        {
            ((Excel.GameConfig)o).featidlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_patrol_sweep_58(ref object o)
        {
            return ((Excel.GameConfig)o).patrol_sweep;
        }
        static void set_patrol_sweep_58(ref object o, object v)
        {
            ((Excel.GameConfig)o).patrol_sweep = (System.Int32)v;
        }
        static object get_trainfree_59(ref object o)
        {
            return ((Excel.GameConfig)o).trainfree;
        }
        static void set_trainfree_59(ref object o, object v)
        {
            ((Excel.GameConfig)o).trainfree = (System.Int32)v;
        }
        static object get_bondlevel_60(ref object o)
        {
            return ((Excel.GameConfig)o).bondlevel;
        }
        static void set_bondlevel_60(ref object o, object v)
        {
            ((Excel.GameConfig)o).bondlevel = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_fightbarrage_61(ref object o)
        {
            return ((Excel.GameConfig)o).fightbarrage;
        }
        static void set_fightbarrage_61(ref object o, object v)
        {
            ((Excel.GameConfig)o).fightbarrage = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_mainshowhooktime_62(ref object o)
        {
            return ((Excel.GameConfig)o).mainshowhooktime;
        }
        static void set_mainshowhooktime_62(ref object o, object v)
        {
            ((Excel.GameConfig)o).mainshowhooktime = (System.Int32)v;
        }
        static object get_mainlineshowhooktime_63(ref object o)
        {
            return ((Excel.GameConfig)o).mainlineshowhooktime;
        }
        static void set_mainlineshowhooktime_63(ref object o, object v)
        {
            ((Excel.GameConfig)o).mainlineshowhooktime = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_mainlineshoweffects_64(ref object o)
        {
            return ((Excel.GameConfig)o).mainlineshoweffects;
        }
        static void set_mainlineshoweffects_64(ref object o, object v)
        {
            ((Excel.GameConfig)o).mainlineshoweffects = (System.Collections.Generic.List<System.String>)v;
        }
        static object get_fightdragthreshold_65(ref object o)
        {
            return ((Excel.GameConfig)o).fightdragthreshold;
        }
        static void set_fightdragthreshold_65(ref object o, object v)
        {
            ((Excel.GameConfig)o).fightdragthreshold = (System.Single)v;
        }
        static object get_fightskilldragthreshold_66(ref object o)
        {
            return ((Excel.GameConfig)o).fightskilldragthreshold;
        }
        static void set_fightskilldragthreshold_66(ref object o, object v)
        {
            ((Excel.GameConfig)o).fightskilldragthreshold = (System.Single)v;
        }
        static object get_arenaskipviplv_67(ref object o)
        {
            return ((Excel.GameConfig)o).arenaskipviplv;
        }
        static void set_arenaskipviplv_67(ref object o, object v)
        {
            ((Excel.GameConfig)o).arenaskipviplv = (System.Int32)v;
        }
        static object get_arenaskiptime_68(ref object o)
        {
            return ((Excel.GameConfig)o).arenaskiptime;
        }
        static void set_arenaskiptime_68(ref object o, object v)
        {
            ((Excel.GameConfig)o).arenaskiptime = (System.Int32)v;
        }
        static object get_fightspeeduprate_69(ref object o)
        {
            return ((Excel.GameConfig)o).fightspeeduprate;
        }
        static void set_fightspeeduprate_69(ref object o, object v)
        {
            ((Excel.GameConfig)o).fightspeeduprate = (System.Single)v;
        }
        static object get_petgembaginit_70(ref object o)
        {
            return ((Excel.GameConfig)o).petgembaginit;
        }
        static void set_petgembaginit_70(ref object o, object v)
        {
            ((Excel.GameConfig)o).petgembaginit = (System.Int32)v;
        }
        static object get_rebornpet_71(ref object o)
        {
            return ((Excel.GameConfig)o).rebornpet;
        }
        static void set_rebornpet_71(ref object o, object v)
        {
            ((Excel.GameConfig)o).rebornpet = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_afterrarityresetrarity_72(ref object o)
        {
            return ((Excel.GameConfig)o).afterrarityresetrarity;
        }
        static void set_afterrarityresetrarity_72(ref object o, object v)
        {
            ((Excel.GameConfig)o).afterrarityresetrarity = (System.Int32)v;
        }
        static object get_rarityresetminrarity_73(ref object o)
        {
            return ((Excel.GameConfig)o).rarityresetminrarity;
        }
        static void set_rarityresetminrarity_73(ref object o, object v)
        {
            ((Excel.GameConfig)o).rarityresetminrarity = (System.Int32)v;
        }
        static object get_rebornpetlv_74(ref object o)
        {
            return ((Excel.GameConfig)o).rebornpetlv;
        }
        static void set_rebornpetlv_74(ref object o, object v)
        {
            ((Excel.GameConfig)o).rebornpetlv = (System.Int32)v;
        }
        static object get_uiinstancecachelimitfight_75(ref object o)
        {
            return ((Excel.GameConfig)o).uiinstancecachelimitfight;
        }
        static void set_uiinstancecachelimitfight_75(ref object o, object v)
        {
            ((Excel.GameConfig)o).uiinstancecachelimitfight = (System.Int32)v;
        }
        static object get_uiinstancecachelimitdefault_76(ref object o)
        {
            return ((Excel.GameConfig)o).uiinstancecachelimitdefault;
        }
        static void set_uiinstancecachelimitdefault_76(ref object o, object v)
        {
            ((Excel.GameConfig)o).uiinstancecachelimitdefault = (System.Int32)v;
        }
        static object get_cumupaymaxstep_77(ref object o)
        {
            return ((Excel.GameConfig)o).cumupaymaxstep;
        }
        static void set_cumupaymaxstep_77(ref object o, object v)
        {
            ((Excel.GameConfig)o).cumupaymaxstep = (System.Int32)v;
        }
        static object get_fightwaittimeout_78(ref object o)
        {
            return ((Excel.GameConfig)o).fightwaittimeout;
        }
        static void set_fightwaittimeout_78(ref object o, object v)
        {
            ((Excel.GameConfig)o).fightwaittimeout = (System.Int32)v;
        }
        static object get_showfirstpaywhenmainlinestageclear_79(ref object o)
        {
            return ((Excel.GameConfig)o).showfirstpaywhenmainlinestageclear;
        }
        static void set_showfirstpaywhenmainlinestageclear_79(ref object o, object v)
        {
            ((Excel.GameConfig)o).showfirstpaywhenmainlinestageclear = (System.Int32)v;
        }
        static object get_mistghosticon_80(ref object o)
        {
            return ((Excel.GameConfig)o).mistghosticon;
        }
        static void set_mistghosticon_80(ref object o, object v)
        {
            ((Excel.GameConfig)o).mistghosticon = (System.Collections.Generic.List<System.String>)v;
        }
        static object get_mistpkchangeinterval_81(ref object o)
        {
            return ((Excel.GameConfig)o).mistpkchangeinterval;
        }
        static void set_mistpkchangeinterval_81(ref object o, object v)
        {
            ((Excel.GameConfig)o).mistpkchangeinterval = (System.Int32)v;
        }
        static object get_offerreward_daylimit_82(ref object o)
        {
            return ((Excel.GameConfig)o).offerreward_daylimit;
        }
        static void set_offerreward_daylimit_82(ref object o, object v)
        {
            ((Excel.GameConfig)o).offerreward_daylimit = (System.Int32)v;
        }
        static object get_petmissionfinishconsume_83(ref object o)
        {
            return ((Excel.GameConfig)o).petmissionfinishconsume;
        }
        static void set_petmissionfinishconsume_83(ref object o, object v)
        {
            ((Excel.GameConfig)o).petmissionfinishconsume = (System.Int32)v;
        }
        static object get_petadvancerarity_84(ref object o)
        {
            return ((Excel.GameConfig)o).petadvancerarity;
        }
        static void set_petadvancerarity_84(ref object o, object v)
        {
            ((Excel.GameConfig)o).petadvancerarity = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_showbriefpropertys_85(ref object o)
        {
            return ((Excel.GameConfig)o).showbriefpropertys;
        }
        static void set_showbriefpropertys_85(ref object o, object v)
        {
            ((Excel.GameConfig)o).showbriefpropertys = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_petminlvlshowonekeylvlup_86(ref object o)
        {
            return ((Excel.GameConfig)o).petminlvlshowonekeylvlup;
        }
        static void set_petminlvlshowonekeylvlup_86(ref object o, object v)
        {
            ((Excel.GameConfig)o).petminlvlshowonekeylvlup = (System.Int32)v;
        }
        static object get_lockmultilingual_87(ref object o)
        {
            return ((Excel.GameConfig)o).lockmultilingual;
        }
        static void set_lockmultilingual_87(ref object o, object v)
        {
            ((Excel.GameConfig)o).lockmultilingual = (System.Boolean)v;
        }
        static object get_resopeningtreasure_88(ref object o)
        {
            return ((Excel.GameConfig)o).resopeningtreasure;
        }
        static void set_resopeningtreasure_88(ref object o, object v)
        {
            ((Excel.GameConfig)o).resopeningtreasure = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_fightshowparameter_89(ref object o)
        {
            return ((Excel.GameConfig)o).fightshowparameter;
        }
        static void set_fightshowparameter_89(ref object o, object v)
        {
            ((Excel.GameConfig)o).fightshowparameter = (System.Int32)v;
        }
        static object get_onekeyadvancemaxrarity_90(ref object o)
        {
            return ((Excel.GameConfig)o).onekeyadvancemaxrarity;
        }
        static void set_onekeyadvancemaxrarity_90(ref object o, object v)
        {
            ((Excel.GameConfig)o).onekeyadvancemaxrarity = (System.Int32)v;
        }
        static object get_showinsufficientplayerlvl_91(ref object o)
        {
            return ((Excel.GameConfig)o).showinsufficientplayerlvl;
        }
        static void set_showinsufficientplayerlvl_91(ref object o, object v)
        {
            ((Excel.GameConfig)o).showinsufficientplayerlvl = (System.Int32)v;
        }
        static object get_bestpetcoretype_92(ref object o)
        {
            return ((Excel.GameConfig)o).bestpetcoretype;
        }
        static void set_bestpetcoretype_92(ref object o, object v)
        {
            ((Excel.GameConfig)o).bestpetcoretype = (System.Int32)v;
        }
        static object get_activityshoweffectminquality_93(ref object o)
        {
            return ((Excel.GameConfig)o).activityshoweffectminquality;
        }
        static void set_activityshoweffectminquality_93(ref object o, object v)
        {
            ((Excel.GameConfig)o).activityshoweffectminquality = (System.Int32)v;
        }
        static object get_pettransferconsume_94(ref object o)
        {
            return ((Excel.GameConfig)o).pettransferconsume;
        }
        static void set_pettransferconsume_94(ref object o, object v)
        {
            ((Excel.GameConfig)o).pettransferconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_usechatsdk_95(ref object o)
        {
            return ((Excel.GameConfig)o).usechatsdk;
        }
        static void set_usechatsdk_95(ref object o, object v)
        {
            ((Excel.GameConfig)o).usechatsdk = (System.Boolean)v;
        }
        static object get_bravechallengerebornprice_96(ref object o)
        {
            return ((Excel.GameConfig)o).bravechallengerebornprice;
        }
        static void set_bravechallengerebornprice_96(ref object o, object v)
        {
            ((Excel.GameConfig)o).bravechallengerebornprice = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_featspricerechargeproductid_97(ref object o)
        {
            return ((Excel.GameConfig)o).featspricerechargeproductid;
        }
        static void set_featspricerechargeproductid_97(ref object o, object v)
        {
            ((Excel.GameConfig)o).featspricerechargeproductid = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_unlockautofight_98(ref object o)
        {
            return ((Excel.GameConfig)o).unlockautofight;
        }
        static void set_unlockautofight_98(ref object o, object v)
        {
            ((Excel.GameConfig)o).unlockautofight = (System.Int32)v;
        }
        static object get_newbeefightmakeid_99(ref object o)
        {
            return ((Excel.GameConfig)o).newbeefightmakeid;
        }
        static void set_newbeefightmakeid_99(ref object o, object v)
        {
            ((Excel.GameConfig)o).newbeefightmakeid = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_fightbasespeed_100(ref object o)
        {
            return ((Excel.GameConfig)o).fightbasespeed;
        }
        static void set_fightbasespeed_100(ref object o, object v)
        {
            ((Excel.GameConfig)o).fightbasespeed = (System.Single)v;
        }
        static object get_battlespeedupunlocknode_101(ref object o)
        {
            return ((Excel.GameConfig)o).battlespeedupunlocknode;
        }
        static void set_battlespeedupunlocknode_101(ref object o, object v)
        {
            ((Excel.GameConfig)o).battlespeedupunlocknode = (System.Int32)v;
        }
        static object get_virtualfightnewbeeid_102(ref object o)
        {
            return ((Excel.GameConfig)o).virtualfightnewbeeid;
        }
        static void set_virtualfightnewbeeid_102(ref object o, object v)
        {
            ((Excel.GameConfig)o).virtualfightnewbeeid = (System.Int32)v;
        }
        static object get_loginpoplevellimit_103(ref object o)
        {
            return ((Excel.GameConfig)o).loginpoplevellimit;
        }
        static void set_loginpoplevellimit_103(ref object o, object v)
        {
            ((Excel.GameConfig)o).loginpoplevellimit = (System.Int32)v;
        }
        static object get_openmainlinenextbattle_104(ref object o)
        {
            return ((Excel.GameConfig)o).openmainlinenextbattle;
        }
        static void set_openmainlinenextbattle_104(ref object o, object v)
        {
            ((Excel.GameConfig)o).openmainlinenextbattle = (System.Int32)v;
        }
        static object get_mistlightrange_105(ref object o)
        {
            return ((Excel.GameConfig)o).mistlightrange;
        }
        static void set_mistlightrange_105(ref object o, object v)
        {
            ((Excel.GameConfig)o).mistlightrange = (System.Single)v;
        }
        static object get_offerreward_eachpage_106(ref object o)
        {
            return ((Excel.GameConfig)o).offerreward_eachpage;
        }
        static void set_offerreward_eachpage_106(ref object o, object v)
        {
            ((Excel.GameConfig)o).offerreward_eachpage = (System.Int32)v;
        }
        static object get_patrol_join_107(ref object o)
        {
            return ((Excel.GameConfig)o).patrol_join;
        }
        static void set_patrol_join_107(ref object o, object v)
        {
            ((Excel.GameConfig)o).patrol_join = (System.Int32)v;
        }
        static object get_treasuregreedconfig_108(ref object o)
        {
            return ((Excel.GameConfig)o).treasuregreedconfig;
        }
        static void set_treasuregreedconfig_108(ref object o, object v)
        {
            ((Excel.GameConfig)o).treasuregreedconfig = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_evolveneedrarity_109(ref object o)
        {
            return ((Excel.GameConfig)o).evolveneedrarity;
        }
        static void set_evolveneedrarity_109(ref object o, object v)
        {
            ((Excel.GameConfig)o).evolveneedrarity = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_runeexpaddproportion_110(ref object o)
        {
            return ((Excel.GameConfig)o).runeexpaddproportion;
        }
        static void set_runeexpaddproportion_110(ref object o, object v)
        {
            ((Excel.GameConfig)o).runeexpaddproportion = (System.Int32)v;
        }
        static object get_runeexpexchangerate_111(ref object o)
        {
            return ((Excel.GameConfig)o).runeexpexchangerate;
        }
        static void set_runeexpexchangerate_111(ref object o, object v)
        {
            ((Excel.GameConfig)o).runeexpexchangerate = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_stone_levelname_112(ref object o)
        {
            return ((Excel.GameConfig)o).stone_levelname;
        }
        static void set_stone_levelname_112(ref object o, object v)
        {
            ((Excel.GameConfig)o).stone_levelname = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_buymiststaminaconsume_113(ref object o)
        {
            return ((Excel.GameConfig)o).buymiststaminaconsume;
        }
        static void set_buymiststaminaconsume_113(ref object o, object v)
        {
            ((Excel.GameConfig)o).buymiststaminaconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_buymiststaminanum_114(ref object o)
        {
            return ((Excel.GameConfig)o).buymiststaminanum;
        }
        static void set_buymiststaminanum_114(ref object o, object v)
        {
            ((Excel.GameConfig)o).buymiststaminanum = (System.Int32)v;
        }
        static object get_growthfundprice_115(ref object o)
        {
            return ((Excel.GameConfig)o).growthfundprice;
        }
        static void set_growthfundprice_115(ref object o, object v)
        {
            ((Excel.GameConfig)o).growthfundprice = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_buymiststaminamaxtimes_116(ref object o)
        {
            return ((Excel.GameConfig)o).buymiststaminamaxtimes;
        }
        static void set_buymiststaminamaxtimes_116(ref object o, object v)
        {
            ((Excel.GameConfig)o).buymiststaminamaxtimes = (System.Int32)v;
        }
        static object get_miststaminamaxnum_117(ref object o)
        {
            return ((Excel.GameConfig)o).miststaminamaxnum;
        }
        static void set_miststaminamaxnum_117(ref object o, object v)
        {
            ((Excel.GameConfig)o).miststaminamaxnum = (System.Int32)v;
        }
        static object get_mistclosedareacarryid_118(ref object o)
        {
            return ((Excel.GameConfig)o).mistclosedareacarryid;
        }
        static void set_mistclosedareacarryid_118(ref object o, object v)
        {
            ((Excel.GameConfig)o).mistclosedareacarryid = (System.Int32)v;
        }
        static object get_mistmazeseasonmission_119(ref object o)
        {
            return ((Excel.GameConfig)o).mistmazeseasonmission;
        }
        static void set_mistmazeseasonmission_119(ref object o, object v)
        {
            ((Excel.GameConfig)o).mistmazeseasonmission = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
