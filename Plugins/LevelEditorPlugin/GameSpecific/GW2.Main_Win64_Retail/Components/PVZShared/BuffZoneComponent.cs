using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BuffZoneComponentData")]
	public class BuffZoneComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BuffZoneComponent";

		public BuffZoneComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

