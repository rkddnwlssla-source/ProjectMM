using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Define;

public class UI_BattleScene : UI_Scene
{
    public enum GameObjects
    {
        PlayerPanel,                        //  Player 관련 전체 Panel
        EnemyPanel,                         //  Enemy 관련 전체 Panel
        PlayerInfoPanel,                    //  player 정보(레벨), 클릭시 상세정보 나오게              
        EnemyInfoPanel,                     //  적 정보(레벨), 클릭시 상세정보 나오게
        PlayerStatusPanel,                  //  player 체력 기력 내공 표시              
        EnemyStatusPanel,                   //  적 체력 표시, 추후 다른거 추가 가능하게...?
        PlayerSkillHitPanel,                //  player Skill 피격시
        EnemySkillHitPanel,                 //  Enemy Skill 피격시
        BattleTextScrollView,               //  TextBox ScrollRect

        PlayerSkillPanel1,                  //  player 스킬 (공격)
        PlayerSkillPanel2,                  //  player 스킬 (방어)
        PlayerSkillPanel3,                  //  player 스킬 
        PlayerSkillPanel4,                  //  player 스킬 
        PlayerSkillPanel5,                  //  player 스킬 
        PlayerSkillPanel6,                  //  player 스킬 
        PlayerSkillPanel7,                  //  player 스킬 
        //PlayerBuffPanel,                  //  player 버프및 디버프 확인 가능한, 클릭시 상세 정보 표기
        //EnemyBuffPanel,                   //  적 버프및 디버프 확인 가능한, 클릭시 상세 정보 표기
        //PlayerDamagedImagePanel,          //  Player 피격시 발생되는 Image 표기용
        //EnemyDamagedImagePanel,           //  적 피격시 발생되는 Image 표기용
        PlayerHpSlider,
        PlayerStaminaSlider,
        EnemyHpSlider,
        EnemyStaminaSlider,

    }

    public enum Images
    {
        PlayerImage,
        EnemyImage,
        //PlayerDamagedImage,               //  플레이어 피격시 발생 이미지(애니메이션이라 panel로 처리해야될수도?)
        //EnemyDamagedImage,                  
    }

    public enum Texts
    {
        BattleText,                         //  Battle 중 발생되는 정보 Text 
        PlayerInfoText,                     //  Player 이름, 레벨
        EnemyInfoText,                      //  적 이름, 레벨
        PlayerHpText,                       //  플레이어 체력 숫자 표기
        PlayerStaminaText,                   //  플레이어 기력 숫자 표기
        EnemyHpText,                        //  적 체력 숫자 표기
        EnemyStaminaText,                    //  적 기력 숫자 표기
        //PlayerDamagedText,                //  Damage 발생 Text , Player가 피격시 발생
        //EnemyDamagedText,                 //  Damage 발생 Text , enemy가 피격시 발생
        
        PlayerSkillText1,                  //  player 스킬 이름표기(공격)
        PlayerSkillText2,                  //  player 스킬 이름표기(방어)
        PlayerSkillText3,                  //  player 스킬 이름표기
        PlayerSkillText4,                  //  player 스킬 이름표기
        PlayerSkillText5,                  //  player 스킬 이름표기
        PlayerSkillText6,                  //  player 스킬 이름표기
        PlayerSkillText7,                  //  player 스킬 이름표기
    }

    public enum Sliders
    {
        //PlayerHpSlider,
        //PlayerStaminaSlider,
        //EnemyHpSlider,
        //EnemyStaminaSlider,
        //슬라이더 안씀
        //PlayerHpSlider,                     //  플레이어 체력 게이지 UI
        //EnemyHpSlider,                     
        //PlayerInnerPowerSlider,
        //PlayerStaminaSlider,                     
    }

    public enum Buttons
    {
        //PlayerSkillDefenseButton,           //  player 스킬 방어 
        //PlayerSkill_A_Button,               //  player 스킬 A
        //PlayerSkill_B_Button,               //  player 스킬 B
        //PlayerSkill_C_Button,               //  player 스킬 C                   
        //PlayerSkill_ComboButton,            //  player 콤보 스킬, 확정x, 누르면 해당스킬과 다른 스킬(스킬 ABC 혹은 콤보스킬이 변경됨) 연계하여 사용 가능, 특별한 재화 사용되게                  
    }

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        BindObjects(typeof(GameObjects));
        BindImages(typeof(Images));
        BindTexts(typeof(Texts));
        //BindSliders(typeof(Sliders));
        //BindButtons(typeof(Buttons));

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
