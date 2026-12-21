using LevelEditorPlugin.Library;
using Frosty.Core.Viewport;
using LevelEditorPlugin.Managers;
using LevelEditorPlugin.Render;
using LevelEditorPlugin.Render.Proxies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace LevelEditorPlugin.Entities
{
    [ExcludeGames(GW1 = true, GW2 = true)]
    [EntityBinding(DataType = "BlueprintSpawnReferenceObjectData")]
    public class BlueprintSpawnReferenceObject : ReferenceObject
    {
        public new dynamic Data => data;

        public BlueprintSpawnReferenceObject(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
        }
    }
}