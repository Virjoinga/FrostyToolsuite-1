using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "BoolTrackData")]
	public class BoolTrack : PropertyTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "BoolTrack";
		public override string Icon => "Images/Tracks/BoolTrack.png";
        public override object CurrentValue => currentValue;

		protected bool currentValue;

        public BoolTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			currentValue = true;
		}

        public override void Update(float elapsedTime)
        {
			if (Data.Keyframes.Count > 0)
			{
				currentValue = Data.Keyframes[0].Value;
				for (int i = Data.Keyframes.Count - 1; i >= 0; i--)
				{
					if (elapsedTime >= Data.Keyframes[i].Time)
					{
						currentValue = Data.Keyframes[i].Value;
						return;
					}
				}
			}
        }
    }
}

