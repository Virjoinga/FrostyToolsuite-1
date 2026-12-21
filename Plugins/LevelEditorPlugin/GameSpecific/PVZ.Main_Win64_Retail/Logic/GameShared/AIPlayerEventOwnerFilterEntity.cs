using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIPlayerEventOwnerFilterEntityData")]
	public class AIPlayerEventOwnerFilterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIPlayerEventOwnerFilter";

		public AIPlayerEventOwnerFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

