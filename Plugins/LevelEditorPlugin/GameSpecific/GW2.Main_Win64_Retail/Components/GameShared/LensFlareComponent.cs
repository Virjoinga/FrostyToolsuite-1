using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LensFlareComponentData")]
	public class LensFlareComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "LensFlareComponent";

		public LensFlareComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

