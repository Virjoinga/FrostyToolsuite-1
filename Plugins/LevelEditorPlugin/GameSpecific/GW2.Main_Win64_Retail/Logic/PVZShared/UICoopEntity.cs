using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICoopEntityData")]
	public class UICoopEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICoop";

		public UICoopEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

