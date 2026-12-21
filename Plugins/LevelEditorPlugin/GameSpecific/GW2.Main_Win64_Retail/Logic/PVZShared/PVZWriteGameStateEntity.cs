using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZWriteGameStateEntityData")]
	public class PVZWriteGameStateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZWriteGameState";

		public PVZWriteGameStateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

