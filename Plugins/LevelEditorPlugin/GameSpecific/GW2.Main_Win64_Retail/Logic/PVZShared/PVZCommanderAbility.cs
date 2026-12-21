using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCommanderAbilityData")]
	public class PVZCommanderAbility : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCommanderAbility";

		public PVZCommanderAbility(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

