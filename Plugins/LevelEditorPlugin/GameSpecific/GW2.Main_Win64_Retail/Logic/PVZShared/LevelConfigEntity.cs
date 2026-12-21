using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LevelConfigEntityData")]
	public class LevelConfigEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LevelConfig";

		public LevelConfigEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

