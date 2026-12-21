using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UISetValueData")]
	public class UISetValue : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISetValue";

		public UISetValue(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

