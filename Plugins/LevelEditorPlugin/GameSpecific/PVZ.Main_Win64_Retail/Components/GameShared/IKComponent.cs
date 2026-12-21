using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "IKComponentData")]
	public class IKComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "IKComponent";

		public IKComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

