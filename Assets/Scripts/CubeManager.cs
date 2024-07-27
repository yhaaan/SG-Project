using UnityEngine;
using UnityEngine.UI;



public class CubeManager : MonoBehaviour
{
    [Header("Current View Set")] 
    public GameObject cubeViewUi;
    public ElementTypes currentElementTypes;
    public ItemGrades currentItemGrades = ItemGrades.노말;
    
    public GameObject cubeSlots;
    [SerializeField]
    private CubeSlot[] cubeSlot;
    
    public Sprite[] elementSprites;
    public Text elementText;
    public Image elementImage;
    
    private void Awake()
    {
        cubeSlot = cubeSlots.GetComponentsInChildren<CubeSlot>();
    }
    
    private void Start()
    {
        cubeViewUi.SetActive(false);
    }
    public void FriggView()
    {
        elementText.text = "프리그의 축복";
        elementText.GetComponents<Outline>()[0].effectColor = new Color(132f/255f, 109f/255f, 67f/255f);
        elementText.GetComponents<Outline>()[1].effectColor = new Color(132f/255f, 109f/255f, 67f/255f);
        elementImage.sprite = elementSprites[0];
        SetSlotType(ElementTypes.Frigg);
        if(!cubeViewUi.activeSelf)
            cubeViewUi.SetActive(true);
    }
    
    public void NannaView()
    {
        elementText.text = "난나의 축복";
        elementText.GetComponents<Outline>()[0].effectColor = new Color(91f/255f, 127f/255f, 70f/255f);
        elementText.GetComponents<Outline>()[1].effectColor = new Color(91f/255f, 127f/255f, 70f/255f);
        elementImage.sprite = elementSprites[1];
        SetSlotType(ElementTypes.Nanna);
        if(!cubeViewUi.activeSelf)
            cubeViewUi.SetActive(true);
    }
    
    public void NjordView()
    {
        elementText.text = "요르드의 축복";
        elementText.GetComponents<Outline>()[0].effectColor = new Color(54f/255f, 76f/255f, 141f/255f);
        elementText.GetComponents<Outline>()[1].effectColor = new Color(54f/255f, 76f/255f, 141f/255f);
        elementImage.sprite = elementSprites[2];
        SetSlotType(ElementTypes.Njord);
        if(!cubeViewUi.activeSelf)
            cubeViewUi.SetActive(true);
        
    }
    
    public void NormalView()
    {
        SetSlotGrade(ItemGrades.노말);
    }
    public void RareView()
    {
        SetSlotGrade(ItemGrades.레어);
    }
    public void EpicView()
    {
        SetSlotGrade(ItemGrades.에픽);
    }
    public void UniqueView()
    {
        SetSlotGrade(ItemGrades.유니크);
    }
    public void LegendaryView()
    {
        SetSlotGrade(ItemGrades.레전더리);
    }

    public void SetSlotType(ElementTypes elementType)
    {
        currentElementTypes = elementType;
        int i = 0;
        foreach (ItemData item in ItemManager.instance.itemDic[elementType][currentItemGrades])
        {
            cubeSlot[i].SetSlot(item);
            i++;
        }
        
    }
    public void SetSlotGrade(ItemGrades itemGrade)
    {
        currentItemGrades = itemGrade;
        int i = 0;
        foreach (ItemData item in ItemManager.instance.itemDic[currentElementTypes][itemGrade])
        {
            cubeSlot[i].SetSlot(item);
            i++;
        }
    }
}
