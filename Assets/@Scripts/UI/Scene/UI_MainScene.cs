using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Define;

public class UI_MainScene : UI_Scene
{
    public enum GameObjects
    {
        BackGroundImageBasePanel,
        BackGroundImagePanel,
        BasePanel,
        StoryPanel,
        StoryScrollViewPanel,
        SelectPanelBox,
        SelectPanel1,
        SelectPanel2,
        SelectPanel3,
        StoryContentBox,
        RealmTrainingInnerPowerLevelSlider,
        RealmTrainingExternalPowerLevelSlider,
        UpSideMenuPanel,
        MainNaviPanel,
        SmallStoryTitlePanel,
        BackGroundIPlayerImagePanel,
        PortraitImagePanel,
        PortraitImagePanelLeft,
        PortraitImagePanelRight,


        //Popup

        //Status
        PopUpPanel,
        MainNavi_PlayerStatusButton,
        MainNavi_PlayerTrainingButton,
        PlayerStatusPanel,                     //Main Navi Status 기본 Base
        PlayerStatusTabPagePanel,
        PlayerStatusHeaderPanel,
        PlayerSkillHeaderPanel,
        PlayerStatusBasePanel,                 //Sub Navi 정보 상태 기본 Base
        PlayerSkillBasePanel,                  //Sub Navi 스킬 상태 기본 Base
        PlayerStatusHeaderSelectButton,
        PlayerSkillHeaderSelectButton,
        PlayerNameWritePanel,
        PlayerNameWriteOKButton,

        //Training
        PlayerTrainingPanel,
        PlayerTrainingDayLeftPanel,
        PlayerTrainingDayLeftText,
        PlayerTrainingTabPagePanel,
        PlayerRealmTrainingHeaderButton,
        PlayerPowerTrainingHeaderButton,
        PlayerSkillTrainingHeaderButton,
        PlayerRealmTrainingBasePanel,          //Sub Navi 경지 수련 기본 Base
        PlayerSkillTrainingBasePanel,          //Sub Navi 스킬 수련 기본 Base
        RealmTrainingInnerPowerLevelText,
        RealmTrainingExternalPowerLevelText,
        RealmTrainingCurrentRealmText,
        RealmTrainingNextRealmText,
        RealmTraininRequirementsNextRealmText1,
        RealmTraininRequirementsNextRealmText2,
        RealmTraininRequirementsNextRealmText3,
        RealmTrainingNextRealmPanel,
        RealmTrainingNextRealmButton,
        RealmTrainingRealmDisplayPanel1,
        RealmTrainingRealmDisplayPanel2,
        RealmTrainingRealmDisplayPanel3,
        RealmTrainingRealmDisplayPanel4,
        RealmTrainingRealmDisplayText1,
        RealmTrainingRealmDisplayText2,
        RealmTrainingRealmDisplayText3,
        RealmTrainingRealmDisplayText4,
        RealmTrainingRequirementsFragmentofEnlightenmentText, //깨달음의 단편 보유량 Text
        PlayerRealmTrainingPowerInfoPanel,
        PowerTrainingInnerPowerNormalTrainEXPIncreasePanel,
        PowerTrainingExternalPowerNormalTrainEXPIncreasePanel,


        //PowerTraining
        PlayerTrainingPowerTrainTabPagePanel,               // 하단 수련 선택바
        PlayerPowerTrainingInnerPowerTrainHeaderButton,
        PlayerPowerTrainingExternalPowerTrainHeaderButton,
        PlayerPowerTrainingInnerPowerBasePanel1,
        PlayerPowerTrainingInnerPowerBasePanel2,
        PlayerPowerTrainingExternalPowerBasePanel1,
        PlayerPowerTrainingExternalPowerBasePanel2,
        PowerTrainingInnerPowerLevelSlider,
        PowerTrainingExternalPowerLevelSlider,
        PowerTrainingInnerPowerNormalTrainEXPIncreaseButton,
        PowerTrainingInnerPowerRiskTrainEXPIncreaseButton,
        PowerTrainingExternalPowerNormalTrainEXPIncreaseButton,
        PowerTrainingExternalPowerRiskTrainEXPIncreaseButton,

        //Inventory
        MainNavi_PlayerInventoryButton,
        InventoryPanel,
        InventoryBackGroundImage,
        InventorySlot1,
        InventorySlot2,
        InventorySlot3,
        InventorySlot4,
        InventorySlot5,
        InventorySlot6,
        InventorySlot7,
        InventorySlot8,
        InventorySlot9,
        InventorySlot10,
        InventorySlot11,
        InventorySlot12,
        InventorySlot13,
        InventorySlot14,
        InventorySlot15,
        InventorySlot16,
        InventorySlot17,
        InventorySlot18,
        InventorySlot19,
        InventorySlot20,
        InventoryDescriptionBackMask,
        InventoryDescriptionInnerPanel,

        //Skill
        PlayerSkillContent1_1,
        PlayerSkillContent2_1,
        PlayerSkillContent2_2,
        PlayerSkillContent2_3,
        PlayerSkillContent2_4,
        PlayerSkillContent2_5,
        PlayerSkillContent2_6,
        PlayerSkillContent3_1,
        PlayerSkillContent3_2,
        PlayerSkillContent3_3,
        PlayerSkillContent4_1,
        PlayerSkillContent4_2,
        PlayerSkillContent4_3,
        PlayerSkillContent4_4,

        //StoryTextBoxEffect
        StoryTextWaitDisplaySetPanel,
        StoryTextWaitDisplayPanel1,
        StoryTextWaitDisplayPanel2,
        StoryTextWaitDisplayPanel3,

        //Tutorial
        TutorialPanel,
        TutorialSkipButton,
        TutorialClickButton,
        TutorialHighlighPanel1,
        TutorialHighlighPanel2,
        TutorialShadowRoundPanel,
        TutorialShadowTopPanel,
        TutorialShadowBottomPanel,
        TutorialShadowLeftPanel,
        TutorialShadowRightPanel,

        //Lobby
        LobbyPanel,
        LobbyBackGroundPanel,
        LobbyFocus1Panel,
        LobbyFocus2Panel,
        LobbyPlayerImagePanel,
        PlayerTouchButton,
        LobbyBackGroundClickButton,
        LobbyInnClickButton,
        LobbyQuestBoardClickButton,
        InnPanel,
        InnBackGroundPanel,
        InnFocus1Panel,
        InnFocus2Panel,
        InnBackGroundClickButton,
        InnFocus1ClickButton,
        InnFocus2ClickButton,
        QuestBoardPanel,
        MainNaviLockPanel,
        MainNaviLock1Panel,
        MainNaviLock2Panel,
        MainNaviLock3Panel,
        MainNaviLock4Panel,
        MainNaviLock5Panel,
        UIBackButton,

        //ActionPoint
        ActionPointPanel,
        ActivePointOnImage1,
        ActivePointOnImage2,
        ActivePointOnImage3,
        ActivePointOnImage4,

        //Skip
        StorySkipButton,


    }

    public enum Images
    {
        HPImage,
        MenuImage,
        StatusImage,
    }

    public enum Texts
    {
        StoryText,
        SmallStoryTitleText,
        SelectText1,
        SelectText2,
        SelectText3,
        PlayerStatusLevelText,
        PlayerStatusDetailNameText,
        PlayerStatusDetailText,
        PlayerSkillContentText1_1,
        PlayerSkillContentText2_1,
        PlayerSkillContentText2_2,
        PlayerSkillContentText2_3,
        PlayerSkillContentText2_4,
        PlayerSkillContentText2_5,
        PlayerSkillContentText2_6,
        PlayerSkillContentText3_1,
        PlayerSkillContentText3_2,
        PlayerSkillContentText3_3,
        PlayerSkillContentText4_1,
        PlayerSkillContentText4_2,
        PlayerSkillContentText4_3,
        PlayerSkillContentText4_4,

        //Training
        PlayerTrainingDayLeftText,
        RealmTrainingInnerPowerLevelText,
        RealmTrainingExternalPowerLevelText,
        RealmTrainingCurrentRealmText,
        RealmTrainingNextRealmText,
        RealmTraininRequirementsNextRealmText1,
        RealmTraininRequirementsNextRealmText2,
        RealmTraininRequirementsNextRealmText3,
        RealmTrainingRealmDisplayText1,
        RealmTrainingRealmDisplayText2,
        RealmTrainingRealmDisplayText3,
        RealmTrainingRealmDisplayText4,
        RealmTrainingRequirementsFragmentofEnlightenmentText, //깨달음의 단편 보유량 Text
        PowerTrainingInnerPowerLevelText,
        PowerTrainingInnerPowerNormalTrainEXPIncreaseText,
        PowerTrainingInnerPowerRiskTrainEXPIncreaseText,
        PowerTrainingExternalPowerLevelText,
        PowerTrainingExternalPowerNormalTrainEXPIncreaseText,
        PowerTrainingExternalPowerRiskTrainEXPIncreaseText,
        PowerTrainingInnerPowerNextRealmText1,
        PowerTrainingInnerPowerNextRealmText2,
        PowerTrainingInnerPowerNextRealmText3,
        PowerTrainingExternalPowerNextRealmText1,
        PowerTrainingExternalPowerNextRealmText2,
        PowerTrainingExternalPowerNextRealmText3,

        //Tutorial
        TutorialText,

        //Lobby
        LobbyInnClickText,
        QuestBoardClickText,
        InnFocus1ClickText,
        InnFocus2ClickText,

        //Inventory
        InventoryDescriptionText,
    }
    public enum InputFields
    {
        PlayerNameInputField,
    }
    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        BindObjects(typeof(GameObjects));
        BindImages(typeof(Images));
        BindTexts(typeof(Texts));
        BindInputField(typeof(InputFields));

        //GetObject((int)GameObjects.StartImage).BindEvent((evt) =>
        //{
        //    Debug.Log("ChangeScene");
        //    Managers.Scene.LoadScene(EScene.GameScene);
        //});

        //GetObject((int)GameObjects.StartImage).gameObject.SetActive(false);
        //GetText((int)Texts.DisplayText).text = $"";

        //StartLoadAssets();

        return true;
    }

    //void StartLoadAssets()
    //{
    //    Managers.Resource.LoadAllAsync<Object>("PreLoad", (key, count, totalCount) =>
    //    {
    //        Debug.Log($"{key} {count}/{totalCount}");

    //        if (count == totalCount)
    //        {
    //            Managers.Data.Init();

    //            GetObject((int)GameObjects.StartImage).gameObject.SetActive(true);
    //            GetText((int)Texts.DisplayText).text = "Touch To Start";


    //        }
    //    });
    //}
}
