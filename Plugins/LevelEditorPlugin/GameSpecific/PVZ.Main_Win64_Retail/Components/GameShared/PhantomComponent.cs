using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PhantomComponentData")]
	public class PhantomComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhantomComponent";

		public PhantomComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

