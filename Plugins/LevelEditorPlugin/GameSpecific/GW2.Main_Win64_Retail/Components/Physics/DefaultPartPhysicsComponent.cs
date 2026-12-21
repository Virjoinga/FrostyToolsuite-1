using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DefaultPartPhysicsComponentData")]
	public class DefaultPartPhysicsComponent : PartPhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DefaultPartPhysicsComponent";

		public DefaultPartPhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

