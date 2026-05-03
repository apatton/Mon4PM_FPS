using UnityEngine;

// requirements for something to be used as an item
public interface IItem
{
    string DisplayName { get; }
    Sprite UISprite { get; }
}

public class ItemType : ScriptableObject, IItem
{
    // variables
    public string displayName = "New Item";
    public Sprite uiSprite;

    // IItem interface methods
    public string DisplayName => displayName;
    public Sprite UISprite => uiSprite;


}
