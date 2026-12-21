using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIWorldObjectTagComponentData")]
	public class UIWorldObjectTagComponent : UIObjectTagComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIWorldObjectTagComponent";

		public UIWorldObjectTagComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

