using UnityEngine;
using UnityEngine.UI;
public class CubeManager : MonoBehaviour
{
    public Sprite[] elementSprites;
    public Text elementText;
    public Image elementImage;
    
    
    
    
    public void FriggView()
    {
        elementText.text = "프리그의 축복";
        elementText.GetComponents<Outline>()[0].effectColor = new Color(132f/255f, 109f/255f, 67f/255f);
        elementText.GetComponents<Outline>()[1].effectColor = new Color(132f/255f, 109f/255f, 67f/255f);
        elementImage.sprite = elementSprites[0];
    }
    
    public void NannaView()
    {
        elementText.text = "난나의 축복";
        elementText.GetComponents<Outline>()[0].effectColor = new Color(91f/255f, 127f/255f, 70f/255f);
        elementText.GetComponents<Outline>()[1].effectColor = new Color(91f/255f, 127f/255f, 70f/255f);
        elementImage.sprite = elementSprites[1];
    }
    
    public void NjordView()
    {
        elementText.text = "요르드의 축복";
        elementText.GetComponents<Outline>()[0].effectColor = new Color(54f/255f, 76f/255f, 141f/255f);
        elementText.GetComponents<Outline>()[1].effectColor = new Color(54f/255f, 76f/255f, 141f/255f);
        elementImage.sprite = elementSprites[2];
    }
}
