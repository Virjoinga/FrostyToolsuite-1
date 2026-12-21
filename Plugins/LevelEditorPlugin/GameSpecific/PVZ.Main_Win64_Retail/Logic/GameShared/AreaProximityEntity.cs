using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AreaProximityEntityData")]
	public class AreaProximityEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AreaProximity";
		public override dynamic Realm => Data.Realm;

		public AreaProximityEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

