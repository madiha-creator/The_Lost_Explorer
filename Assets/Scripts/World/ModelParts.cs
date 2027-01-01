using UnityEngine;

namespace LostExplorer
{
    /// <summary>Finds and measures the parts of a model. It also works when the model is switched off.</summary>
    public static class ModelParts
    {
        /// <summary>Null, and a clear error, when the part is not there.</summary>
        public static GameObject Find(GameObject model, string partName)
        {
            if (model == null) return null; // The missing model has its own error.
            foreach (Transform part in model.GetComponentsInChildren<Transform>(true))
                if (ModelNames.IsSame(part.name, partName)) return part.gameObject;
            Debug.LogError("[World] The model \"" + model.name + "\" has no part named \"" + partName
                + "\". Check the FBX file of this model.", model);
            return null;
        }

        /// <summary>The place of this object on the ground. Null, and a clear error, when it has no mesh.</summary>
        public static WorldPlace Measure(GameObject part, WorldTarget target, string symbol = "")
        {
            float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
            // The mesh and not the renderer, because a renderer that was never on has no size.
            foreach (MeshFilter filter in part.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null) continue;
                Bounds box = filter.sharedMesh.bounds;
                for (int corner = 0; corner < 8; corner++)
                {
                    Vector3 side = new Vector3((corner & 1) * 2 - 1, (corner & 2) - 1, (corner & 4) / 2 - 1);
                    Vector3 point = filter.transform.TransformPoint(box.center + Vector3.Scale(box.extents, side));
                    minX = Mathf.Min(minX, point.x);
                    maxX = Mathf.Max(maxX, point.x);
                    minZ = Mathf.Min(minZ, point.z);
                    maxZ = Mathf.Max(maxZ, point.z);
                }
            }
            if (minX <= maxX) return new WorldPlace(target, symbol, minX, maxX, minZ, maxZ);
            Debug.LogError("[World] The model \"" + part.name + "\" has no mesh, so E cannot work there.", part);
            return null;
        }
    }
}
