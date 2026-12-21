using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HealthBarComponentData")]
	public class HealthBarComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "HealthBarComponent";

		public HealthBarComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

