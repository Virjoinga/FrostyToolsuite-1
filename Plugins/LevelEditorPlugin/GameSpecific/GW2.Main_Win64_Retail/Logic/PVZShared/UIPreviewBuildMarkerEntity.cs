using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPreviewBuildMarkerEntityData")]
	public class UIPreviewBuildMarkerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPreviewBuildMarker";

		public UIPreviewBuildMarkerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

