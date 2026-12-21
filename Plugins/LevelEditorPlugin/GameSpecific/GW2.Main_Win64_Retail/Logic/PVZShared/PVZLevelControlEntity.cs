using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZLevelControlEntityData")]
	public class PVZLevelControlEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZLevelControl";

		public PVZLevelControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

