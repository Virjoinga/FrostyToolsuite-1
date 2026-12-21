using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EngineComponentData")]
	public class EngineComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EngineComponent";

		public EngineComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

