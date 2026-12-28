using UnityEngine;

[System.Serializable]

public class ChestItem
{
    public AItemSO item;
    public int amount;
}

public class AStorageChest : MonoBehaviour, IInteractable
{
    public int chestSize = 15;
    public ChestItem[] storedItems;

    private static GameObject chestUI;
    private static ASlot[] slots;

    private bool isOpen;

    private void Awake()
{
    storedItems = new ChestItem[chestSize];

    for (int i = 0; i < chestSize; i++)
    {
        storedItems[i] = new ChestItem();
    }
}

private void Start()
{
    if (AInventory.instance == null)
    {
        Debug.LogError("AInventory instance is NULL!");
        return;
    }

    if (AInventory.instance.chestUI == null)
    {
        Debug.LogError("Chest UI is not assigned in AInventory!");
        return;
    }

    chestUI = AInventory.instance.chestUI.gameObject;

    slots = chestUI.GetComponentsInChildren<ASlot>(true);

    chestUI.SetActive(false);

    Debug.Log("Chest initialized successfully!");
}

    public void Interact()
    {
        if (!isOpen)
            OpenChest();
        else
            CloseChest();
    }

    void OpenChest()
    {
        Debug.Log("Opening chest!");

        AInventory.instance.container.SetActive(true);

        isOpen = true;

        chestUI.SetActive(true);

        for (int i = 0; i < slots.Length; i++)
        {
            var data = storedItems[i];

            if (data.item != null)
                slots[i].SetItem(data.item, data.amount);
            else
                slots[i].ClearSlot();
        }
    }


    public void CloseChest()
    {
        if (!isOpen) return;

        isOpen = false;

        for(int i = 0; i < slots.Length; i++)
        {
            if (slots[i].HasItem())
            {
                storedItems[i].item = slots[i].GetItem();
                storedItems[i].amount = slots[i].GetAmount();
            }
            else
            {
                storedItems[i].item = null;
                storedItems[i].amount = 0;
            }
        }

        chestUI.SetActive(false);
    }
}
