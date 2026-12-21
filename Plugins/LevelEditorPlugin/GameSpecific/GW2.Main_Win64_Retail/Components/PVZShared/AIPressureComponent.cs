using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AIPressureComponentData")]
	public class AIPressureComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIPressureComponent";

		public AIPressureComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

