using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SaveEntityData")]
	public class SaveEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Save";

		public SaveEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

