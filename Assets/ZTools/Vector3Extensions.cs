using UnityEngine;

namespace Tower.Game.Scripts.Utility {
    public static class Vector3Extensions
    {
        public static Vector3 With(this Vector3 vector, float? x = null, float? y = null, float? z = null) {
            return new Vector3(x ?? vector.x, y ?? vector.y, z ?? vector.z);
        }

        public static Vector3 Add(this Vector3 vector, float? x = null, float? y = null, float? z = null) {
            return new Vector3(vector.x + (x ?? 0), vector.y + (y ?? 0), vector.z + (y ?? 0));
        }
    }
}