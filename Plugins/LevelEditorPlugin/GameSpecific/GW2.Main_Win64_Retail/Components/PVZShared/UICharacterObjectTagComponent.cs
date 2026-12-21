using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UICharacterObjectTagComponentData")]
	public class UICharacterObjectTagComponent : UIObjectTagComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICharacterObjectTagComponent";

		public UICharacterObjectTagComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

