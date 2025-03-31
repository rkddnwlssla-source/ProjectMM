using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Define;

public class UI_TitleScene : UI_Scene
{
    Text DisplayCountText;
    int LoadCount;
    int LoadTotalCount;
    float targetSliderValue = 0f;
    enum GameObjects
    {
        StartImage,
        LoadingSlider,
    }

    enum TMP_Texts
    {
        TitleText,
        DisplayText,
    }

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        BindObjects(typeof(GameObjects));
        BindTMP_Texts(typeof(TMP_Texts));

        DisplayCountText = gameObject.transform.Find("DisplayCountText").GetComponent<Text>();


        GetObject((int)GameObjects.StartImage).BindEvent((evt) =>
        {
            Debug.Log("ChangeScene");
            Managers.Scene.LoadScene(EScene.MainScene);
            //Managers.Scene.LoadScene(EScene.BattleScene);
        });

        GetObject((int)GameObjects.StartImage).gameObject.SetActive(false);
        GetTMP_Text((int)TMP_Texts.DisplayText).text = $"";

        StartLoadAssets();

        return true;
    }

    private void Update()
    {
        DisplayCountText.text = $"{LoadCount} / {LoadTotalCount}";
        Slider slider = GetObject((int)GameObjects.LoadingSlider).GetComponent<Slider>();
        slider.value = Mathf.Lerp(slider.value, targetSliderValue, Time.deltaTime * 5f); // 부드럽게 이동

    }

    void StartLoadAssets()
    {
        Managers.Resource.LoadAllAsync<Object>("PreLoad", (key, count, totalCount) =>
        {
            //GetObject((int)GameObjects.LoadingSlider).GetComponent<Slider>().value = count / totalCount;
            targetSliderValue = count / totalCount;

            Debug.Log($"{key} {count}/{totalCount}");
            LoadCount = count;
            LoadTotalCount = totalCount;
            if (count == totalCount)
            {
                Managers.Data.Init();

                GetObject((int)GameObjects.StartImage).gameObject.SetActive(true);
                GetTMP_Text((int)TMP_Texts.DisplayText).text = "Touch To Start";


            }
        });
    }
}
