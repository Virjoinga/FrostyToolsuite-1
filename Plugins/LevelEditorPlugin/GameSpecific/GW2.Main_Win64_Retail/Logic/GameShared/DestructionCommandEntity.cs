using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DestructionCommandEntityData")]
	public class DestructionCommandEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DestructionCommand";

		public DestructionCommandEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

