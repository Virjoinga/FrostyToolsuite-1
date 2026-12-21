using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PreRoundEntityData")]
	public class PreRoundEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PreRound";

		public PreRoundEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

