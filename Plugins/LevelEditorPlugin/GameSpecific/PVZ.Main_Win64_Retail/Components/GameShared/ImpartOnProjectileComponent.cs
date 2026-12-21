using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ImpartOnProjectileComponentData")]
	public class ImpartOnProjectileComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ImpartOnProjectileComponent";

		public ImpartOnProjectileComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

