using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILegacyScreenRenderIntPropertyEntityData")]
	public class UILegacyScreenRenderIntPropertyEntity : UILegacyScreenRenderPropertyEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILegacyScreenRenderIntProperty";

		public UILegacyScreenRenderIntPropertyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

