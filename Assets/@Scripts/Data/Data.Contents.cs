using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Data
{
    #region TestData
    [Serializable]
    public class TestData
    {
        public int Level;
        public int Exp;
        public List<int> Skills;
        public float Speed;
        public string Name;
    }
    [Serializable]
    public class TestDataLoader : ILoader<int, TestData>
    {
        public List<TestData> tests = new List<TestData>();

        public Dictionary<int, TestData> MakeDict()
        {
            Dictionary<int, TestData> dict = new Dictionary<int, TestData>();
            foreach (TestData testData in tests)
                dict.Add(testData.Level, testData);

            return dict;
        }
    }
    #endregion
    [Serializable]
    public class StoryData
    {
        public int DataTemplateID;       // 전체 데이터 ID 10001, 10002, ....
        public int StoryID;              // Story 번호 1,2,3 ....
        public string StoryName;         //Story 제목
        public string StoryBundle;       // Story 내용
        public int NeedSelect;           // 선택지 있는지, 없으면 0 있으면 1, 전투 = 2, 엔딩류? 3?
        public string Select1;           // 선택지 내용
        public string Select2;
        public string Select3;
        public string Select1MoveNum;    // 1번째 선택지 고르면 이동하는 스토리 넘버, 전투일시 1번 승리  // 0일시 선택지 없음, 선택지 나오긴하는데 못누르는것도 넣어야될듯 
        public string Select2MoveNum;    // 2번째 선택지 고르면 이동하는 스토리 넘버, 전투일시 2번 패배
        public string Select3MoveNum;
    }
    [Serializable]
    public class StoryDataLoader : ILoader<int, StoryData>
    {
        public List<StoryData> StoryData = new List<StoryData>();

        public Dictionary<int, StoryData> MakeDict()
        {
            Dictionary<int, StoryData> dict = new Dictionary<int, StoryData>();
            foreach (StoryData storyData in StoryData)
                dict.Add(storyData.DataTemplateID, storyData);

            return dict;
        }
    }
}