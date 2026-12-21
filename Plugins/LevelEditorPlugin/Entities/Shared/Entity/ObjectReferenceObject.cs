using LevelEditorPlugin.Library;
using LevelEditorPlugin.Editors;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Entities
{
    [ExcludeGames(GW1 = true)]
    [EntityBinding(DataType = "ObjectReferenceObjectData")]
    public class ObjectReferenceObject : SpatialReferenceObject
    {
        public new dynamic Data => data;
        public new Assets.ObjectBlueprint Blueprint => blueprint as Assets.ObjectBlueprint;
        public override string DisplayName => (blueprint != null) ? Path.GetFileName(blueprint.Name) : base.DisplayName;

        public ObjectReferenceObject(dynamic inData, Entity inParent, EntityWorld inWorld)
            : base((object)inData, inParent, inWorld)
        {
        }

        public ObjectReferenceObject(dynamic inData, Entity inParent)
            : this((object)inData, inParent, null)
        {
        }
    }
}