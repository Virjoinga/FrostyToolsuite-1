using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LevelControlEntityData")]
	public class LevelControlEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LevelControl";

		public LevelControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

