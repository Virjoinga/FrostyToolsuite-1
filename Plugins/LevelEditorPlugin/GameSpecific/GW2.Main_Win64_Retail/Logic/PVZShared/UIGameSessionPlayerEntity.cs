using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIGameSessionPlayerEntityData")]
	public class UIGameSessionPlayerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIGameSessionPlayer";

		public UIGameSessionPlayerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

