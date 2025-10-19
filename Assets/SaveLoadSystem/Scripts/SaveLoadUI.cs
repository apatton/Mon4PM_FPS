using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections.Generic;
using System;

public class SaveLoadUI : MonoBehaviour
{
    public GameObject slotPrefab;
    public Transform slotContainer;
    public Camera thumbnailCamera;
    public int maxSlots = 5;

    private List<SaveSlot> slots = new List<SaveSlot>();

    private void Start()
    {
        PopulateSlots();
    }

    public void PopulateSlots()
    {
        for (int i = 0; i < maxSlots; i++)
        {
            GameObject slotGO = Instantiate(slotPrefab, slotContainer);
            SaveSlot slot = slotGO.GetComponent<SaveSlot>();
            slot.Setup(i, this);
            slots.Add(slot);
            RefreshSlot(i);
        }
    }

    public void RefreshSlot(int index)
    {
        string path = GetSavePath(index);
        if (File.Exists(path))
        {
            SaveData data = LoadSaveData(index);
            Texture2D thumbnail = LoadThumbnail(index);
            string info = $"Saved: {data.timestamp}\nScene: {data.sceneName}";
            slots[index].UpdateInfo(info, thumbnail);
        }
        else
        {
            slots[index].UpdateInfo("Empty Slot", null);
        }
    }

    public void SaveSlot(int index)
    {
        SaveData data = new SaveData
        {
            timestamp = DateTime.Now.ToString(),
            sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        };

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(GetSavePath(index), json);
        SaveThumbnail(index);
        RefreshSlot(index);
    }

    public void LoadSlot(int index)
    {
        string path = GetSavePath(index);
        if (File.Exists(path))
        {
            SaveData data = LoadSaveData(index);
            Debug.Log($"Loading slot {index}: {data.sceneName}");
        }
    }

    public void DeleteSlot(int index)
    {
        string path = GetSavePath(index);
        string thumbPath = GetThumbnailPath(index);
        if (File.Exists(path)) File.Delete(path);
        if (File.Exists(thumbPath)) File.Delete(thumbPath);
        RefreshSlot(index);
    }

    string GetSavePath(int index) => Path.Combine(Application.persistentDataPath, $"save_{index}.json");
    string GetThumbnailPath(int index) => Path.Combine(Application.persistentDataPath, $"thumb_{index}.png");

    SaveData LoadSaveData(int index)
    {
        string json = File.ReadAllText(GetSavePath(index));
        return JsonUtility.FromJson<SaveData>(json);
    }

    Texture2D LoadThumbnail(int index)
    {
        string path = GetThumbnailPath(index);
        if (!File.Exists(path)) return null;

        byte[] bytes = File.ReadAllBytes(path);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(bytes);
        return tex;
    }

    void SaveThumbnail(int index)
    {
        RenderTexture rt = new RenderTexture(128, 72, 24);
        thumbnailCamera.targetTexture = rt;

        Texture2D screenshot = new Texture2D(128, 72, TextureFormat.RGB24, false);
        thumbnailCamera.Render();
        RenderTexture.active = rt;
        screenshot.ReadPixels(new Rect(0, 0, 128, 72), 0, 0);
        screenshot.Apply();

        thumbnailCamera.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);

        byte[] bytes = screenshot.EncodeToPNG();
        File.WriteAllBytes(GetThumbnailPath(index), bytes);
    }

    [Serializable]
    public class SaveData
    {
        public string timestamp;
        public string sceneName;
    }
}