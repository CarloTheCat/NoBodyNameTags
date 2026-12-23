using System.Collections.Generic;
using BepInEx;
using UnityEngine;

namespace NoBodyNametags
{
    [BepInDependency("tonimacaroni.computerinterface", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin("com.custom.nobodynametags", "NoBodyNametags", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private readonly List<GameObject> cachedTags = new List<GameObject>();
        private int lastRigCount = -1;

        private void OnEnable()
        {
            lastRigCount = -1;
            InvokeRepeating(nameof(RefreshCache), 0.1f, 2f);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(RefreshCache));
            foreach (var tag in cachedTags)
            {
                if (tag != null)
                {
                    tag.SetActive(true);
                }
            }
            cachedTags.Clear();
            lastRigCount = -1;
        }

        private void RefreshCache()
        {
            var rigs = Object.FindObjectsByType<VRRig>(FindObjectsSortMode.None);
            if (rigs.Length != lastRigCount)
            {
                lastRigCount = rigs.Length;
                cachedTags.Clear();
                foreach (var rig in rigs)
                {
                    foreach (var tr in rig.GetComponentsInChildren<Transform>(true))
                    {
                        if (tr.name == "body_AnchorFrontRight_NameTag" || tr.name == "Scaling Text Name")
                        {
                            cachedTags.Add(tr.gameObject);
                        }
                    }
                }
            }

            for (int i = cachedTags.Count - 1; i >= 0; i--)
            {
                if (cachedTags[i] == null)
                {
                    cachedTags.RemoveAt(i);
                }
                else if (cachedTags[i].activeSelf)
                {
                    cachedTags[i].SetActive(false);
                }
            }
        }
    }
}
