using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILegacyScreenRenderEntityData")]
	public class UILegacyScreenRenderEntity : UIScreenRenderEntity
	{
		public new dynamic Data => data;

		public UILegacyScreenRenderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

