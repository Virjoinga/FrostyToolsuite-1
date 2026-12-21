using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIKinectHandWidgetData")]
	public class PVZUIKinectHandWidget : UILegacyWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIKinectHandWidget";

		public PVZUIKinectHandWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

