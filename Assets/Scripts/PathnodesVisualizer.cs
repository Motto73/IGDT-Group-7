using UnityEditor;
using UnityEngine;

/// <summary>
/// A simple script to group up nodes and visualize them in editor
/// </summary>
[ExecuteAlways]
public class PathnodesVisualizer : MonoBehaviour
{
    public GameObject Objective;
    public bool IsFinal;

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
}
