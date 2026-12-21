using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIObjectiveWidgetBaseData")]
	public class UIObjectiveWidgetBase : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIObjectiveWidgetBase";

		public UIObjectiveWidgetBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

