using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIElementLayerEntityData")]
	public class UIElementLayerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementLayer";

		public UIElementLayerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

