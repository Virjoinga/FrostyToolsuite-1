using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILegacyScreenRenderVec4PropertyEntityData")]
	public class UILegacyScreenRenderVec4PropertyEntity : UILegacyScreenRenderPropertyEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILegacyScreenRenderVec4Property";

		public UILegacyScreenRenderVec4PropertyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

