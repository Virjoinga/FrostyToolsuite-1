using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "InspectEntityData")]
	public class InspectEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Inspect";

		public InspectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

