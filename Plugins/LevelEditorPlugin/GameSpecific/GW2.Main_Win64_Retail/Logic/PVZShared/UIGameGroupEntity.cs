using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIGameGroupEntityData")]
	public class UIGameGroupEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIGameGroup";

		public UIGameGroupEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

