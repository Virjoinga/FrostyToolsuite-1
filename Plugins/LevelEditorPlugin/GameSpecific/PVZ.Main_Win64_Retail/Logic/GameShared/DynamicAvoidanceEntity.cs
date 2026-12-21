using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DynamicAvoidanceEntityData")]
	public class DynamicAvoidanceEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DynamicAvoidance";
		public override dynamic Realm => Data.Realm;

		public DynamicAvoidanceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

