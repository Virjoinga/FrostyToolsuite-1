using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZAntBindingComponentData")]
	public class PVZAntBindingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAntBindingComponent";

		public PVZAntBindingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

