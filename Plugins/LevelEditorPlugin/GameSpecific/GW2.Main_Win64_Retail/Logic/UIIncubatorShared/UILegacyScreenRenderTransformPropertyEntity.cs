using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILegacyScreenRenderTransformPropertyEntityData")]
	public class UILegacyScreenRenderTransformPropertyEntity : UILegacyScreenRenderPropertyEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILegacyScreenRenderTransformProperty";

		public UILegacyScreenRenderTransformPropertyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

