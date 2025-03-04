using UnityEngine;

[System.Serializable]
public class PlayerData { }

public class SaveLoadSystem : MonoBehaviour
{
    public static void SaveData(string key, PlayerData data)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(key, json);
        PlayerPrefs.Save();
    }

    public static T LoadData<T>(string key) where T : PlayerData, new()
    {
        if (PlayerPrefs.HasKey(key))
        {
            string json = PlayerPrefs.GetString(key);
            return JsonUtility.FromJson<T>(json);
        }
        return new T();
    }
}

// Lưu dữ liệu nhân vật
// CharacterData character = new CharacterData { name = "Hero", level = 5, health = 100f };
// SaveSystem.SaveData(PlayerKeys.Test, character);
//
// Tải dữ liệu nhân vật
// CharacterData loadedCharacter = SaveSystem.LoadData<CharacterData>("character");