using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Frosty.Core.Viewport;
using FrostySdk;
using LevelEditorPlugin.Managers;
using LevelEditorPlugin.Render;
using LevelEditorPlugin.Render.Proxies;
using System.Numerics;
using D3D11 = Vortice.Direct3D11;

namespace LevelEditorPlugin.Entities
{
    [EntityBinding(DataType = "GameSplineEntityData")]
    public class GameSplineEntity : SpatialEntity
    {
        public new dynamic Data => data;

        public GameSplineEntity(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
        }
    }
}
