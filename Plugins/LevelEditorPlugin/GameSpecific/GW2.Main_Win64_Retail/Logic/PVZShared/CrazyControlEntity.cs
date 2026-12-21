using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CrazyControlEntityData")]
	public class CrazyControlEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CrazyControl";

		public CrazyControlEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

