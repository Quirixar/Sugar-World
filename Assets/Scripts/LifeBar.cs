/*using UnityEngine;
using UnityEngine.UI;
public class LifeBar : MonoBehaviour



{

    public static LifeBar instance {  get; private set; }
    public Image mask;
    float Osize;

    private void Awake()
    {
        instance = this;

    }





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Osize = mask.rectTransform.rect.width;



    }

    public void setValue(float value)
    {
        mask.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Osize * value)

    }
    
}*/
