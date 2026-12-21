using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIMatchmakingEntityData")]
	public class UIMatchmakingEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMatchmaking";

		public UIMatchmakingEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

