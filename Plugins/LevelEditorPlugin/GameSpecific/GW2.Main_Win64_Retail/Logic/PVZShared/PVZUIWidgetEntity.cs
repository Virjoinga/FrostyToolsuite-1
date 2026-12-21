using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIWidgetEntityData")]
	public class PVZUIWidgetEntity : UIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIWidget";

		public PVZUIWidgetEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

