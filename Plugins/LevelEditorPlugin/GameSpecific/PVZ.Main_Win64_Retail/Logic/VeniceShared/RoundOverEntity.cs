using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RoundOverEntityData")]
	public class RoundOverEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "RoundOver";

		public RoundOverEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

