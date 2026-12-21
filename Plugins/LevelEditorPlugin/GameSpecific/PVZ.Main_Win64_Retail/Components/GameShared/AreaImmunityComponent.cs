using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AreaImmunityComponentData")]
	public class AreaImmunityComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AreaImmunityComponent";

		public AreaImmunityComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

