using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using FrostySdk.Ebx;
using LevelEditorPlugin.Editors;
using System.Numerics;
using Vortice.Mathematics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Entities
{
    [EntityBinding(DataType = "SpatialReferenceObjectData")]
    public class SpatialReferenceObject : ReferenceObject
    {
        public new dynamic Data => data;
        protected Entity RootEntity => (entities.Count > 0) ? entities[0] : null;

        public SpatialReferenceObject(dynamic inData, Entity inParent, EntityWorld inWorld)
            : base((object)inData, inParent, inWorld)
        {
        }

        public SpatialReferenceObject(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
        }

        protected override void SpawnEntities()
        {
            base.SpawnEntities();
            SpawnComponents();
        }

        protected virtual void SpawnComponents()
        {
            if (Blueprint != null)
            {
                if (Parent == null || RootEntity is IAllowComponentsInLevel)
                {

                    if (RootEntity is IComponentEntity)
                    {
                        IComponentEntity componentEntity = RootEntity as IComponentEntity;
                        componentEntity.SpawnComponents();
                    }
                }
            }
        }

        public Layers.SceneLayer GetLayer()
        {
            if (blueprint == null)
                return null;

            string layerName = Path.GetFileName(blueprint.Name);
            Layers.SceneLayer layer = new Layers.SceneLayer(this, layerName, new Color4(0.0f, 0.5f, 0.0f, 1.0f));

            foreach (Entity entity in entities)
            {
                if (entity is ILayerEntity)
                {
                    ILayerEntity entityLayer = entity as ILayerEntity;
                    Layers.SceneLayer childLayer = entityLayer.GetLayer();
                    if (childLayer != null)
                        layer.ChildLayers.Add(childLayer);
                }
                else
                {
                    layer.AddEntity(entity);
                    entity.SetOwner(entity);
                }
            }
            return layer;
        }
    }
}
