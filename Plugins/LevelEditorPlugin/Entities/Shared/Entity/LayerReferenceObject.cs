using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Entities
{
    [ExcludeGames(GW1 = true)]
    [EntityBinding(DataType = "LayerReferenceObjectData")]
    public class LayerReferenceObject : ReferenceObject, ILayerEntity
    {
        public new dynamic Data => data;
        public new Assets.Layer Blueprint => blueprint as Assets.Layer;

        public LayerReferenceObject(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
        }

        public override void AddEntity(Entity inEntity)
        {
            inEntity.SetParent(this);
            Blueprint.Data.Objects.Add(new FrostySdk.Ebx.PointerRef(inEntity.GetRawData()));
        }
        
        public Layers.SceneLayer GetLayer()
        {
            if (blueprint == null)
                return null;

            //if (IsLogicLayer)
            //    return null;

            string layerName = $"{Path.GetFileName(blueprint.Name)}";
            Layers.SceneLayer layer = new Layers.SceneLayer(this, layerName, new Vortice.Mathematics.Color4(1.0f, 0.0f, 0.0f, 1.0f));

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