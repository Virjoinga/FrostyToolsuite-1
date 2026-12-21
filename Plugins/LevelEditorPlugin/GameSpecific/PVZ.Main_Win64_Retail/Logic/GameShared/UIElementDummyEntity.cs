using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIElementDummyEntityData")]
	public class UIElementDummyEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementDummy";

		public UIElementDummyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

