using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocalWindForceBaked3DAs2x2DTexComponentData")]
	public class LocalWindForceBaked3DAs2x2DTexComponent : LocalWindForceComponentBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "LocalWindForceBaked3DAs2x2DTexComponent";

		public LocalWindForceBaked3DAs2x2DTexComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

