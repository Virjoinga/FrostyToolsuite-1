using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ProceduralSkyComponentData")]
	public class ProceduralSkyComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ProceduralSkyComponent";

		public ProceduralSkyComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

