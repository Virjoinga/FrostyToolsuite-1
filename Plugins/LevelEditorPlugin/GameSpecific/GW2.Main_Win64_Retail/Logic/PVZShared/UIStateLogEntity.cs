using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIStateLogEntityData")]
	public class UIStateLogEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIStateLog";

		public UIStateLogEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

