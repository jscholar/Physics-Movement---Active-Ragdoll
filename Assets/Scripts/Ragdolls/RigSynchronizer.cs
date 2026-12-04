using System.Collections.Generic;
using UnityEngine;

public class RigSynchronizer : MonoBehaviour
{
    [SerializeField]
    private Transform sourceRigRoot;

    [SerializeField]
    private List<Transform> synchronizedRigs = new List<Transform>();


    private Dictionary<string, Transform> sourceTransformMap = new Dictionary<string, Transform>();
    private Dictionary<string, List<Transform>> targetTransformMap = new Dictionary<string, List<Transform>>();

    void Start()
    {
        GetSynchronizedTransforms();

        Debug.Log("RigSynchronizer started");
        Debug.Log("Sanity Check, Number of Transforms Found: " + sourceTransformMap.Count.ToString());
    }

    private void GetSynchronizedTransforms()
    {
        // The root has a different name, so we do it manually
        sourceTransformMap.Add("root", sourceRigRoot);
        targetTransformMap.Add("root", synchronizedRigs);

        DepthFirstRecurse("", sourceRigRoot);
    }

    private void DepthFirstRecurse(string path, Transform sourceTransform)
    {
        for (int i = 0; i < sourceTransform.childCount; i++) {
            var child = sourceTransform.GetChild(i);

            foreach (var syncedRig in synchronizedRigs) {
                Transform syncedTransform = syncedRig.Find(path + child.name);
                if (syncedTransform != null) {
                    if (!sourceTransformMap.ContainsKey(child.name)) {
                        sourceTransformMap.Add(child.name, child);
                    }

                    if (!targetTransformMap.ContainsKey(child.name)) {
                        targetTransformMap.Add(child.name, new List<Transform>());
                    }

                    targetTransformMap.TryGetValue(child.name, out var syncedTransformList);
                    syncedTransformList.Add(syncedTransform);
                }
            }
            DepthFirstRecurse(path + child.name + "/", child);
        }
    }

    // Update is called once per frame
    void Update()
    {
        syncTransforms();
    }

    // How to enforce identical hierarchy structures between rigs?
    

    // Approach 1.
    // Copy Position and Rotation values for each Transform in the synchronized rigs
    private void syncTransforms()
    {
        foreach (var ( name, source ) in sourceTransformMap) {
            foreach (var synced in targetTransformMap[name]) {
                synced.position = source.position;
                synced.rotation = source.rotation;
            }
        }
    }
}
