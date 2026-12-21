using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AntDrivenComponentData")]
	public class AntDrivenComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AntDrivenComponent";

		public AntDrivenComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

