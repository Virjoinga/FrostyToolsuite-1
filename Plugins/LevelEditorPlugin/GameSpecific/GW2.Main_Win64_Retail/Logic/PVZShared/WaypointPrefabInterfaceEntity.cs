using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WaypointPrefabInterfaceEntityData")]
	public class WaypointPrefabInterfaceEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WaypointPrefabInterface";

		public WaypointPrefabInterfaceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

