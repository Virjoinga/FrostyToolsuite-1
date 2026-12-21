using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WebBrowserOverlayEntityData")]
	public class WebBrowserOverlayEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WebBrowserOverlay";

		public WebBrowserOverlayEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

