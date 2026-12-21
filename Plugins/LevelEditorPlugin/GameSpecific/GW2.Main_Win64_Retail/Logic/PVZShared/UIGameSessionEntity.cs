using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIGameSessionEntityData")]
	public class UIGameSessionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIGameSession";

		public UIGameSessionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

