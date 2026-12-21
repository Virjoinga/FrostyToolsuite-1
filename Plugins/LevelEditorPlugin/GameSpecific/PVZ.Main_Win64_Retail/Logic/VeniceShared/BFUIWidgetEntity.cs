using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BFUIWidgetEntityData")]
	public class BFUIWidgetEntity : UIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BFUIWidget";

		public BFUIWidgetEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

