using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WriteAntGameStateEntityData")]
	public class WriteAntGameStateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WriteAntGameState";

		public WriteAntGameStateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

