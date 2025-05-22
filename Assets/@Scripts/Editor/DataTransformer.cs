using System.Collections.Generic;
using UnityEditor;
using System.IO;
using UnityEngine;
using System.Linq;
using Unity.Plastic.Newtonsoft.Json;
using Data;
using System;
using System.Reflection;
using System.Collections;
using System.ComponentModel;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

public class DataTransformer : EditorWindow
{
#if UNITY_EDITOR
    [MenuItem("Tools/ParseExcel %#K")]
    public static void ParseExcelDataToJson()
    {
        //ParseExcelDataToJson<TestDataLoader, TestData>("Test");
        ParseExcelDataToJson<StoryDataLoader, StoryData>("Story");
        ParseExcelDataToJson<ScenarioDataLoader, ScenarioData>("Scenario");
        ParseExcelDataToJson<StoryEffectDataLoader, StoryEffectData>("StoryEffect");
        //LEGACY_ParseTestData("Test");

        Debug.Log("DataTransformer Completed");
    }

    #region LEGACY
    // LEGACY !
    public static T ConvertValue<T>(string value)
    {
        if (string.IsNullOrEmpty(value))
            return default(T);

        TypeConverter converter = TypeDescriptor.GetConverter(typeof(T));
        return (T)converter.ConvertFromString(value);
    }

    public static List<T> ConvertList<T>(string value)
    {
        if (string.IsNullOrEmpty(value))
            return new List<T>();

        return value.Split('&').Select(x => ConvertValue<T>(x)).ToList();
    }

    static void LEGACY_ParseTestData(string filename)
    {
        TestDataLoader loader = new TestDataLoader();

        string[] lines = File.ReadAllText($"{Application.dataPath}/@Resources/Data/ExcelData/{filename}Data.csv").Split("\n");

        for (int y = 1; y < lines.Length; y++)
        {
            string[] row = lines[y].Replace("\r", "").Split(',');
            if (row.Length == 0)
                continue;
            if (string.IsNullOrEmpty(row[0]))
                continue;

            int i = 0;
            TestData testData = new TestData();
            testData.Level = ConvertValue<int>(row[i++]);
            testData.Exp = ConvertValue<int>(row[i++]);
            testData.Skills = ConvertList<int>(row[i++]);
            testData.Speed = ConvertValue<float>(row[i++]);
            testData.Name = ConvertValue<string>(row[i++]);

            loader.tests.Add(testData);
        }

        string jsonStr = JsonConvert.SerializeObject(loader, Formatting.Indented);
        File.WriteAllText($"{Application.dataPath}/@Resources/Data/JsonData/{filename}Data.json", jsonStr);
        AssetDatabase.Refresh();
    }
    #endregion

    #region Helpers
    private static void ParseExcelDataToJson<Loader, LoaderData>(string filename) where Loader : new() where LoaderData : new()
    {
        Loader loader = new Loader();
        FieldInfo field = loader.GetType().GetFields()[0];
        field.SetValue(loader, ParseExcelDataWithCsvHelper<LoaderData>(filename));

        //field.SetValue(loader, ParseExcelDataToList<LoaderData>(filename));
        //field.SetValue(loader, ParseExcelDataWithSharpSharpToList<LoaderData>(filename));

        string jsonStr = JsonConvert.SerializeObject(loader, Formatting.Indented);
        File.WriteAllText($"{Application.dataPath}/@Resources/Data/JsonData/{filename}Data.json", jsonStr);
        AssetDatabase.Refresh();
    }

    private static List<LoaderData> ParseExcelDataToList<LoaderData>(string filename) where LoaderData : new()
    {
        List<LoaderData> loaderDatas = new List<LoaderData>();

        string[] lines = File.ReadAllText($"{Application.dataPath}/@Resources/Data/ExcelData/{filename}Data.csv").Split("\n");

        for (int l = 1; l < lines.Length; l++)
        {
            string[] row = lines[l].Replace("\r", "").Split(',');
            if (row.Length == 0 || string.IsNullOrEmpty(row[0]))
            {
                continue;
            }
            else
            {
                //if (string.IsNullOrEmpty(row[0]))
                //	continue;

                int count = 0;
                foreach (string nullRow in row)	// Excel cell 안에 안써진 값 있으면 다 0으로
                {
                    if (string.IsNullOrEmpty(nullRow))
                    {
                        row[count] = "0";
                    }
                    count++;
                }

                LoaderData loaderData = new LoaderData();

                System.Reflection.FieldInfo[] fields = typeof(LoaderData).GetFields();
                for (int f = 0; f < fields.Length; f++)
                {
                    FieldInfo field = loaderData.GetType().GetField(fields[f].Name);
                    Type type = field.FieldType;

                    if (type.IsGenericType)
                    {
                        object value = ConvertList(row[f], type);
                        field.SetValue(loaderData, value);
                    }
                    else
                    {
                        object value = ConvertValue(row[f], field.FieldType);
                        field.SetValue(loaderData, value);
                    }
                }

                loaderDatas.Add(loaderData);
            }
        }

        return loaderDatas;
    }

    // Csv Helper 이용
    private static List<LoaderData> ParseExcelDataWithCsvHelper<LoaderData>(string filename) where LoaderData : new()
    {
        List<LoaderData> loaderDatas = new List<LoaderData>();

        string filePath = $"{Application.dataPath}/@Resources/Data/ExcelData/{filename}Data.csv";

        // CSV 읽고 각 셀을 배열로 저장
        string[] cells = ReadCsvCells(filePath);

        string[] lines = File.ReadAllText($"{Application.dataPath}/@Resources/Data/ExcelData/{filename}Data.csv").Split("\n");

        string[] firstRow = lines[0].Split(",");

        int lineHeaderNum = firstRow.Count();
        int lineCount = 0;  // Header는 Cell에서 안가져오는듯
        int count = 0;
        int excelLineCount = 0;

        excelLineCount = (int)Math.Ceiling(Convert.ToDouble(cells.Count() / lineHeaderNum));
        // Excel cell 안에 안써진 값 있으면 다 0으로
        foreach (string cell in cells)
        {
            if (string.IsNullOrEmpty(cell))
            {
                cells[count] = "0";
            }
            count++;
        }

        for (int l = 0; l < excelLineCount; l++)
        {
            //if (row.Length == 0 || string.IsNullOrEmpty(row[0]))
            //{
            //	continue;
            //}

            LoaderData loaderData = new LoaderData();

            System.Reflection.FieldInfo[] fields = typeof(LoaderData).GetFields();
            for (int f = 0; f < fields.Length; f++)
            {
                FieldInfo field = loaderData.GetType().GetField(fields[f].Name);
                Type type = field.FieldType;

                if (type.IsGenericType)
                {
                    object value = ConvertList(cells[f + lineCount * lineHeaderNum], type);
                    field.SetValue(loaderData, value);
                }
                else
                {
                    object value = ConvertValue(cells[f + lineCount * lineHeaderNum], field.FieldType);
                    field.SetValue(loaderData, value);
                }
            }

            loaderDatas.Add(loaderData);
            lineCount++;

        }

        return loaderDatas;
    }

    static string[] ReadCsvCells(string filePath)
    {
        using (var reader = new StreamReader(filePath))
        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)))
        {
            var allCells = csv.GetRecords<dynamic>() // 각 레코드 읽기
                .SelectMany(record => ((IDictionary<string, object>)record).Values) // 각 필드 추출
                .Select(value => value?.ToString() ?? string.Empty) // null 방지
                .ToArray(); // 배열로 변환

            return allCells;
        }
    }


    // \n ','구분이 안되서 스토리 본내용은 ##으로 시작해서 ##으로 끝나게
    private static List<LoaderData> ParseExcelDataWithSharpSharpToList<LoaderData>(string filename) where LoaderData : new()
    {
        List<LoaderData> loaderDatas = new List<LoaderData>();
        string filePath = $"{Application.dataPath}/@Resources/Data/ExcelData/{filename}Data.csv";

        // CSV 파일을 줄 단위로 읽어들이기
        string[] lines = File.ReadAllLines(filePath); // 줄 단위로 읽기        
        string[] newLines = new string[lines.Length];   // 변환후 신규 생성 라인
        int lineCount = 0;

        string[] newRow = new string[10000];   // 변환후 신규 생성 라인  --> Array로 변경해줘야될듯?
        int rowCount = 0;
        System.Text.StringBuilder sb = new System.Text.StringBuilder(); // string 느려서 SB 사용
        bool SharpSharpCheck = false;


        newLines[0] = lines[0]; // Header 맞춰놓고 시작
        lineCount++;

        // line -> newLine
        for (int l = 1; l < lines.Length; l++)      // Header는 제외하고 시작
        {
            string line = lines[l].Replace("\r", "").Trim();

            if (SharpSharpCheck && line.Contains("##"))
            {
                sb.Append(line);
                newLines[lineCount] = sb.ToString();
                SharpSharpCheck = false;
                sb.Clear();
                lineCount++;
            }
            else if (SharpSharpCheck && !line.Contains("##"))
            {
                sb.Append("\n").Append(line);
            }
            // ## 시작 부분 감지
            else if (!SharpSharpCheck && line.Contains("##"))
            {
                int startIndex = line.IndexOf("##");
                int lastIndex = line.LastIndexOf("##");

                if (startIndex == lastIndex)
                {
                    sb = sb.Append(line);
                    SharpSharpCheck = true;
                }
                if (startIndex != lastIndex)         // ## 나오고 \n 없이 바로 ## 끝날수 있음
                {
                    sb.Append(line);
                    newLines[lineCount] = sb.ToString();
                    SharpSharpCheck = false;
                    sb.Clear();
                    lineCount++;
                }
            }
            // ## 없으면
            else if (!SharpSharpCheck && !line.Contains("##"))
            {
                newLines[lineCount] = line;
                lineCount++;
            }

            if (line.Length == 0 || string.IsNullOrEmpty(line))
            {
                continue;
            }
        }
        sb.Clear();
        SharpSharpCheck = false;


        for (int l = 1; l < newLines.Length; l++)   // Header는 제외하고 시작
        {
            if (newLines.Length == 0 || string.IsNullOrEmpty(newLines[l]))      //null 인 라인 생략
            {
                continue;
            }
            // 하나의 줄(row)을 ','로 구분하여 열(column)로 분리
            string[] rowArray = newLines[l].Split(",");

            foreach (string row in rowArray)
            {
                if (SharpSharpCheck && row.Contains("##"))
                {
                    sb.Append(row);
                    sb.Replace("##", "");   // ## 제거해서 저장
                    newRow[rowCount] = sb.ToString();
                    SharpSharpCheck = false;
                    sb.Clear();
                    rowCount++;
                }
                else if (SharpSharpCheck && !row.Contains("##"))
                {
                    sb.Append(",").Append(row);
                }
                // ## 시작 부분 감지
                else if (!SharpSharpCheck && row.Contains("##"))
                {
                    int startIndex = row.IndexOf("##");
                    int lastIndex = row.LastIndexOf("##");

                    if (startIndex == lastIndex)
                    {
                        sb = sb.Append(row);
                        SharpSharpCheck = true;
                    }
                    if (startIndex != lastIndex)    // ## 나오고 ,없이 바로 ## 끝날수 있음
                    {
                        sb.Append(row);
                        sb.Replace("##", "");   // ## 제거해서 저장
                        newRow[rowCount] = sb.ToString();
                        SharpSharpCheck = false;
                        sb.Clear();
                        rowCount++;
                    }
                }
                // ## 없으면
                else if (!SharpSharpCheck && !row.Contains("##"))
                {
                    if (row.Length == 0 || string.IsNullOrEmpty(row))
                    {
                        newRow[rowCount] = "0";     // row는 빈 row 도 생길수 있음 (빈 cell) -->  0 처리
                        rowCount++;
                        continue;
                    }
                    newRow[rowCount] = row;
                    rowCount++;
                }

                if (row.Length == 0 || string.IsNullOrEmpty(row))
                {
                    newRow[rowCount] = "0";     // row는 빈 row 도 생길수 있음 (빈 cell) -->  0 처리
                    rowCount++;
                    continue;
                }
            }
        }
        int Count = 0;
        for (int y = 1; y < newLines.Length; y++)
        {
            if (newLines[y] == null)
            {
                continue;
            }
            else
            {
                //if (string.IsNullOrEmpty(row[0]))
                //	continue;

                int count = 0;
                foreach (string nullRow in newRow)  // Excel cell 안에 안써진 값 있으면 다 0으로
                {
                    if (string.IsNullOrEmpty(nullRow))
                    {
                        newRow[count] = "0";
                    }
                    count++;
                }

                LoaderData loaderData = new LoaderData();

                System.Reflection.FieldInfo[] fields = typeof(LoaderData).GetFields();
                for (int f = 0; f < fields.Length; f++)
                {
                    FieldInfo field = loaderData.GetType().GetField(fields[f].Name);
                    Type type = field.FieldType;

                    if (type.IsGenericType)
                    {
                        object value = ConvertList(newRow[f + Count * fields.Length], type);
                        field.SetValue(loaderData, value);
                    }
                    else
                    {
                        object value = ConvertValue(newRow[f + Count * fields.Length], field.FieldType);
                        field.SetValue(loaderData, value);
                    }
                }

                Count++;
                loaderDatas.Add(loaderData);
            }
        }


        return loaderDatas;
    }


    private static string[] SplitRow(string line)
    {
        List<string> result = new List<string>();
        bool insideComplexCell = false;
        System.Text.StringBuilder cell = new System.Text.StringBuilder();

        for (int i = 0; i < line.Length; i++)
        {
            char currentChar = line[i];

            // ## 시작 부분 감지
            if (currentChar == '#' && i + 1 < line.Length && line[i + 1] == '#')
            {
                if (insideComplexCell)
                {
                    // ## 끝 부분 감지, 복잡한 셀 종료
                    insideComplexCell = false;
                    i++; // 두 번째 # 건너뜀
                }
                else
                {
                    // ## 시작 부분 감지, 복잡한 셀 시작
                    insideComplexCell = true;
                    i++; // 두 번째 # 건너뜀
                }
                continue;
            }

            // 복잡한 셀이 아닐 때 ','를 만나면 셀을 나눔
            if (!insideComplexCell && currentChar == ',')
            {
                result.Add(cell.ToString().Trim());
                cell.Clear();
            }
            else
            {
                // 셀 데이터 추가
                cell.Append(currentChar);
            }
        }

        // 마지막 셀 추가
        result.Add(cell.ToString().Trim());

        return result.ToArray();
    }


    private static object ConvertValue(string value, Type type)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        TypeConverter converter = TypeDescriptor.GetConverter(type);
        return converter.ConvertFromString(value);
    }

    private static object ConvertList(string value, Type type)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        // Reflection
        Type valueType = type.GetGenericArguments()[0];
        Type genericListType = typeof(List<>).MakeGenericType(valueType);
        var genericList = Activator.CreateInstance(genericListType) as IList;

        // Parse Excel
        var list = value.Split('&').Select(x => ConvertValue(x, valueType)).ToList();

        foreach (var item in list)
            genericList.Add(item);

        return genericList;
    }
    #endregion

#endif
}