using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILegacyScreenRenderFloatPropertyEntityData")]
	public class UILegacyScreenRenderFloatPropertyEntity : UILegacyScreenRenderPropertyEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILegacyScreenRenderFloatProperty";

		public UILegacyScreenRenderFloatPropertyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

