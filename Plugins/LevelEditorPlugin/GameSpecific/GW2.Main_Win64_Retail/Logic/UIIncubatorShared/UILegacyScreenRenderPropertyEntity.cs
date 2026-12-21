using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILegacyScreenRenderPropertyEntityData")]
	public class UILegacyScreenRenderPropertyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILegacyScreenRenderProperty";

		public UILegacyScreenRenderPropertyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

