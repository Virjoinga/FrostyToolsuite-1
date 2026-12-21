using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LightComponentData")]
	public class LightComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "LightComponent";

		public LightComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

