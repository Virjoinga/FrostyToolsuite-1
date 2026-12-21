using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIMessageEntityData")]
	public class PVZUIMessageEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIMessage";

		public PVZUIMessageEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

