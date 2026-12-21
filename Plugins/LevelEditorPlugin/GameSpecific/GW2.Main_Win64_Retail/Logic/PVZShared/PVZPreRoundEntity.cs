using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZPreRoundEntityData")]
	public class PVZPreRoundEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZPreRound";

		public PVZPreRoundEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

