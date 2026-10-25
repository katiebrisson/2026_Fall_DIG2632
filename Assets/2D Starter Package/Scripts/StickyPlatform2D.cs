// Unity Starter Package - Version 3
// University of Florida's Digital Worlds Institute
// Written by Logan Kemper

using System.Collections.Generic;
using UnityEngine;

namespace DigitalWorlds.StarterPackage2D
{
    /// <summary>
    /// Add to a moving platform to make GameObjects stick to its surface.
    /// Supports multiple objects sticking at the same time (e.g. player and enemy together).
    /// </summary>
    public class StickyPlatform2D : MonoBehaviour
    {
        // Track every object currently on the platform, each with its own offset
        private readonly Dictionary<Transform, Vector3> targets = new();

        private void OnTriggerStay2D(Collider2D collision)
        {
            Transform t = collision.gameObject.transform;

            // Store or refresh this object's offset from the platform
            targets[t] = t.position - transform.position;
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            Transform t = collision.gameObject.transform;

            // Remove this object when it leaves the platform
            if (targets.ContainsKey(t))
            {
                targets.Remove(t);
            }
        }

        // LateUpdate() is called after Update()
        // This is done so that the platform moves the targets after any other action is taken by them
        private void LateUpdate()
        {
            // Move every object currently on the platform
            foreach (KeyValuePair<Transform, Vector3> pair in targets)
            {
                if (pair.Key != null)
                {
                    pair.Key.position = transform.position + pair.Value;
                }
            }
        }
    }
}
