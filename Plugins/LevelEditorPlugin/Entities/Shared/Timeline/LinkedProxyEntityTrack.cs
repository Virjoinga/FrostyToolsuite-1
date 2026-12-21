using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "LinkedProxyEntityTrackData")]
	public class LinkedProxyEntityTrack : TemplatedProxyEntityTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "LinkedProxyEntityTrack";

		public LinkedProxyEntityTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
