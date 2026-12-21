using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlayerSelectEntityData")]
	public class PlayerSelectEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlayerSelect";

		public PlayerSelectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

