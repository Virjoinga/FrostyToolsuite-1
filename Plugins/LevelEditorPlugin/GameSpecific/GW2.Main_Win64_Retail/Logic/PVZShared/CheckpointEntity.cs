using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CheckpointEntityData")]
	public class CheckpointEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Checkpoint";

		public CheckpointEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

