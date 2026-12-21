using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIActionEntityData")]
	public class UIActionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIAction";

		public UIActionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

