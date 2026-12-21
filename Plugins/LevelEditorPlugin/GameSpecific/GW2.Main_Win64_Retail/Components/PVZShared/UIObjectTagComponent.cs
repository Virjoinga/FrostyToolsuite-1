using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIObjectTagComponentData")]
	public class UIObjectTagComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIObjectTagComponent";

		public UIObjectTagComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

