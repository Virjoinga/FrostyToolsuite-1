using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILegacyScreenRenderStringPropertyEntityData")]
	public class UILegacyScreenRenderStringPropertyEntity : UILegacyScreenRenderPropertyEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILegacyScreenRenderStringProperty";

		public UILegacyScreenRenderStringPropertyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

