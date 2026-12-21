using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "ProxyEntityTrackData")]
	public class ProxyEntityTrack : EntityTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "ProxyEntityTrack";

		public ProxyEntityTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

