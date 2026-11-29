using UnityEngine;

// dados de um item guardados em um asset (Create > Jogo > Item), separados da logica
[CreateAssetMenu(fileName = "NovoItem", menuName = "Jogo/Item")]
public class ItemData : ScriptableObject
{
    public string id = "item";
    public string displayName = "Item";
    [TextArea] public string description;
    public Sprite icon;
    public bool stackable = true;
    public int maxStack = 99;
}
