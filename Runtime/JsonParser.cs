using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace GDC.Utils
{
    public static class JsonParser
    {
        public static string ObjectToJson(object obj, bool prettyPrint = false)
        {
            return JsonUtility.ToJson(obj, prettyPrint);
        }

        public static T JsonToObject<T>(string jsonData)
        {
            if (string.IsNullOrEmpty(jsonData)) return default;
            return JsonUtility.FromJson<T>(jsonData);
        }

        public static void CreateJsonFile(string createPath, string fileName, string jsonData)
        {
            string fullPath = Path.Combine(createPath, $"{fileName}.json");

            try
            {
                if (!Directory.Exists(createPath))
                    Directory.CreateDirectory(createPath);

                File.WriteAllText(fullPath, jsonData, Encoding.UTF8);
            }
            catch (Exception e)
            {
                Debug.LogError($"[GDC.Utils] Failed to create JSON file: {e.Message}");
            }
        }

        public static T LoadJsonFile<T>(string loadPath, string fileName)
        {
            string fullPath = Path.Combine(loadPath, $"{fileName}.json");

            if (!File.Exists(fullPath))
            {
                Debug.LogWarning($"[GDC.Utils] File not found: {fullPath}");
                return default;
            }

            try
            {
                string jsonData = File.ReadAllText(fullPath, Encoding.UTF8);
                return JsonUtility.FromJson<T>(jsonData);
            }
            catch (Exception e)
            {
                Debug.LogError($"[GDC.Utils] Failed to load JSON file: {e.Message}");
                return default;
            }
        }
    }
}