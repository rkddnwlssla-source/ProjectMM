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
        PopUpPanel,
        PlayerStatusPanel,              //Main Navi Status 기본 Base
        PlayerStatusTabPagePanel,
        MainNavi_PlayerStatusButton,
        PlayerStatusHeaderPanel,
        PlayerSkillHeaderPanel,
        PlayerStatusBasePanel,          //Sub Navi 정보 기본 Base
        PlayerSkillBasePanel,           //Sub Navi 스킬 기본 Base
        PlayerStatusHeaderSelectButton,
        PlayerSkillHeaderSelectButton,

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


    }

    public enum Images
    {
        HPImage,
        MenuImage,
        StatusImage,
        PlayerInfo_Image,
    }

    public enum Texts
    {
        StoryText,
        SmallStoryTitleText,
        SelectText1,
        SelectText2,
        SelectText3,
        PlayerInfo_Name,
        PlayerInfo_Hp,
        PlayerInfo_InnerPower,
        PlayerInfo_Stamina,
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
    }

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        BindObjects(typeof(GameObjects));
        BindImages(typeof(Images));
        BindTexts(typeof(Texts));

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
