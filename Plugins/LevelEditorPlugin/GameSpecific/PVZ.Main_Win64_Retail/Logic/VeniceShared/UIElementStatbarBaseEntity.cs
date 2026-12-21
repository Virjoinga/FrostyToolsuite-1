using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIElementStatbarBaseEntityData")]
	public class UIElementStatbarBaseEntity : UIElementEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIElementStatbarBase";

		public UIElementStatbarBaseEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

