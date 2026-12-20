using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.U2D;

public class InventorySpriteController : MonoBehaviour
{
    SpriteAtlasCache itemSprites;

    public GameObject displayPrefab;
    public void AssignAtlas()
    {
        itemSprites = new SpriteAtlasCache(GameManager.instance.itemAtlas);
    }
    public void Init()
    {
        InventoryManager.SetInventoryUpdateCallback(OnInventoryUpdate);
    }

    public void OnInventoryUpdate(Inventory inventory)
    {
        GameObject obj;
        SpriteRenderer renderer;

        Destroy(inventory.inventoryObject);

        if (inventory.item == null)
        {
            return;
        }

        InventoryOwnerType type = inventory.owner.GetOwnerType();

        if (type == InventoryOwnerType.TILE)
        {
            obj = Instantiate(displayPrefab, transform);

            // Keeps the prefab's offset, as it had when parented to the tile's object
            obj.transform.position = new Vector3(inventory.owner.x, inventory.owner.y, 0) + displayPrefab.transform.localPosition;
        }
        else
        {
            obj = Instantiate(displayPrefab, inventory.owner.gameObj.transform);
        }

        renderer = obj.GetComponent<SpriteRenderer>();
        inventory.inventoryObject = obj;

        obj.name = inventory.item.type + " " + inventory.stackSize;

        renderer.sprite = itemSprites.GetSprite(inventory.item.type.ToString());

        renderer.sortingLayerName = "Foreground";

        switch (type)
        {
            case InventoryOwnerType.TILE:

                obj.GetComponentInChildren<TextMeshProUGUI>().text = inventory.stackSize.ToString();
                obj.GetComponentInChildren<Canvas>().sortingLayerName = "WorldText";
                break;
            case InventoryOwnerType.CHARACTER:
                obj.GetComponentInChildren<TextMeshProUGUI>().text = "";
                break;
        }
    }
}
