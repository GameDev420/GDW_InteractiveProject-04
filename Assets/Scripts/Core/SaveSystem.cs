using UnityEngine;

/// <summary>
/// Currently just a wrapper for PlayerPrefs, but can be expanded to support other save systems in the future.
/// i.e. JSON, Binary, etc.
/// </summary>
public static class SaveSystem
{
    public static void Save()
    {
        PlayerPrefs.Save();
    }

    public static void SetValue<T>(string key, T value)
    {
        if (value is int) PlayerPrefs.SetInt(key, (int)(object)value);
        else if (value is float) PlayerPrefs.SetFloat(key, (float)(object)value);
        else if (value is string) PlayerPrefs.SetString(key, (string)(object)value);
    }

    public static T GetValue<T>(string key, T defaultValue)
    {
        if (typeof(T) == typeof(int)) return (T)(object)PlayerPrefs.GetInt(key, (int)(object)defaultValue);
        else if (typeof(T) == typeof(float)) return (T)(object)PlayerPrefs.GetFloat(key, (float)(object)defaultValue);
        else if (typeof(T) == typeof(string)) return (T)(object)PlayerPrefs.GetString(key, (string)(object)defaultValue);
        return defaultValue;
    }

    public static void Delete(string key)
    {
        PlayerPrefs.DeleteKey(key);
    }

    public static void DeleteAll()
    {
        PlayerPrefs.DeleteAll();
    }
}
