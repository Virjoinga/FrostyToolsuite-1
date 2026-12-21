using LevelEditorPlugin.Library;

using LevelEditorPlugin.Editors;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "EntityTrackData")]
	public class EntityTrack : EntityTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "EntityTrack";

		public EntityTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			if (!GameProfile.IsGW1)
			{
				if (Data.GuidChain.Count > 0)
				{
					trackName = Data.GuidChain[0].ToString();
				}
			}
		}
	}
}

