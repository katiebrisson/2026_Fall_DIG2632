// Unity Starter Package - Version 3
// University of Florida's Digital Worlds Institute
// Written by Logan Kemper

using System.Collections.Generic;
using UnityEngine;

namespace DigitalWorlds.StarterPackage2D
{
    /// <summary>
    /// Makes any object that enters this platform's trigger move along with it.
    /// Supports multiple objects at once (for example the player and an enemy),
    /// and works with any collider shape.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class StickyPlatform2D : MonoBehaviour
    {
        // Holds the exact collider that entered along with its offset from this platform,
        // so the overlap safety check in LateUpdate works with any collider shape.
        private class Stuck
        {
            public Collider2D collider;
            public Vector3 offset;
        }

        // Every active sticky platform, so a respawning object can detach from all of them at once.
        private static readonly List<StickyPlatform2D> allPlatforms = new();

        private readonly Dictionary<Transform, Stuck> targets = new();

        // Objects that were explicitly released (for example on respawn) and should not
        // re-stick until they physically leave and re-enter the trigger.
        private readonly HashSet<Transform> ignored = new();

        private Collider2D platformCollider;

        private void Awake()
        {
            platformCollider = GetComponent<Collider2D>();
        }

        private void OnEnable()
        {
            allPlatforms.Add(this);
        }

        private void OnDisable()
        {
            allPlatforms.Remove(this);
        }

        /// <summary>
        /// Detaches the given transform from every sticky platform in the scene.
        /// Call this the instant an object is teleported (for example on respawn),
        /// because OnTriggerExit2D does not reliably fire on an instant move.
        /// </summary>
        public static void ReleaseFromAll(Transform t)
        {
            foreach (StickyPlatform2D platform in allPlatforms)
            {
                platform.targets.Remove(t);
                platform.ignored.Add(t);
            }
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
            Transform t = collision.transform;

            // Skip objects that were just released. They stay ignored until they leave the trigger.
            if (ignored.Contains(t))
            {
                return;
            }

            if (!targets.TryGetValue(t, out Stuck stuck))
            {
                stuck = new Stuck { collider = collision };
                targets[t] = stuck;
            }

            stuck.offset = t.position - transform.position;
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            Transform t = collision.transform;
            targets.Remove(t);

            // Once the object has actually left the trigger, allow it to stick again next time.
            ignored.Remove(t);
        }

        private void LateUpdate()
        {
            // LateUpdate runs after the platform has moved, so the stuck objects follow its final position.
            List<Transform> dropped = null;

            foreach (KeyValuePair<Transform, Stuck> pair in targets)
            {
                Transform t = pair.Key;
                Stuck stuck = pair.Value;

                if (t == null || stuck.collider == null)
                {
                    dropped ??= new List<Transform>();
                    dropped.Add(t);
                    continue;
                }

                // Safety net: if the object is no longer actually overlapping this platform,
                // let it go. This catches cases where OnTriggerExit2D never fired.
                if (!platformCollider.Distance(stuck.collider).isOverlapped)
                {
                    dropped ??= new List<Transform>();
                    dropped.Add(t);
                    continue;
                }

                t.position = transform.position + stuck.offset;
            }

            if (dropped != null)
            {
                foreach (Transform t in dropped)
                {
                    targets.Remove(t);
                }
            }
        }
    }
}
