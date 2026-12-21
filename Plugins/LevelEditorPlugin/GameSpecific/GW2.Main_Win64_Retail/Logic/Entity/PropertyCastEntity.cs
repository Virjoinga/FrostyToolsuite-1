using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PropertyCastEntityData")]
	public class PropertyCastEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PropertyCast";
		public override dynamic Realm => Data.Realm;

		public PropertyCastEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

