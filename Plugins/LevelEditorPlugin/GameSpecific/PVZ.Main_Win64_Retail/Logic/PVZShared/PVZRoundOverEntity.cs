using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZRoundOverEntityData")]
	public class PVZRoundOverEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZRoundOver";

		public PVZRoundOverEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

