using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GPCommon
{
    public interface IMaterialProperties
    {
        bool CheckMaterial(IMaterialProperties other);
        Material MakeMaterial(string matName);
        IMaterialProperties FillWithMaterial(Material material);

        bool UsePropertyBlock();
        void UpdatePropertyBlock(MaterialPropertyBlock block);
    }

    public class MaterialPool
    {
        public int Count => _materials.Count;

        private readonly Dictionary<IMaterialProperties, Material> _materials;

        private MaterialPropertyBlock _block;

        public MaterialPool()
        {
            _block = new MaterialPropertyBlock();
            _materials = new Dictionary<IMaterialProperties, Material>();
        }

        public void Apply(Renderer render, IMaterialProperties properties)
        {
            var mat = GetMaterial(properties);

            render.material = mat;

            if (properties.UsePropertyBlock())
            {
                properties.UpdatePropertyBlock(_block);
                render.SetPropertyBlock(_block);
            }
        }

        public void Apply(Graphic graphic, IMaterialProperties properties)
        {
            var mat = GetMaterial(properties);
            graphic.material = mat;

            if (properties.UsePropertyBlock())
            {
                throw new NotImplementedException();
            }
        }

        private Material GetMaterial(IMaterialProperties properties)
        {
            foreach (var k in _materials.Keys)
            {
                if (k.CheckMaterial(properties) && _materials[k] != null)
                    return _materials[k];
            }

            var material = properties.MakeMaterial($"MatPool_{Count}");

            _materials.Add(properties, material);

            return material;
        }

        public void Clear()
        {
            _materials.Values.ToList().ForEach(Object.DestroyImmediate);
            _materials.Clear();
        }
    }
}