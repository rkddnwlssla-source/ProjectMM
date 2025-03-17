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
        PlayerStatusPanel,
        MainNavi_PlayerStatusButton,
        PlayerStatusHeaderPanel,
        PlayerSkillHeaderPanel,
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
