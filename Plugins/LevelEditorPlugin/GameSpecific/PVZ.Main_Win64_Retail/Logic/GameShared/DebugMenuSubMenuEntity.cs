using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DebugMenuSubMenuEntityData")]
	public class DebugMenuSubMenuEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DebugMenuSubMenu";

		public DebugMenuSubMenuEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

