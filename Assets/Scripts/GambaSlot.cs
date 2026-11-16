using UnityEngine;

public class GambaSlot : MonoBehaviour
{
    [SerializeField] private SpriteRenderer star_renderer;

    private GameObject the;

    public void SetStuff(GameObject o, Sprite s)
    {
        if(the) Destroy(the);
        the = o;
        star_renderer.sprite = s;
        o.transform.parent = transform;
        o.transform.position = transform.position;
    }
}
