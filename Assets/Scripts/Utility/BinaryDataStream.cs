using UnityEngine;

public class BinaryDataStream
{
    public static void Save<T>(T serializedObject, string fileName)
    {
        string json = JsonUtility.ToJson(serializedObject);
        PlayerPrefs.SetString(fileName, json);
        PlayerPrefs.Save();
    }

    public static bool Exist(string fileName)
    {
        return PlayerPrefs.HasKey(fileName);
    }

    public static T Read<T>(string fileName)
    {
        if (!PlayerPrefs.HasKey(fileName))
        {
            return default(T);
        }

        string json = PlayerPrefs.GetString(fileName);
        if (string.IsNullOrEmpty(json))
        {
            return default(T);
        }

        return JsonUtility.FromJson<T>(json);
    }
}
