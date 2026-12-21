using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ZoneStreamerVistaEntityData")]
	public class ZoneStreamerVistaEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ZoneStreamerVista";

		public ZoneStreamerVistaEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

