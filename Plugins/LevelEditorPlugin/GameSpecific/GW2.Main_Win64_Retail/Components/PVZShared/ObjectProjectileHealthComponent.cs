using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ObjectProjectileHealthComponentData")]
	public class ObjectProjectileHealthComponent : GameHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ObjectProjectileHealthComponent";

		public ObjectProjectileHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

