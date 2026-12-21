using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BuffZoneEntityData")]
	public class BuffZoneEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BuffZone";

		public BuffZoneEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

