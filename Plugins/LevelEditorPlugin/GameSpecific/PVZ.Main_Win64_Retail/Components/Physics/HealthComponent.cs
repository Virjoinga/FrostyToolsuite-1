using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HealthComponentData")]
	public class HealthComponent : Component
	{
		public new dynamic Data => data;
		public override string DisplayName => "HealthComponent";

		public HealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

