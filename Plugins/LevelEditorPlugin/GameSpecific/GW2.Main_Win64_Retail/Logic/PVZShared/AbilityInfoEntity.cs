using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AbilityInfoEntityData")]
	public class AbilityInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AbilityInfo";

		public AbilityInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

