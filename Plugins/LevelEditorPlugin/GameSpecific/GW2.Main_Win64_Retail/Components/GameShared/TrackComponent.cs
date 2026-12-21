using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TrackComponentData")]
	public class TrackComponent : MeshComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TrackComponent";

		public TrackComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

