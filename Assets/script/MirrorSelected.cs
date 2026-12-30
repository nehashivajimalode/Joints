using UnityEditor;
using UnityEngine;

public static class MirrorSelected
{
    const float middleX = 0f; // your middle X from earlier

    [MenuItem("Tools/Mirror Selected")]
    static void Mirror()
    {
        Unsupported.DuplicateGameObjectsUsingPasteboard();

        foreach (Transform t in Selection.transforms)
        {
            Undo.RecordObject(t, "Mirror");
            Vector3 p = t.position;
            p.x = 2 * middleX - p.x;
            Quaternion r = t.rotation;
            t.SetPositionAndRotation(p, new Quaternion(r.x, -r.y, -r.z, r.w));

            foreach (HingeJoint h in t.GetComponentsInChildren<HingeJoint>())
            {
                Undo.RecordObject(h, "Mirror");
                h.anchor = Vector3.Scale(h.anchor, new Vector3(-1, 1, 1));
                h.axis = Vector3.Scale(h.axis, new Vector3(1, -1, -1));
            }
        }
    }
}