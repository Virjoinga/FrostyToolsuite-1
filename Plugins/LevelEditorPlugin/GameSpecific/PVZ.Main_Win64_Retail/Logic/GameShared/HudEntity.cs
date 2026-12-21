using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HudEntityData")]
	public class HudEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Hud";

		public HudEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

