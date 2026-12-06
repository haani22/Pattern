using UnityEngine;
using TMPro;

[System.Serializable]
public class SkinData
{
    public string skinName;
    public int price;
    public Sprite[] sprites;
    public float flapForce = 7f;
    public float gravityScale = 2f;
    public TextMeshProUGUI buttonText;
    public Color trailColor = Color.white;
}

public class ShopManager : MonoBehaviour
{
    public SkinData[] skins;
    public GameManager gameManager;
    public PlayerFlap playerFlap;
    public WingFlap wingFlap;
    public Rigidbody2D playerRb;
    public ParticleSystem thrusterTrail;
    private int equippedIndex = 0;

    void Start()
    {
        PlayerPrefs.SetInt("SkinUnlocked_0", 1);
        equippedIndex = PlayerPrefs.GetInt("EquippedSkin", 0);

        ApplySkin(equippedIndex);
        UpdateShopUI();
    }

    public void SelectSkin(int index)
    {
        if (index < 0 || index >= skins.Length) return;

        bool isUnlocked = PlayerPrefs.GetInt("SkinUnlocked_" + index, 0) == 1;

        if (isUnlocked)
        {
            EquipSkin(index);
            SFXManager.Instance.PlayButton();
        }
        else if (gameManager.SpendCoins(skins[index].price))
        {PlayerPrefs.SetInt("SkinUnlocked_" + index, 1);
        PlayerPrefs.Save();
        EquipSkin(index);
        SFXManager.Instance.PlayBuy();
        }
    }

    void EquipSkin(int index)
    {
        equippedIndex = index;
        PlayerPrefs.SetInt("EquippedSkin", index);
        PlayerPrefs.Save();

        ApplySkin(index);
        UpdateShopUI();
    }

    void ApplySkin(int index)
    {
        SkinData skin = skins[index];

        wingFlap.SetSkinSprites(skin.sprites);
        playerFlap.flapForce = skin.flapForce;
        playerRb.gravityScale = skin.gravityScale;
        if (thrusterTrail != null)
        {
            var main = thrusterTrail.main;
            main.startColor = skin.trailColor;
        }    
    }

    void UpdateShopUI()
    {
        for (int i = 0; i < skins.Length; i++)
        {
            bool isUnlocked = PlayerPrefs.GetInt("SkinUnlocked_" + i, 0) == 1;

            if (i == equippedIndex)
            {
                skins[i].buttonText.text = "EQUIPPED";
            }
            else if (isUnlocked)
            {
                skins[i].buttonText.text = "EQUIP";
            }
            else
            {
                skins[i].buttonText.text = skins[i].price.ToString();
            }
        }
    }
}