using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TemplatedProxyEntityTrackData")]
	public class TemplatedProxyEntityTrack : ProxyEntityTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "TemplatedProxyEntityTrack";

		public TemplatedProxyEntityTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

