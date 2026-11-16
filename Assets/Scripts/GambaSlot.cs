using UnityEngine;

public class GambaSlot : MonoBehaviour
{
    [SerializeField] private SpriteRenderer star_renderer;

    public GameObject the;

    public GambaScene.Rarity rarity;

    public void SetStuff(GameObject o, Sprite s, GambaScene.Rarity rar)
    {
        if(the) Destroy(the);
        the = o;
        star_renderer.sprite = s;
        o.transform.parent = transform;
        o.transform.position = transform.position;
        rarity = rar;
    }
}
