using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MissileHealthComponentData")]
	public class MissileHealthComponent : GameHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "MissileHealthComponent";

		public MissileHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

