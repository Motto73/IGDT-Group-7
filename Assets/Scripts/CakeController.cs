using System;
using System.Collections.Generic;
using UnityEngine;

public class CakeController : MonoBehaviour
{
    //public static CakeController Instance { get; private set; }


    /// <summary>
    /// Children under the cake
    /// </summary>
    private List<GameObject> pieces = new List<GameObject>();

    private bool tryAssignAgain = false;

    private float maxObjHP;

    private void Start()
    {
        Transform[] children = GetComponentsInChildren<Transform>();
        foreach (var child in children)
        {
            if (child == gameObject.transform)
            {
                continue;
            }
            else
            {
                pieces.Add(child.gameObject);
            }
        }
        Debug.Log("Cake pieces count: " + pieces.Count);
    }

    public bool AssignPieceHealths(float maxHealth)
    {
        maxObjHP = maxHealth;
        try
        {
            if (pieces.Count > 0)
            {
                tryAssignAgain = false;
                for (int i = 0; i < transform.childCount; i++)
                {
                    int childCount = transform.childCount;
                    GameObject child = transform.GetChild(i).gameObject;
                    if (pieces.Contains(child))
                    {
                        //pieces[child] = maxHealth / childCount;
                    }
                    else
                    {
                        Debug.Log("Something went wrong with cake piece assignment");
                    }

                }
                return true;
            }
        }
        catch (NullReferenceException)
        {
            Debug.Log("Cake pieces have not been found yet");
            tryAssignAgain = true;
            return false;
        }
        return false;
    }

    private bool UpdatePieceHealth(GameObject piece, float damage)
    {

        //if (pieces[piece] >= damage)
        //{
        //    pieces[piece] -= damage;
        //    return true;
        //}
        //else if (piece.activeInHierarchy == true)
        //{
        //    pieces[piece] = 0;
        //    return false;
        //}
        //else return false;
        return false;
    }

    private void DeactivatePiece(GameObject obj)
    {
        Debug.Log("Cake piece has been eaten!");
        obj.SetActive(false);
        //pieces.Remove(obj);
    }
    


    public void UpdateState(float damage, float health, float maxHealth)
    {
        bool removePiece = false;
        bool initAgain = false;
        float normalizedHealth = Mathf.Clamp01(health / maxHealth);
        float count = pieces.Count * normalizedHealth;
        GameObject objToRemove = null;

        for (int i = 0; i < pieces.Count; i++)
        {
            if (i >= count)
            {
                DeactivatePiece(pieces[i]);
                ////initAgain = false;
                //removePiece = !UpdatePieceHealth(piece.Key, damage);

                //if (removePiece == true)
                //{
                //    objToRemove = piece.Key;
                //}
                
            }
            //else
            //{
            //    initAgain = true;
            //    Debug.Log($"Piece {piece.Key.name} for some reason has {piece.Value} health");
            //    continue;
            //}
        }

        //if (initAgain == true)
        //{
        //    AssignPieceHealths(maxObjHP);
        //}

        //if (objToRemove != null)
        //{
        //    DeactivatePiece(objToRemove);
        //}
    }

    public bool EatFirstPiece(float damage)
    {
        //bool removePiece = false;

        //GameObject firstChild = transform.GetChild(0).gameObject;
        //if (pieces.ContainsKey(firstChild))
        //{
        //    removePiece = !UpdatePieceHealth(firstChild, damage);
        //    if (removePiece == true)
        //    {
        //        DeactivatePiece(firstChild);
        //        return false;
        //    }
        //    return true;
        //}
        //else
        //{
        //    return false;
        //}
        return false;

    }

    private void Update()
    {
        //if (tryAssignAgain == true) 
        //{
        //    Debug.Log("Trying cake assignment again");
        //    bool success = AssignPieceHealths(maxObjHP);
        //    if (success == true)
        //    {
        //        tryAssignAgain = false;
        //    }
        //    else
        //    {
        //        tryAssignAgain = true;
        //    }
        //}
    }

}
