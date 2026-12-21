using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIInputEntityData")]
	public class UIInputEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIInput";

		public UIInputEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

