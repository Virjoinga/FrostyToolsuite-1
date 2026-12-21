using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIControllerStateEntityData")]
	public class PVZUIControllerStateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIControllerState";

		public PVZUIControllerStateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

