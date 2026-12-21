using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIElementWidgetReferenceEntityData")]
	public class UIElementWidgetReferenceEntity : LogicReferenceObject
	{
		public new dynamic Data => data;

		public UIElementWidgetReferenceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

