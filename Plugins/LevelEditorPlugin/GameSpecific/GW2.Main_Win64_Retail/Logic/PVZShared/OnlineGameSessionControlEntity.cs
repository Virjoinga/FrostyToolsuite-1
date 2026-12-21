using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "OnlineGameSessionControlEntityData")]
	public class OnlineGameSessionControlEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "OnlineGameSessionControl";

		public OnlineGameSessionControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

