using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LevelInfoEntityData")]
	public class LevelInfoEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LevelInfo";

		public LevelInfoEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

