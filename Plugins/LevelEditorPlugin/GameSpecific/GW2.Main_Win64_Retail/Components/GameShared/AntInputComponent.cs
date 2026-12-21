using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AntInputComponentData")]
	public class AntInputComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AntInputComponent";

		public AntInputComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

