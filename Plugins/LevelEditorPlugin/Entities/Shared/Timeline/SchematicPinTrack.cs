using LevelEditorPlugin.Library;

using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "SchematicPinTrackData")]
	public class SchematicPinTrack : TimelineTrack, ITimelineCustomTrackName
	{
		public new dynamic Data => data;
		public override string DisplayName => "SchematicPinTrack";
		string ITimelineCustomTrackName.DisplayName => trackName;
        public override IEnumerable<ConnectionDesc> Properties
        {
			get
			{
				List<ConnectionDesc> outProperties = new List<ConnectionDesc>();
				if (Data.ExposePins)
				{
					if (Data.TargetPinId != 0)
					{
						outProperties.Add(new ConnectionDesc() { Name = FrostySdk.Utils.GetString(Data.TargetPinId), Direction = Direction.In });
					}
					if (Data.SourcePinId != 0)
					{
						outProperties.Add(new ConnectionDesc() { Name = FrostySdk.Utils.GetString(Data.SourcePinId), Direction = Direction.Out });
					}
				}
				return outProperties;
			}
        }

		protected string trackName;

        public SchematicPinTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			if (!GameProfile.IsGW1)
			{
				trackName = FrostySdk.Utils.GetString(Data.TargetPinNameHash);
			}
		}
	}
}

