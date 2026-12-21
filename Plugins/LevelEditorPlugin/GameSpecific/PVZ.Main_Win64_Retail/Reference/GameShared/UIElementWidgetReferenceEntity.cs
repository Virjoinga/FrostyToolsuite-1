using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[ExcludeGames(GW1 = true)]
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
