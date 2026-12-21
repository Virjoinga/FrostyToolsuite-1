using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ExplosionPackHealthComponentData")]
	public class ExplosionPackHealthComponent : GameHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ExplosionPackHealthComponent";

		public ExplosionPackHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

