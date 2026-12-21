using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SelectTransformEntityData")]
	public class SelectTransformEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SelectTransform";
		public override dynamic Realm => Data.Realm;

		public SelectTransformEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

