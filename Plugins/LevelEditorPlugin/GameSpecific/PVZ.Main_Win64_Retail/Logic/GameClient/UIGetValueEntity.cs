using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIGetValueEntityData")]
	public class UIGetValueEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIGetValue";

		public UIGetValueEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

