using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIElementStatbarEntityData")]
	public class UIElementStatbarEntity : UIElementStatbarBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementStatbar";

		public UIElementStatbarEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

