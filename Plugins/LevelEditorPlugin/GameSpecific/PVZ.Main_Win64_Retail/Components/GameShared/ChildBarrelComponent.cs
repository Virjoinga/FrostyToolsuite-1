using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ChildBarrelComponentData")]
	public class ChildBarrelComponent : ChildComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ChildBarrelComponent";

		public ChildBarrelComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

