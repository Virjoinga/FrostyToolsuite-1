using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIHUDPropertyEntityData")]
	public class PVZUIHUDPropertyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIHUDProperty";

		public PVZUIHUDPropertyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

