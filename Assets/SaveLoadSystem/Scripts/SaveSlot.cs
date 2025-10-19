using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class SaveSlot : MonoBehaviour
{
    public RawImage thumbnailImage;
    public TMP_Text infoText;
    public Button saveButton;
    public Button loadButton;
    public Button deleteButton;

    private int slotIndex;
    private SaveLoadUI parentUI;

    public void Setup(int index, SaveLoadUI parent)
    {
        slotIndex = index;
        parentUI = parent;

        saveButton.onClick.AddListener(() => parentUI.SaveSlot(slotIndex));
        loadButton.onClick.AddListener(() => parentUI.LoadSlot(slotIndex));
        deleteButton.onClick.AddListener(() => parentUI.DeleteSlot(slotIndex));
    }

    public void UpdateInfo(string info, Texture2D thumbnail)
    {
        infoText.text = info;

        if (thumbnail != null)
            thumbnailImage.texture = thumbnail;
        else
            thumbnailImage.texture = null;
    }
}