using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ObjectivesComponentData")]
	public class ObjectivesComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ObjectivesComponent";

		public ObjectivesComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

