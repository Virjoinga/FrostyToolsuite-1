using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIEndOfRoundEntityData")]
	public class PVZUIEndOfRoundEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIEndOfRound";

		public PVZUIEndOfRoundEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

