using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ObjectProjectileInfoData")]
	public class ObjectProjectileInfo : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ObjectProjectileInfo";

		public ObjectProjectileInfo(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

