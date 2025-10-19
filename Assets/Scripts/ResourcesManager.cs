using UnityEngine;

public class ResourcesManager : MonoBehaviour
{
    #region Singleton

    public static ResourcesManager instance;

    private void Awake()
    {
        if (instance)
        {
            Debug.LogWarning("Instance already exists!");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    #endregion

    public LayerMask dropPlacementObstacleMask;
    public float shaderCurvature;

    public Entity holePrefab;
    public Entity logsEntity;
    public BuriedEntity buriedEntityPrefab;

    [Header("------ Inventory Items -----")]
    public ResourceBank inventoryItemBank;
    public InventoryItem moneyItem;

	[Header("------ UI Prefabs -----")]
    public WorldUIText worldUITextPrefab;
    public WorldUIImage worldUIImagePrefab;
    public EquipmentWheel equipmentWheelPrefab;
    public EquipmentWheelItem equipmentWheelItemPrefab;
    public ItemUI itemUIPrefab;
    public QuestItemUI questItemUIPrefab;
}
