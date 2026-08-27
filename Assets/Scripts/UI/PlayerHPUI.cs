using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PlayerHPUI : MonoBehaviour
{
    public UnityEngine.UI.Image HPImage;
    public Text HPText;
    public UnityEngine.UI.Slider HPSlider;

    private Animator anim;


    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HPText.text = Player.Instance.HP.ToString() + "/" + Player.Instance.MaxHP.ToString();
        HPSlider.value = Player.Instance.HP / Player.Instance.MaxHP;

        if (HPSlider.value >= 0.5)
        {
            HPImage.color = Color.green;
            anim.SetBool("IsHalf", false);
        }
        else
        {
            HPImage.color = Color.red;
            anim.SetBool("IsHalf", true);
        }
    }
}
