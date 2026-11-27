using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

/// <summary>
/// A simple script to group up nodes and visualize them in editor
/// </summary>
//[ExecuteAlways]
public class PathnodesVisualizer : MonoBehaviour
{
    public Transform GUISpot;
    public RectTransform ObjGUI;
    public TextMeshProUGUI ObjHPText;
    public PathnodesVisualizer Next;
    public GameObject RollerPrefab;
    public GameObject Objective;
    public float ObjectiveHealth = 1000;
    public bool IsFinal;
    public bool TriggerBreak = false;
    public bool ShrinkObjective = false;

    private Vector3 scale;
    private float maxHP;

    private GameObject roller;

    [HideInInspector] public List<PhysicsEnemy> doomed = new List<PhysicsEnemy>();
    [HideInInspector] public bool killed = false;
    float doomTimer = 0;
    bool finished = false;

    //Cake script
    CakeController cakeScript;

    private void Start()
    {
        maxHP = ObjectiveHealth;
        scale = transform.localScale;

        if (Objective != null)
        {
            if (Objective.TryGetComponent<CakeController>(out cakeScript))
            {
                cakeScript.AssignPieceHealths(maxHP);
            }
        }
    }

    private void FixedUpdate()
    {
        if(finished) return;

        if (killed)
        {
            doomTimer += Time.fixedDeltaTime;
            var nodes = GetNodes();
            foreach(var e  in doomed)
            {
                if (e != null && !e.IsDead)
                {
                    if (e.GetProgress() > (nodes.Length - 1 - doomTimer))
                    {
                        e.Kill();
                    }
                }
            }
            if (roller)
            {
                var index = nodes.Length - 1 - Mathf.CeilToInt(doomTimer);
                if(index < 0)
                    index = 0;
                var n = nodes[index];
                if(index < nodes.Length - 1)
                {
                    var n2 = nodes[index + 1];
                    var dir = n2 - n;
                    n += dir * (1f - doomTimer % 1f);
                }
                roller.transform.position = n;
                if (doomTimer > nodes.Length - 1)
                {
                    finished = true;
                    Destroy(roller);
                }
            }
        }
    }

    void LateUpdate()
    {
        if (!GUISpot) return;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(GUISpot.position);

        bool visible = screenPos.z > 0 &&
                       screenPos.x >= 0 && screenPos.x <= Screen.width &&
                       screenPos.y >= 0 && screenPos.y <= Screen.height;

        visible = visible && GameManager.Singleton.ActivePath == this;

        ObjGUI.gameObject.SetActive(visible && !finished);

        if (visible)
            ObjGUI.position = screenPos;

        ObjHPText.text = $"{(int)ObjectiveHealth} / {(int)maxHP} HP";
    }

    public Vector3[] GetNodes()
    {
        var children = GetComponentsInChildren<Transform>();
        var vec = new Vector3[children.Length - 1];
        for (int i = 1; i < children.Length; i++)
            vec[i - 1] = children[i].position;
        return vec;
    }

    private void OnDrawGizmos()
    {
        if (Selection.activeGameObject != null && (Selection.activeGameObject == gameObject || Selection.activeGameObject.transform.parent == transform))
        {
            Gizmos.color = Color.red;
            var vecs = GetNodes();
            for (int i = 0; i < vecs.Length - 1; i++)
            {
                Gizmos.DrawLine(vecs[i], vecs[i + 1]);
            }
        }
    }

    public void DealDamage(float dmg)
    {
        ObjectiveHealth -= dmg;
        if (cakeScript)
        {
            cakeScript.UpdateState(dmg, ObjectiveHealth, maxHP);
        }
        else
        {
            Debug.Log("Something went wrong with cake script");
        }
        if (ShrinkObjective)
            Objective.transform.localScale = Mathf.InverseLerp(0, maxHP, ObjectiveHealth) * scale;
    }



    [ContextMenu("KILL!!!")]
    public void Kill()
    {
        if(killed) return;

        foreach(var e in GameManager.Singleton.GetEnemies())
        {
            if(e.Nodes == this)
            {
                //e.Kill();
                doomed.Add(e);
            }
        }
        killed = true;
        if (RollerPrefab)
        {
            roller = Instantiate(RollerPrefab, GameManager.Singleton.transform);
            roller.transform.position = Objective.transform.position;
        }
        if (TriggerBreak)
            Objective.GetComponentInChildren<Animator>().SetTrigger("Break");
    }

}
